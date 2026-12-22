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
          /refbody:
            post:
              tags: [Probe]
              operationId: RefBody
              requestBody:
                $ref: '#/components/requestBodies/ProbeBody'
              responses:
                '204':
                  description: ok
        components:
          requestBodies:
            ProbeBody:
              content:
                application/json:
                  schema:
                    type: object
                    properties:
                      bodyNote:
                        type: string
                        description: "[!INCLUDE [referenced body](../../../docfx-body.md)]"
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
                refNote:
                  $ref: '#/components/schemas/Described'
                  description: "[!INCLUDE [reference property](../../../docfx-reference-property.md)]"
            Described:
              type: object
              properties:
                value: { type: string }
            Mode:
              type: string
              description: "[!INCLUDE [enum include](../../../docfx-enum.md)]"
              enum: [on, off]
              x-enumDescriptions:
                - "[!INCLUDE [enum member](../../../docfx-enum-member.md)]"
                - "[link](javascript:alert('enum'))"
        """;

    [TestMethod]
    public async Task Generated_Xml_Documentation_Does_Not_Contain_Active_Markdown_Links_Or_DocFx_Includes()
    {
        var generatedCode = await GenerateCode();

        HasUnescapedMarkdownOpener(generatedCode).Should().BeFalse(
            "generated XML documentation must escape Markdown link and DocFX include openers");
        generatedCode.Should().Contain(@"\[!INCLUDE");
        generatedCode.Should().Contain(@"\[!INCLUDE \[reference property");
        generatedCode.Should().Contain(@"\[!INCLUDE \[referenced body");
    }

    [TestMethod]
    public async Task Escapes_Enum_Member_Descriptions_In_Extension_Data()
    {
        var document = await NSwag.OpenApiDocument.FromJsonAsync("""
            {
              "openapi": "3.0.1",
              "info": { "title": "Test", "version": "1.0" },
              "paths": {},
              "components": {
                "schemas": {
                  "Mode": {
                    "type": "string",
                    "enum": ["on", "off"],
                    "x-enumDescriptions": [
                      "[!INCLUDE [enum member](../../../docfx-enum-member.md)]",
                      "[link](javascript:alert(1))"
                    ]
                  }
                }
              }
            }
            """);

        new MarkdownDocumentationMutator().Mutate(document);

        document.Components.Schemas["Mode"].ActualSchema.EnumerationDescriptions
            .Should().Equal(
            @"\[!INCLUDE \[enum member](../../../docfx-enum-member.md)]",
            @"\[link](javascript:alert(1))");
    }

    [TestMethod]
    public async Task ByTag_Interface_Documentation_Escapes_Tag_Description_Markdown()
    {
        var generatedCode = await GenerateCode(settings => settings.MultipleInterfaces = MultipleInterfaces.ByTag);

        HasUnescapedMarkdownOpener(generatedCode).Should().BeFalse();
        generatedCode.Should().Contain(@"\[!INCLUDE \[tag include");
        generatedCode.Should().Contain(@"\[click](javascript:");
    }

    [TestMethod]
    public async Task Control_Character_Removal_Does_Not_Leave_An_Active_Markdown_Link()
    {
        const string spec = """
            {
              "openapi": "3.0.3",
              "info": { "title": "Control", "version": "1.0.0" },
              "paths": {
                "/payload": {
                  "get": {
                    "operationId": "GetPayload",
                    "responses": {
                      "200": {
                        "description": "ok",
                        "content": {
                          "application/json": { "schema": { "$ref": "#/components/schemas/Payload" } }
                        }
                      }
                    }
                  }
                }
              },
              "components": {
                "schemas": {
                  "Payload": {
                    "type": "object",
                    "description": "\\\u0001[click](javascript:alert(1))",
                    "properties": { "value": { "type": "string" } }
                  }
                }
              }
            }
            """;
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerJsonFile(spec);
        var settings = new RefitGeneratorSettings { OpenApiPath = swaggerFile };
        var generator = await RefitGenerator.CreateAsync(settings);

        var generatedCode = generator.Generate();

        HasUnescapedMarkdownOpener(generatedCode).Should().BeFalse();
        generatedCode.Should().NotContain("\u0001");
        generatedCode.Should().Contain(@"\[click](javascript:");
    }

    [TestMethod]
    public async Task Namespace_Shortening_Does_Not_Reenable_Markdown_In_Documentation()
    {
        const string spec = """
            {
              "openapi": "3.0.3",
              "info": { "title": "Namespace", "version": "1.0.0" },
              "paths": {
                "/payload": {
                  "get": {
                    "operationId": "GetPayload",
                    "responses": {
                      "200": {
                        "description": "ok",
                        "content": {
                          "application/json": { "schema": { "$ref": "#/components/schemas/Payload" } }
                        }
                      }
                    }
                  }
                }
              },
              "components": {
                "schemas": {
                  "Payload": {
                    "type": "object",
                    "description": "\\Refit.[click](javascript:alert(1))",
                    "properties": { "value": { "type": "string" } }
                  }
                }
              }
            }
            """;
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerJsonFile(spec);
        var settings = new RefitGeneratorSettings { OpenApiPath = swaggerFile };
        var generator = await RefitGenerator.CreateAsync(settings);

        var generatedCode = generator.Generate();

        HasUnescapedMarkdownOpener(generatedCode).Should().BeFalse();
        generatedCode.Should().Contain(@"\[click](javascript:");
    }

    [TestMethod]
    public async Task Lone_Carriage_Return_Does_Not_Reenable_Markdown_After_Escaping()
    {
        const string spec = """
            {
              "openapi": "3.0.3",
              "info": { "title": "Carriage", "version": "1.0.0" },
              "paths": {
                "/payload": {
                  "get": {
                    "operationId": "GetPayload",
                    "responses": {
                      "200": {
                        "description": "ok",
                        "content": {
                          "application/json": { "schema": { "$ref": "#/components/schemas/Payload" } }
                        }
                      }
                    }
                  }
                }
              },
              "components": {
                "schemas": {
                  "Payload": {
                    "type": "object",
                    "description": "\\\r[click](javascript:alert(1))",
                    "properties": { "value": { "type": "string" } }
                  }
                }
              }
            }
            """;
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerJsonFile(spec);
        var settings = new RefitGeneratorSettings { OpenApiPath = swaggerFile };
        var generator = await RefitGenerator.CreateAsync(settings);

        var generatedCode = generator.Generate();

        HasUnescapedMarkdownOpener(generatedCode).Should().BeFalse();
        generatedCode.Should().Contain(@"\[click](javascript:");
    }

    [TestMethod]
    public async Task Multipart_Form_Property_Descriptions_Are_Escaped_After_Decoding()
    {
        const string spec = """
            {
              "openapi": "3.0.3",
              "info": { "title": "Multipart", "version": "1.0.0" },
              "paths": {
                "/upload": {
                  "post": {
                    "operationId": "Upload",
                    "requestBody": {
                      "content": {
                        "multipart/form-data": {
                          "schema": {
                            "type": "object",
                            "properties": {
                              "raw": {
                                "type": "string",
                                "description": "[!INCLUDE [multipart raw](../../../multipart-raw.md)]"
                              },
                              "escaped": {
                                "type": "string",
                                "description": "\\u005B!INCLUDE [multipart escaped](../../../multipart-escaped.md)]"
                              }
                            }
                          }
                        }
                      }
                    },
                    "responses": { "204": { "description": "ok" } }
                  }
                }
              }
            }
            """;
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerJsonFile(spec);
        var settings = new RefitGeneratorSettings
        {
            OpenApiPath = swaggerFile,
            UseMultipartFormObject = true
        };
        var generator = await RefitGenerator.CreateAsync(settings);

        var generatedCode = generator.Generate();

        HasUnescapedMarkdownOpener(generatedCode).Should().BeFalse();
        generatedCode.Should().Contain("multipart raw");
        generatedCode.Should().Contain("multipart escaped");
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
    public void Final_Pass_Only_Touches_Documentation_Comments_And_Preserves_Crlf()
    {
        const string code =
            "var literal = \"\"\"\n/// [literal]\n\"\"\";\r\n/// [doc]\r\npublic class C { }\r\n";

        var escaped = MarkdownDocumentationSanitizer.EscapeGeneratedXmlDocumentation(code);

        escaped.Should().Contain("\"\"\"\n/// [literal]\n\"\"\";");
        escaped.Should().Contain("/// \\[doc]\r\npublic class C { }\r\n");
        escaped.Should().NotContain("\n\npublic class C");
    }

    [TestMethod]
    public async Task Plain_Description_Text_Is_Kept()
    {
        var generatedCode = await GenerateCode();

        generatedCode.Should().Contain("Ordinary summary");
        generatedCode.Should().Contain("Ordinary property");
    }

    private static async Task<string> GenerateCode(Action<RefitGeneratorSettings>? configure = null)
    {
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerFile(OpenApiSpec);
        var settings = new RefitGeneratorSettings { OpenApiPath = swaggerFile };
        configure?.Invoke(settings);
        var generator = await RefitGenerator.CreateAsync(settings);
        return generator.Generate();
    }

    private static bool HasUnescapedMarkdownOpener(string code)
    {
        foreach (var line in code.Split('\n'))
        {
            var trimmed = line.TrimStart();
            if (!trimmed.StartsWith("///", StringComparison.Ordinal))
                continue;

            var backslashes = 0;
            foreach (var character in trimmed)
            {
                if (character == '\\')
                {
                    backslashes++;
                    continue;
                }

                if (character == '[' && backslashes % 2 == 0)
                    return true;

                backslashes = 0;
            }
        }

        return false;
    }
}
