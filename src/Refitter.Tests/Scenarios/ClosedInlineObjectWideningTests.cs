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

    [TestMethod]
    public async Task Promoted_Closed_Object_Preserves_PatternProperties()
    {
        const string spec = """
            {
              "openapi": "3.0.3",
              "info": { "title": "Pattern", "version": "1.0.0" },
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
                              "extra": {
                                "type": "object",
                                "additionalProperties": false,
                                "patternProperties": { "^x-": { "type": "string" } }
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

        string generatedCode = await GenerateCode(spec);

        generatedCode.Should().NotContain("object Extra");
        generatedCode.Should().Contain("public Extra Extra { get; set; }");
        BuildHelper.BuildCSharp(generatedCode).Should().BeTrue();
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public async Task Multipart_Referenced_Dictionary_Respects_Collection_Inlining(bool inlineNamedDictionaries)
    {
        string generatedCode = await GenerateMultipartDictionaryCode(inlineNamedDictionaries);

        if (inlineNamedDictionaries)
        {
            generatedCode.Should().Contain("object mapping");
            generatedCode.Should().NotContain("Mapping mapping");
        }
        else
        {
            generatedCode.Should().Contain("Mapping mapping");
            generatedCode.Should().Contain("public class Mapping");
        }

        BuildHelper.BuildCSharp(generatedCode).Should().BeTrue();
    }

    [TestMethod]
    public async Task Multipart_Optional_Nullable_Field_Keeps_Nullable_Marker()
    {
        const string spec = """
            {
              "openapi": "3.0.3",
              "info": { "title": "Nullable Field", "version": "1.0.0" },
              "paths": {
                "/upload": {
                  "post": {
                    "operationId": "Upload",
                    "requestBody": {
                      "required": true,
                      "content": {
                        "multipart/form-data": {
                          "schema": {
                            "allOf": [
                              {
                                "type": "object",
                                "properties": {
                                  "metadata": {
                                    "allOf": [{ "$ref": "#/components/schemas/Metadata" }],
                                    "nullable": true
                                  }
                                }
                              }
                            ]
                          }
                        }
                      }
                    },
                    "responses": { "204": { "description": "ok" } }
                  }
                }
              },
              "components": {
                "schemas": {
                  "Metadata": {
                    "type": "object",
                    "properties": { "value": { "type": "string" } }
                  }
                }
              }
            }
            """;

        string swaggerFile = await SwaggerFileHelper.CreateSwaggerJsonFile(spec);
        var generator = await RefitGenerator.CreateAsync(new RefitGeneratorSettings
        {
            OpenApiPath = swaggerFile,
            OptionalParameters = true,
        });
        string generatedCode = generator.Generate();

        generatedCode.Should().Contain("Metadata? metadata = default");
        BuildHelper.BuildCSharp(generatedCode).Should().BeTrue();
    }

    private static async Task<string> GenerateMultipartDictionaryCode(bool inlineNamedDictionaries)
    {
        const string spec = """
            {
              "openapi": "3.0.3",
              "info": { "title": "Dictionary Upload", "version": "1.0.0" },
              "paths": {
                "/upload": {
                  "post": {
                    "operationId": "Upload",
                    "requestBody": {
                      "required": true,
                      "content": {
                        "multipart/form-data": {
                          "schema": {
                            "allOf": [
                              {
                                "type": "object",
                                "properties": {
                                  "mapping": { "$ref": "#/components/schemas/Mapping" }
                                }
                              }
                            ]
                          }
                        }
                      }
                    },
                    "responses": { "204": { "description": "ok" } }
                  }
                }
              },
              "components": {
                "schemas": {
                  "Mapping": {
                    "type": "object",
                    "additionalProperties": { "type": "string" }
                  }
                }
              }
            }
            """;

        string swaggerFile = await SwaggerFileHelper.CreateSwaggerJsonFile(spec);
        var settings = new RefitGeneratorSettings { OpenApiPath = swaggerFile };
        settings.CodeGeneratorSettings = new CodeGeneratorSettings
        {
            InlineNamedDictionaries = inlineNamedDictionaries,
        };
        var generator = await RefitGenerator.CreateAsync(settings);
        return generator.Generate();
    }

    private static async Task<string> GenerateCode(string spec)
    {
        string swaggerFile = await SwaggerFileHelper.CreateSwaggerJsonFile(spec);
        var generator = await RefitGenerator.CreateAsync(new RefitGeneratorSettings { OpenApiPath = swaggerFile });
        return generator.Generate();
    }
}
