using AwesomeAssertions;
using Refitter.Core;
using Refitter.Tests.Build;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests.Scenarios;

/// <summary>
/// GHSA-m9c7-x7p2-g22x: a request array closed with unevaluatedItems: false must not generate
/// IEnumerable&lt;object&gt; and serialize undeclared caller properties.
/// </summary>
[TestClass]
public class UnevaluatedItemsConstraintTests
{
    private const string AttackSpec = """
        {
          "openapi": "3.1.0",
          "info": { "title": "UnevaluatedItemsProbe", "version": "1.0.0" },
          "paths": {
            "/submit": {
              "post": {
                "operationId": "Submit",
                "requestBody": {
                  "required": true,
                  "content": {
                    "application/json": {
                      "schema": {
                        "type": "array",
                        "unevaluatedItems": false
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

    private const string ControlSpec = """
        {
          "openapi": "3.1.0",
          "info": { "title": "UnevaluatedItemsProbe", "version": "1.0.0" },
          "paths": {
            "/submit": {
              "post": {
                "operationId": "Submit",
                "requestBody": {
                  "required": true,
                  "content": {
                    "application/json": {
                      "schema": {
                        "type": "array",
                        "items": { "type": "string" }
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
    public async Task False_Unevaluated_Items_Does_Not_Widen_To_Object_Items()
    {
        string generatedCode = await GenerateCode(AttackSpec);

        generatedCode.Should().NotContain("IEnumerable<object>");
        generatedCode.Should().NotContain("Collection<object>");
        generatedCode.Should().Contain("Task Submit([Body] IEnumerable<Body> body);");
    }

    [TestMethod]
    public async Task Typed_Items_Control_Remains_Typed()
    {
        string generatedCode = await GenerateCode(ControlSpec);

        generatedCode.Should().Contain("Task Submit([Body] IEnumerable<string> body);");
    }

    [TestCategory("Integration")]
    [TestMethod]
    [DataRow(AttackSpec)]
    [DataRow(ControlSpec)]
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
