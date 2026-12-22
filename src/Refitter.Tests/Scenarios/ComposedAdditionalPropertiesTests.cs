using AwesomeAssertions;
using NSwag;
using Refitter.Core;
using Refitter.Tests.Build;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests.Scenarios;

/// <summary>
/// GHSA-8v7v-fpgr-wqwj: disabling default additional properties must also apply to inline schemas
/// composed into a named component, not only the component schema itself.
/// </summary>
[TestClass]
public class ComposedAdditionalPropertiesTests
{
    private const string OpenApiSpec = """
        openapi: 3.0.3
        info: { title: Composed, version: 1.0.0 }
        paths:
          /payload:
            get:
              operationId: GetPayload
              responses:
                '200':
                  description: ok
                  content:
                    application/json:
                      schema: { $ref: '#/components/schemas/Payload' }
        components:
          schemas:
            Payload:
              allOf:
                - type: object
                  properties:
                    declared: { type: string }
        """;

    [TestMethod]
    public async Task Does_Not_Generate_Extension_Data_For_Inline_Composed_Branches()
    {
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerFile(OpenApiSpec);
        var settings = new RefitGeneratorSettings
        {
            OpenApiPath = swaggerFile,
            GenerateDefaultAdditionalProperties = false
        };
        var generator = await RefitGenerator.CreateAsync(settings);

        var generatedCode = generator.Generate();

        generatedCode.Should().Contain("public string Declared");
        generatedCode.Should().NotContain("JsonExtensionData");
    }

    [TestMethod]
    public async Task Mutator_Disables_Additional_Properties_On_Inline_AllOf_Branches()
    {
        var document = await OpenApiDocument.FromJsonAsync("""
            {
              "openapi": "3.0.1",
              "info": { "title": "Test", "version": "1.0" },
              "paths": {},
              "components": {
                "schemas": {
                  "Payload": {
                    "allOf": [
                      { "type": "object", "properties": { "declared": { "type": "string" } } }
                    ]
                  }
                }
              }
            }
            """);

        new DisableAdditionalPropertiesMutator(generateDefaultAdditionalProperties: false).Mutate(document);

        document.Components.Schemas["Payload"].ActualSchema.AllOf.First()
            .ActualSchema.AllowAdditionalProperties.Should().BeFalse();
    }

    [TestMethod]
    [TestCategory("Integration")]
    public async Task Keeps_Schema_Valued_Additional_Properties_While_Closing_Defaults()
    {
        const string spec = """
            {
              "openapi": "3.0.3",
              "info": { "title": "Explicit", "version": "1.0.0" },
              "paths": {
                "/labels": {
                  "get": {
                    "operationId": "GetLabels",
                    "responses": {
                      "200": {
                        "description": "ok",
                        "content": {
                          "application/json": { "schema": { "$ref": "#/components/schemas/Labels" } }
                        }
                      }
                    }
                  }
                },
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
                },
                "/plain": {
                  "get": {
                    "operationId": "GetPlain",
                    "responses": {
                      "200": {
                        "description": "ok",
                        "content": {
                          "application/json": { "schema": { "$ref": "#/components/schemas/Plain" } }
                        }
                      }
                    }
                  }
                }
              },
              "components": {
                "schemas": {
                  "Labels": {
                    "type": "object",
                    "properties": { "name": { "type": "string" } },
                    "additionalProperties": { "type": "string" }
                  },
                  "Payload": {
                    "allOf": [
                      {
                        "type": "object",
                        "properties": { "declared": { "type": "string" } },
                        "additionalProperties": { "type": "string" }
                      }
                    ]
                  },
                  "Plain": {
                    "type": "object",
                    "properties": { "value": { "type": "string" } }
                  }
                }
              }
            }
            """;
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerJsonFile(spec);
        var settings = new RefitGeneratorSettings
        {
            OpenApiPath = swaggerFile,
            GenerateDefaultAdditionalProperties = false
        };
        var generator = await RefitGenerator.CreateAsync(settings);

        var generatedCode = generator.Generate();

        var labels = Section(generatedCode, "class Labels");
        labels.Should().Contain("AdditionalProperties");
        var composed = Section(generatedCode, "class Anonymous");
        composed.Should().Contain("AdditionalProperties");
        Section(generatedCode, "class Plain").Should().NotContain("AdditionalProperties");
        BuildHelper.BuildCSharp(generatedCode).Should().BeTrue();
    }

    private static string Section(string code, string marker)
    {
        var start = code.IndexOf(marker, StringComparison.Ordinal);
        start.Should().BeGreaterThanOrEqualTo(0);
        var end = code.IndexOf("class ", start + marker.Length, StringComparison.Ordinal);
        return end < 0 ? code.Substring(start) : code.Substring(start, end - start);
    }
}
