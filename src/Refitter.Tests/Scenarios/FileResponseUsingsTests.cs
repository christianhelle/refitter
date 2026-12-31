using AwesomeAssertions;
using Refitter.Core;
using Refitter.Tests.Build;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests.Scenarios;

/// <summary>
/// File responses return a fully qualified Stream so consumer-defined contract names cannot shadow it (#1272).
/// </summary>
[TestClass]
public class FileResponseUsingsTests
{
    private const string OpenApiSpec = """
        openapi: 3.0.1
        info: { title: Download, version: v1 }
        paths:
          /f:
            get:
              operationId: Download
              responses: { '200': { description: ok, content: { application/octet-stream: { schema: { type: string, format: binary } } } } }
        """;

    [TestMethod]
    public async Task Can_Generate_Code()
    {
        var generatedCode = await GenerateCode();
        generatedCode.Should().NotBeNullOrWhiteSpace();
    }

    [TestMethod]
    public async Task Generates_Fully_Qualified_Stream_Type()
    {
        var generatedCode = await GenerateCode();
        generatedCode.Should().Contain("Task<global::System.IO.Stream> Download();");
        generatedCode.Should().NotContain("using System.Net.Http;");
    }

    [TestMethod]
    public async Task Generates_Fully_Qualified_Stream_Type_In_Each_File()
    {
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerFile(OpenApiSpec);
        var settings = new RefitGeneratorSettings
        {
            OpenApiPath = swaggerFile,
            GenerateMultipleFiles = true,
        };

        var sut = await RefitGenerator.CreateAsync(settings);
        var interfaceFile = sut.GenerateMultipleFiles().Files.First(f => f.Content.Contains("Task<global::System.IO.Stream>"));
        interfaceFile.Content.Should().NotContain("using System.Net.Http;");
    }

    [TestMethod]
    public async Task Generates_System_IO_Using_For_Unqualified_Stream_Override()
    {
        var generatedCode = await GenerateCode(settings =>
            settings.ResponseTypeOverride["Download"] = "Stream");

        generatedCode.Should().Contain("Task<Stream> Download();");
        generatedCode.Should().Contain("using System.IO;");
    }

    [TestMethod]
    public async Task Does_Not_Generate_System_IO_Using_Without_Stream()
    {
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerFile(
            OpenApiSpec.Replace("application/octet-stream: { schema: { type: string, format: binary } }", "application/json: { schema: { type: string } }"));
        var settings = new RefitGeneratorSettings { OpenApiPath = swaggerFile };

        var sut = await RefitGenerator.CreateAsync(settings);
        var generatedCode = sut.Generate();
        generatedCode.Should().NotContain("HttpResponseMessage");
        generatedCode.Should().NotContain("using System.IO;");
        generatedCode.Should().NotContain("using System.Net.Http;");
    }

    [TestMethod]
    public async Task Does_Not_Generate_System_Net_Http_Using_For_Operation_Named_HttpResponseMessage()
    {
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerFile(
            OpenApiSpec
                .Replace("operationId: Download", "operationId: GetHttpResponseMessage")
                .Replace("application/octet-stream: { schema: { type: string, format: binary } }", "application/json: { schema: { type: string } }"));
        var settings = new RefitGeneratorSettings { OpenApiPath = swaggerFile };

        var sut = await RefitGenerator.CreateAsync(settings);
        var generatedCode = sut.Generate();
        generatedCode.Should().Contain("GetHttpResponseMessage(");
        generatedCode.Should().NotContain("using System.Net.Http;");
        generatedCode.Should().NotContain("using System.IO;");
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
    public async Task Can_Build_Generated_Code_Without_Implicit_Usings()
    {
        var generatedCode = await GenerateCode();
        BuildHelper.BuildCSharpWithoutImplicitUsings(generatedCode).Should().BeTrue();
    }

    private static async Task<string> GenerateCode(Action<RefitGeneratorSettings>? configure = null)
    {
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerFile(OpenApiSpec);
        var settings = new RefitGeneratorSettings { OpenApiPath = swaggerFile };
        configure?.Invoke(settings);

        var sut = await RefitGenerator.CreateAsync(settings);
        return sut.Generate();
    }
}
