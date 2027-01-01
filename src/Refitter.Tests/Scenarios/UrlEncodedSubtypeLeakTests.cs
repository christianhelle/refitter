using AwesomeAssertions;
using Refitter.Core;
using Refitter.Tests.Build;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests.Scenarios;

/// <summary>
/// GHSA-cq39-jjrc-r4h4: Refit's URL-encoded serializer serializes runtime subtype properties, so a
/// generated closed form body DTO must be sealed to keep the declared schema boundary.
/// </summary>
[TestClass]
public class UrlEncodedSubtypeLeakTests
{
    private const string UrlEncodedSpec = """
        {
          "openapi": "3.0.3",
          "info": { "title": "UrlEncodedProbe", "version": "1.0.0" },
          "paths": {
            "/submit": {
              "post": {
                "operationId": "Submit",
                "requestBody": {
                  "required": true,
                  "content": {
                    "application/x-www-form-urlencoded": {
                      "schema": {
                        "type": "object",
                        "additionalProperties": false,
                        "properties": { "value": { "type": "string" } }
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

    private const string JsonSpec = """
        {
          "openapi": "3.0.3",
          "info": { "title": "JsonProbe", "version": "1.0.0" },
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
                        "properties": { "value": { "type": "string" } }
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

    [TestMethod]
    public async Task UrlEncoded_Form_Body_Type_Is_Sealed()
    {
        string generatedCode = await GenerateCode(UrlEncodedSpec);

        generatedCode.Should().Contain("Body(BodySerializationMethod.UrlEncoded)");
        generatedCode.Should().Contain("public sealed class Body");
        generatedCode.Should().Contain("public string Value { get; set; }");
    }

    [TestMethod]
    public async Task Json_Control_Body_Type_Remains_Unsealed()
    {
        string generatedCode = await GenerateCode(JsonSpec);

        generatedCode.Should().Contain("public class Body");
        generatedCode.Should().NotContain("public sealed class Body");
    }

    [TestMethod]
    public async Task Multi_Content_With_Json_Wins_Remains_Unsealed()
    {
        const string spec = """
            {
              "openapi": "3.0.3",
              "info": { "title": "MultiProbe", "version": "1.0.0" },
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
                            "properties": { "value": { "type": "string" } }
                          }
                        },
                        "application/x-www-form-urlencoded": {
                          "schema": {
                            "type": "object",
                            "additionalProperties": false,
                            "properties": { "value": { "type": "string" } }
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

        generatedCode.Should().Contain("public class Body");
        generatedCode.Should().NotContain("public sealed class Body");
        generatedCode.Should().NotContain("BodySerializationMethod.UrlEncoded");
    }

    [TestCategory("Integration")]
    [TestMethod]
    [DataRow(UrlEncodedSpec)]
    [DataRow(JsonSpec)]
    public async Task Generated_Code_Compiles(string spec)
    {
        string generatedCode = await GenerateCode(spec);

        BuildHelper.BuildCSharp(generatedCode).Should().BeTrue();
    }

    private static async Task<string> GenerateCode(string spec)
    {
        string swaggerFile = await SwaggerFileHelper.CreateSwaggerJsonFile(spec);
        var generator = await RefitGenerator.CreateAsync(new RefitGeneratorSettings { OpenApiPath = swaggerFile });
        return generator.Generate();
    }
}
