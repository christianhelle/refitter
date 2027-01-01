using AwesomeAssertions;
using Refitter.Core;
using Refitter.Tests.Build;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests.Scenarios;

/// <summary>
/// GHSA-46gj-6x8m-2cwh: a request DTO closed with unevaluatedProperties: false must not emit
/// JsonExtensionData that can serialize undeclared fields.
/// </summary>
[TestClass]
public class UnevaluatedPropertiesTests
{
    private const string AttackSpec = """
        {
          "openapi": "3.1.0",
          "info": { "title": "UnevalProbe", "version": "1.0.0" },
          "paths": {
            "/submit": {
              "post": {
                "operationId": "Submit",
                "requestBody": {
                  "required": true,
                  "content": {
                    "application/json": {
                      "schema": { "$ref": "#/components/schemas/Payload" }
                    }
                  }
                },
                "responses": { "204": { "description": "ok" } }
              }
            }
          },
          "components": {
            "schemas": {
              "Payload": {
                "type": "object",
                "properties": { "publicValue": { "type": "string" } },
                "unevaluatedProperties": false
              }
            }
          }
        }
        """;

    [TestMethod]
    public async Task Closed_Unevaluated_Properties_Body_Does_Not_Emit_Extension_Data()
    {
        string generatedCode = await GenerateCode(AttackSpec);

        generatedCode.Should().Contain("Task Submit([Body] Payload body);");
        generatedCode.Should().NotContain("JsonExtensionData");
        generatedCode.Should().NotContain("AdditionalProperties");
    }

    [TestCategory("Integration")]
    [TestMethod]
    public async Task Generated_Code_Compiles()
    {
        string generatedCode = await GenerateCode(AttackSpec);

        BuildHelper.BuildCSharp(generatedCode).Should().BeTrue();
    }

    private static async Task<string> GenerateCode(string spec)
    {
        string swaggerFile = await SwaggerFileHelper.CreateSwaggerJsonFile(spec);
        var generator = await RefitGenerator.CreateAsync(new RefitGeneratorSettings { OpenApiPath = swaggerFile });
        return generator.Generate();
    }
}
