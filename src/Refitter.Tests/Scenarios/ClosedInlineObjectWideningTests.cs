using AwesomeAssertions;
using Refitter.Core;
using Refitter.Tests.Build;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests.Scenarios;

/// <summary>
/// GHSA-h2x3-p665-p33x and GHSA-jrc6-pwfp-29q4: closed inline request objects must map to generated
/// DTO types instead of <c>object</c>, so a runtime subtype cannot serialize undeclared fields.
/// </summary>
[TestClass]
public class ClosedInlineObjectWideningTests
{
    private const string NestedClosedObjectSpec = """
        {
          "openapi": "3.0.3",
          "info": { "title": "Nested Closed Object", "version": "1.0.0" },
          "paths": {
            "/submit": {
              "post": {
                "operationId": "Submit",
                "requestBody": {
                  "required": true,
                  "content": {
                    "application/json": {
                      "schema": {
                        "type": "object",
                        "additionalProperties": false,
                        "properties": {
                          "metadata": {
                            "type": "object",
                            "additionalProperties": false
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

    private const string MultipartClosedObjectSpec = """
        {
          "openapi": "3.0.3",
          "info": { "title": "Upload", "version": "1.0.0" },
          "paths": {
            "/upload": {
              "post": {
                "operationId": "Upload",
                "requestBody": {
                  "required": true,
                  "content": {
                    "multipart/form-data": {
                      "schema": { "allOf": [{ "$ref": "#/components/schemas/MultipartFields" }] }
                    }
                  }
                },
                "responses": { "204": { "description": "ok" } }
              }
            }
          },
          "components": {
            "schemas": {
              "MultipartFields": {
                "type": "object",
                "additionalProperties": false,
                "properties": {
                  "metadata": {
                    "type": "object",
                    "additionalProperties": false
                  }
                }
              },
              "Metadata": {
                "type": "object",
                "additionalProperties": false,
                "required": ["publicValue"],
                "properties": {
                  "publicValue": { "type": "string" }
                }
              }
            }
          }
        }
        """;

    [TestMethod]
    public async Task Nested_Closed_Inline_Object_Property_Uses_A_Generated_Type()
    {
        string generatedCode = await GenerateCode(NestedClosedObjectSpec);

        generatedCode.Should().NotContain("object Metadata");
        generatedCode.Should().Contain("public Metadata Metadata { get; set; }");
    }

    [TestCategory("Integration")]
    [TestMethod]
    public async Task Nested_Closed_Inline_Object_Compiles()
    {
        string generatedCode = await GenerateCode(NestedClosedObjectSpec);

        BuildHelper.BuildCSharp(generatedCode).Should().BeTrue();
    }

    [TestMethod]
    public async Task Multipart_Closed_Inline_Object_Field_Uses_A_Generated_Type()
    {
        string generatedCode = await GenerateCode(MultipartClosedObjectSpec);

        generatedCode.Should().NotContain("object metadata");
        generatedCode.Should().Contain("Task Upload(Metadata2 metadata);");
    }

    [TestCategory("Integration")]
    [TestMethod]
    public async Task Multipart_Closed_Inline_Object_Compiles()
    {
        string generatedCode = await GenerateCode(MultipartClosedObjectSpec);

        BuildHelper.BuildCSharp(generatedCode).Should().BeTrue();
    }

    private static async Task<string> GenerateCode(string spec)
    {
        string swaggerFile = await SwaggerFileHelper.CreateSwaggerJsonFile(spec);
        var generator = await RefitGenerator.CreateAsync(new RefitGeneratorSettings { OpenApiPath = swaggerFile });
        return generator.Generate();
    }
}
