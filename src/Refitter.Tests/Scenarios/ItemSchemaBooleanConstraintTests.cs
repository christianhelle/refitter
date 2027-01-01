using AwesomeAssertions;
using Refitter.Core;
using Refitter.Tests.Build;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests.Scenarios;

/// <summary>
/// GHSA-8ggv-q2rm-683x: itemSchema: false on a sequential request body must not leave the
/// request body typed as object and serialize undeclared caller properties.
/// </summary>
[TestClass]
public class ItemSchemaBooleanConstraintTests
{
    private const string AttackSpec = """
        {
          "openapi": "3.2.0",
          "info": { "title": "ItemSchemaProbe", "version": "1.0.0" },
          "paths": {
            "/submit": {
              "post": {
                "operationId": "Submit",
                "requestBody": {
                  "required": true,
                  "content": {
                    "application/json-seq": { "itemSchema": false }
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
          "openapi": "3.2.0",
          "info": { "title": "ItemSchemaProbe", "version": "1.0.0" },
          "paths": {
            "/submit": {
              "post": {
                "operationId": "Submit",
                "requestBody": {
                  "required": true,
                  "content": {
                    "application/json-seq": { "itemSchema": { "type": "string" } }
                  }
                },
                "responses": { "204": { "description": "ok" } }
              }
            }
          }
        }
        """;

    [TestMethod]
    public async Task False_ItemSchema_Does_Not_Widen_Request_Body_To_Object()
    {
        string generatedCode = await GenerateCode(AttackSpec);

        generatedCode.Should().NotContain("object body");
        generatedCode.Should().Contain("Task Submit([Body] IEnumerable<Body> body);");
    }

    [TestMethod]
    public async Task String_ItemSchema_Control_Remains_Typed_Array()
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
