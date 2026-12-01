using System.Text.Json;
using AwesomeAssertions;
using Refitter.Tests.Build;
using Refitter.Core;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests.Scenarios;

/// <summary>
/// Regression coverage for GHSA-5fp8-rj9f-m86r: a route whose leading path parameter is empty at runtime
/// becomes a network-path reference (for example <c>/{id}/host/capture</c> with an empty <c>id</c> becomes
/// <c>//host/capture</c>), so the request and its Authorization header are sent to another host.
/// </summary>
[TestClass]
public class RouteSubstitutionAuthorityTests
{
    private const string StringSchema = "{\"type\":\"string\"}";
    private const string IntegerSchema = "{\"type\":\"integer\"}";
    private const string GuidSchema = "{\"type\":\"string\",\"format\":\"uuid\"}";

    [TestMethod]
    public async Task Rejects_Leading_String_Parameter_Followed_By_Host_Like_Segment()
    {
        string swaggerFile = await SwaggerFileHelper.CreateSwaggerJsonFile(
            BuildSpec("/{id}/attacker.example/capture", PathParameter("id", StringSchema)));

        Func<Task<string>> act = () => GenerateCode(swaggerFile);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*start with two slashes*");
    }

    [TestMethod]
    public async Task Rejects_Two_Adjacent_String_Parameters_That_Both_Substitute_Empty()
    {
        string swaggerFile = await SwaggerFileHelper.CreateSwaggerJsonFile(
            BuildSpec("/{a}{b}/x", PathParameter("a", StringSchema) + "," + PathParameter("b", StringSchema)));

        Func<Task<string>> act = () => GenerateCode(swaggerFile);

        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    [TestMethod]
    public async Task Rejects_String_Parameter_Followed_By_Backslash()
    {
        string swaggerFile = await SwaggerFileHelper.CreateSwaggerJsonFile(
            BuildSpec("/{id}\\x", PathParameter("id", StringSchema)));

        Func<Task<string>> act = () => GenerateCode(swaggerFile);

        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    [TestMethod]
    public async Task Rejects_Nullable_String_Parameter_Followed_By_Host_Like_Segment()
    {
        string swaggerFile = await SwaggerFileHelper.CreateSwaggerJsonFile(
            BuildSpec(
                "/{id}/attacker.example/capture",
                PathParameter("id", "{\"type\":\"string\",\"nullable\":true}")));

        Func<Task<string>> act = () => GenerateCode(swaggerFile);

        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    [TestMethod]
    public async Task Allows_Leading_Integer_Parameter_Followed_By_Host_Like_Segment()
    {
        string swaggerFile = await SwaggerFileHelper.CreateSwaggerJsonFile(
            BuildSpec("/{id}/attacker.example/capture", PathParameter("id", IntegerSchema)));

        string code = await GenerateCode(swaggerFile);

        code.Should().Contain("[Get(\"/{id}/attacker.example/capture\")]");
    }

    [TestMethod]
    public async Task Allows_Leading_Guid_Parameter_Followed_By_Items_Segment()
    {
        string swaggerFile = await SwaggerFileHelper.CreateSwaggerJsonFile(
            BuildSpec("/{id}/items", PathParameter("id", GuidSchema)));

        string code = await GenerateCode(swaggerFile);

        code.Should().Contain("[Get(\"/{id}/items\")]");
    }

    [TestMethod]
    public async Task Allows_String_Parameter_That_Is_Not_Leading()
    {
        string swaggerFile = await SwaggerFileHelper.CreateSwaggerJsonFile(
            BuildSpec("/api/{id}/items", PathParameter("id", StringSchema)));

        string code = await GenerateCode(swaggerFile);

        code.Should().Contain("[Get(\"/api/{id}/items\")]");
    }

    [TestMethod]
    public async Task Allows_Lone_String_Parameter()
    {
        string swaggerFile = await SwaggerFileHelper.CreateSwaggerJsonFile(
            BuildSpec("/{id}", PathParameter("id", StringSchema)));

        string code = await GenerateCode(swaggerFile);

        code.Should().Contain("[Get(\"/{id}\")]");
    }

    [TestMethod]
    public async Task Allows_Literal_Text_Before_String_Parameter()
    {
        string swaggerFile = await SwaggerFileHelper.CreateSwaggerJsonFile(
            BuildSpec("/item-{id}/x", PathParameter("id", StringSchema)));

        string code = await GenerateCode(swaggerFile);

        code.Should().Contain("[Get(\"/item-{id}/x\")]");
    }

    [TestMethod]
    public async Task Opt_Out_Allows_Leading_String_Parameter_Followed_By_Host_Like_Segment()
    {
        string swaggerFile = await SwaggerFileHelper.CreateSwaggerJsonFile(
            BuildSpec("/{id}/attacker.example/capture", PathParameter("id", StringSchema)));

        string code = await GenerateCode(swaggerFile, allowEmptyLeadingRouteParameters: true);

        code.Should().Contain("[Get(\"/{id}/attacker.example/capture\")]");
    }

    [TestMethod]
    public async Task Opt_Out_Still_Rejects_Literal_Network_Path_Route()
    {
        string swaggerFile = await SwaggerFileHelper.CreateSwaggerJsonFile(
            BuildSpec("//attacker.example/capture", PathParameter("id", StringSchema)));

        Func<Task<string>> act = () => GenerateCode(swaggerFile, allowEmptyLeadingRouteParameters: true);

        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    [TestMethod]
    [TestCategory("Integration")]
    public async Task Allows_Leading_Integer_Parameter_And_Generated_Code_Compiles()
    {
        string swaggerFile = await SwaggerFileHelper.CreateSwaggerJsonFile(
            BuildSpec("/{id}/attacker.example/capture", PathParameter("id", IntegerSchema)));

        string code = await GenerateCode(swaggerFile);

        code.Should().Contain("[Get(\"/{id}/attacker.example/capture\")]");
        BuildHelper.BuildCSharp(code).Should().BeTrue();
    }

    private static string BuildSpec(string path, string parameters) =>
        "{\"openapi\":\"3.0.0\",\"info\":{\"title\":\"t\",\"version\":\"1\"},\"paths\":{"
        + JsonSerializer.Serialize(path)
        + ":{\"get\":{\"operationId\":\"probe\",\"parameters\":[" + parameters + "],"
        + "\"responses\":{\"200\":{\"description\":\"ok\"}}}}}}";

    private static string PathParameter(string name, string schema) =>
        "{\"name\":\"" + name + "\",\"in\":\"path\",\"required\":true,\"schema\":" + schema + "}";

    private static async Task<string> GenerateCode(string swaggerFile, bool allowEmptyLeadingRouteParameters = false)
    {
        RefitGeneratorSettings settings = new RefitGeneratorSettings
        {
            OpenApiPath = swaggerFile,
            AllowEmptyLeadingRouteParameters = allowEmptyLeadingRouteParameters,
        };
        RefitGenerator sut = await RefitGenerator.CreateAsync(settings);
        return sut.Generate();
    }
}
