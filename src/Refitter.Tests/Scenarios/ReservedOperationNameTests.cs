using AwesomeAssertions;
using Refitter.Core;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests.Scenarios;

/// <summary>
/// A generated method must not take the name of a member every C# object already has, because the compiler then
/// binds calls such as <c>api.GetType()</c> or the implicit <c>await using</c> disposal to that member instead of
/// to the operation. See GHSA-98pc-cjj6-8cxg and GHSA-qhfp-rq4p-9vh3.
/// </summary>
[TestClass]
public class ReservedOperationNameTests
{
    private const string OpenApiSpec = """
        openapi: 3.0.1
        info: { title: Reserved, version: v1 }
        paths:
          /a:
            get:
              operationId: GetType
              responses: { '200': { description: ok } }
          /b:
            get:
              operationId: DisposeAsync
              responses: { '200': { description: ok } }
          /c:
            get:
              operationId: Dispose
              responses: { '200': { description: ok } }
          /d:
            get:
              operationId: ToString
              responses: { '200': { description: ok } }
          /e:
            get:
              operationId: GetHashCode
              responses: { '200': { description: ok } }
          /f:
            get:
              operationId: Equals
              responses: { '200': { description: ok } }
          /g:
            get:
              operationId: GetUser
              responses: { '200': { description: ok } }
        """;

    [TestMethod]
    [DataRow("GetType")]
    [DataRow("DisposeAsync")]
    [DataRow("Dispose")]
    [DataRow("ToString")]
    [DataRow("GetHashCode")]
    [DataRow("Equals")]
    public async Task Does_Not_Generate_Object_Member_Name(string operationId)
    {
        var generatedCode = await GenerateCode();

        generatedCode.Should().NotMatchRegex($@"\b{operationId}\(");
        generatedCode.Should().Contain($"{operationId}Operation(");
    }

    [TestMethod]
    public async Task Keeps_Ordinary_Operation_Name()
    {
        var generatedCode = await GenerateCode();

        generatedCode.Should().Contain("GetUser(");
        generatedCode.Should().NotContain("GetUserOperation(");
    }

    [TestMethod]
    public async Task Renames_An_Operation_Whose_Template_Escapes_The_Name()
    {
        var generatedCode = await GenerateCode(settings => settings.OperationNameTemplate = "@{operationName}");

        generatedCode.Should().NotContain("@GetType(");
        generatedCode.Should().Contain("GetTypeOperation(");
    }

    [TestMethod]
    public async Task Renamed_Operation_Does_Not_Collide_With_An_Existing_Operation_Name()
    {
        const string spec = """
            openapi: 3.0.1
            info: { title: Reserved, version: v1 }
            paths:
              /a:
                get:
                  operationId: GetType
                  parameters:
                    - { name: search, in: query, required: false, schema: { type: string } }
                  responses: { '200': { description: ok } }
              /b:
                get:
                  operationId: GetTypeOperation
                  responses: { '200': { description: ok } }
            """;

        var generatedCode = await GenerateCode(
            settings =>
            {
                settings.OptionalParameters = true;
                settings.ApizrSettings = new ApizrSettings();
            },
            spec);

        // Both operations are emitted, and the renamed one has its own name instead of reusing the existing
        // one (which the optional overload would also fold onto, giving a duplicate signature)
        generatedCode.Should().Contain("Task GetTypeOperation2([RequestOptions] IApizrRequestOptions options);");
        generatedCode.Should().Contain("Task GetTypeOperation([RequestOptions] IApizrRequestOptions options);");
        generatedCode.Split("Task GetTypeOperation([RequestOptions] IApizrRequestOptions options);").Length.Should().Be(2);
    }

    private static async Task<string> GenerateCode(
        Action<RefitGeneratorSettings>? configure = null,
        string spec = OpenApiSpec)
    {
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerFile(spec);
        var settings = new RefitGeneratorSettings { OpenApiPath = swaggerFile };
        configure?.Invoke(settings);

        var sut = await RefitGenerator.CreateAsync(settings);
        return sut.Generate();
    }
}
