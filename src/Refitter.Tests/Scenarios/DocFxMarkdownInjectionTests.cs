using System.Text.RegularExpressions;
using AwesomeAssertions;
using Refitter.Core;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests.Scenarios;

/// <summary>
/// Regression coverage for the DocFX include and unsafe Markdown link advisories. Descriptions,
/// summaries and tags from the OpenAPI document must not reach generated XML documentation as active
/// Markdown links or DocFX directives.
/// </summary>
[TestClass]
public class DocFxMarkdownInjectionTests
{
    private const string OpenApiSpec = """
        openapi: 3.0.3
        info:
          title: MarkdownProbe
          version: 1.0.0
        tags:
          - name: Probe
            description: "[!INCLUDE [tag include](../../../docfx-tag.md)] and [click](javascript:alert('tag'))"
        paths:
          /probe:
            get:
              tags: [Probe]
              operationId: Probe
              summary: "[!INCLUDE [operation include](../../../docfx-operation.md)]"
              description: "Read [manual](javascript:alert('operation'))"
              parameters:
                - name: q
                  in: query
                  description: "[!INCLUDE [parameter include](../../../docfx-parameter.md)]"
                  schema: { type: string }
              responses:
                '200':
                  description: "[!INCLUDE [response include](../../../docfx-response.md)]"
                  content:
                    application/json:
                      schema: { $ref: '#/components/schemas/Payload' }
          /plain:
            get:
              tags: [Probe]
              operationId: Plain
              summary: Ordinary summary
              responses:
                '200':
                  description: ok
        components:
          schemas:
            Payload:
              type: object
              description: "[!INCLUDE [schema include](../../../docfx-schema.md)]"
              properties:
                note:
                  type: string
                  description: "[!INCLUDE [property include](../../../docfx-property.md)]"
                plain:
                  type: string
                  description: Ordinary property
                mode:
                  $ref: '#/components/schemas/Mode'
            Mode:
              type: string
              description: "[!INCLUDE [enum include](../../../docfx-enum.md)]"
              enum: [on, off]
        """;

    [TestMethod]
    public async Task Generated_Xml_Documentation_Does_Not_Contain_Active_Markdown_Links_Or_DocFx_Includes()
    {
        var generatedCode = await GenerateCode();

        Regex.IsMatch(generatedCode, @"///\s+\[").Should().BeFalse(
            "generated XML documentation must escape Markdown link and DocFX include openers");
        generatedCode.Should().Contain(@"\[!INCLUDE");
    }

    [TestMethod]
    public void Escapes_Markdown_Openers_Idempotently()
    {
        MarkdownDocumentationSanitizer.Escape("[!INCLUDE](../a.md) [link](javascript:alert(1))")
            .Should().Be(@"\[!INCLUDE](../a.md) \[link](javascript:alert(1))");
        MarkdownDocumentationSanitizer.Escape(@"\[!INCLUDE](../a.md)")
            .Should().Be(@"\[!INCLUDE](../a.md)");
    }

    [TestMethod]
    public async Task Plain_Description_Text_Is_Kept()
    {
        var generatedCode = await GenerateCode();

        generatedCode.Should().Contain("Ordinary summary");
        generatedCode.Should().Contain("Ordinary property");
    }

    private static async Task<string> GenerateCode()
    {
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerFile(OpenApiSpec);
        var settings = new RefitGeneratorSettings { OpenApiPath = swaggerFile };
        var generator = await RefitGenerator.CreateAsync(settings);
        return generator.Generate();
    }
}
