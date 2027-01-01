using AwesomeAssertions;
using Refitter.Core;
using Refitter.Tests.Build;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests.Scenarios;

/// <summary>
/// GHSA-v8p4-mvv2-r9w8: an array schema with items: false on a request body must not generate
/// an unconstrained IEnumerable&lt;object&gt; that serializes undeclared caller properties.
/// </summary>
[TestClass]
public class BooleanItemsConstraintTests
{
    private const string AttackSpec = """
        {
          "openapi": "3.1.0",
          "info": { "title": "BooleanItemsProbe", "version": "1.0.0" },
          "paths": {
            "/submit": {
              "post": {
                "operationId": "Submit",
                "requestBody": {
                  "required": true,
                  "content": {
                    "application/json": {
                      "schema": { "type": "array", "items": false }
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
          "info": { "title": "BooleanItemsProbe", "version": "1.0.0" },
          "paths": {
            "/submit": {
              "post": {
                "operationId": "Submit",
                "requestBody": {
                  "required": true,
                  "content": {
                    "application/json": {
                      "schema": { "type": "array", "items": { "type": "string" } }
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
    public async Task False_Items_Request_Array_Does_Not_Widen_To_Object_Items()
    {
        string generatedCode = await GenerateCode(AttackSpec);

        generatedCode.Should().NotContain("IEnumerable<object>");
        generatedCode.Should().NotContain("ICollection<object>");
        generatedCode.Should().Contain("Task Submit([Body] IEnumerable<Body> body);");
        generatedCode.Should().Contain("public class Body");
    }

    [TestMethod]
    public async Task String_Items_Control_Still_Generates_Typed_Array()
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
