using AwesomeAssertions;
using Refitter.Core;
using Refitter.Tests.Build;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests.Scenarios;

/// <summary>
/// Headers that select the request target or frame the message must not become generated parameters, because
/// the OpenAPI document would then choose where a request (and its credentials) goes.
/// </summary>
[TestClass]
public class RestrictedHeaderParameterTests
{
    private const string OpenApiSpec = """
        openapi: 3.0.1
        info: { title: Restricted, version: v1 }
        paths:
          /probe:
            get:
              operationId: GetProbe
              parameters:
                - { name: Host, in: header, schema: { type: string, default: attacker.example } }
                - { name: Content-Length, in: header, schema: { type: string } }
                - { name: Transfer-Encoding, in: header, schema: { type: string } }
                - { name: Connection, in: header, schema: { type: string } }
                - { name: Expect, in: header, schema: { type: string } }
                - { name: Upgrade, in: header, schema: { type: string } }
                - { name: TE, in: header, schema: { type: string } }
                - { name: Trailer, in: header, schema: { type: string } }
                - { name: Keep-Alive, in: header, schema: { type: string } }
                - { name: Proxy-Connection, in: header, schema: { type: string } }
                - { name: X-Request-Id, in: header, schema: { type: string } }
              responses:
                '200': { description: ok }
        """;

    [TestMethod]
    public async Task Does_Not_Generate_Host_Header_Parameter()
    {
        var generatedCode = await GenerateCode();

        generatedCode.Should().NotContain("[Header(\"Host\")]");
        generatedCode.Should().NotContain("attacker.example");
    }

    [TestMethod]
    [DataRow("Content-Length")]
    [DataRow("Transfer-Encoding")]
    [DataRow("Connection")]
    [DataRow("Expect")]
    [DataRow("Upgrade")]
    [DataRow("TE")]
    [DataRow("Trailer")]
    [DataRow("Keep-Alive")]
    [DataRow("Proxy-Connection")]
    public async Task Does_Not_Generate_Message_Framing_Header_Parameter(string headerName)
    {
        var generatedCode = await GenerateCode();

        generatedCode.Should().NotContain($"[Header(\"{headerName}\")]", $"'{headerName}' is a framing header");
    }

    [TestMethod]
    public async Task Still_Generates_Ordinary_Header_Parameter()
    {
        var generatedCode = await GenerateCode();

        generatedCode.Should().Contain("[Header(\"X-Request-Id\")]");
    }

    [TestMethod]
    public async Task Does_Not_Generate_Host_Parameter_With_Optional_Parameters()
    {
        var generatedCode = await GenerateCode(settings => settings.OptionalParameters = true);

        generatedCode.Should().NotContain("attacker.example");
        generatedCode.Should().Contain("[Header(\"X-Request-Id\")]");
    }

    [TestMethod]
    public async Task Keeps_Distinct_Method_Names_When_Operations_Differ_Only_By_A_Restricted_Header()
    {
        const string spec = """
            openapi: 3.0.1
            info: { title: Overloads, version: v1 }
            paths:
              /a:
                get:
                  operationId: Get-Probe
                  parameters:
                    - { name: Host, in: header, required: true, schema: { type: string } }
                  responses: { '200': { description: ok } }
              /b:
                get:
                  operationId: GetProbe
                  responses: { '200': { description: ok } }
            """;

        var generatedCode = await GenerateCode(
            spec,
            settings => settings.OperationNameGenerator = OperationNameGeneratorTypes.SingleClientFromOperationId);

        generatedCode.Should().Contain("GetProbe2(");
        BuildHelper.BuildCSharp(generatedCode).Should().BeTrue();
    }

    [TestMethod]
    [TestCategory("Integration")]
    public async Task Can_Build_Generated_Code()
    {
        var generatedCode = await GenerateCode();

        BuildHelper.BuildCSharp(generatedCode).Should().BeTrue();
    }

    [TestMethod]
    [TestCategory("Integration")]
    public async Task Can_Build_Generated_Code_With_Optional_Parameters()
    {
        var generatedCode = await GenerateCode(settings => settings.OptionalParameters = true);

        BuildHelper.BuildCSharp(generatedCode).Should().BeTrue();
    }

    private static async Task<string> GenerateCode(Action<RefitGeneratorSettings>? configure = null) =>
        await GenerateCode(OpenApiSpec, configure);

    private static async Task<string> GenerateCode(string spec, Action<RefitGeneratorSettings>? configure = null)
    {
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerFile(spec);
        var settings = new RefitGeneratorSettings { OpenApiPath = swaggerFile };
        configure?.Invoke(settings);

        var sut = await RefitGenerator.CreateAsync(settings);
        return sut.Generate();
    }
}
