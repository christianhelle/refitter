using AwesomeAssertions;
using Refitter.Core;
using Refitter.Tests.Build;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests.Scenarios;

/// <summary>
/// GHSA-hh49-wg4v-47vv: Refit's deepObject query serialization enumerates runtime subtype properties,
/// so the generated query DTO must be sealed to keep the declared schema boundary.
/// </summary>
[TestClass]
public class DeepObjectQuerySubtypeLeakTests
{
    private const string DeepObjectSpec = """
        {
          "openapi": "3.0.3",
          "info": { "title": "DeepObjectProbe", "version": "1.0.0" },
          "paths": {
            "/search": {
              "get": {
                "operationId": "Search",
                "parameters": [
                  {
                    "name": "filter",
                    "in": "query",
                    "style": "deepObject",
                    "explode": true,
                    "required": true,
                    "schema": {
                      "type": "object",
                      "additionalProperties": false,
                      "properties": { "label": { "type": "string" } }
                    }
                  }
                ],
                "responses": { "200": { "description": "ok" } }
              }
            }
          }
        }
        """;

    private const string PlainQuerySpec = """
        {
          "openapi": "3.0.3",
          "info": { "title": "PlainQueryProbe", "version": "1.0.0" },
          "paths": {
            "/search": {
              "get": {
                "operationId": "Search",
                "parameters": [
                  {
                    "name": "filter",
                    "in": "query",
                    "schema": {
                      "type": "object",
                      "additionalProperties": false,
                      "properties": { "label": { "type": "string" } }
                    }
                  }
                ],
                "responses": { "200": { "description": "ok" } }
              }
            }
          }
        }
        """;

    [TestMethod]
    public async Task DeepObject_Query_Model_Is_Sealed()
    {
        string generatedCode = await GenerateCode(DeepObjectSpec);

        generatedCode.Should().Contain("[Query] Filter filter");
        generatedCode.Should().Contain("public sealed class Filter");
        generatedCode.Should().Contain("public string Label { get; set; }");
    }

    [TestMethod]
    public async Task Plain_Query_Model_Remains_Unsealed()
    {
        string generatedCode = await GenerateCode(PlainQuerySpec);

        generatedCode.Should().Contain("public class Filter");
        generatedCode.Should().NotContain("public sealed class Filter");
    }

    [TestCategory("Integration")]
    [TestMethod]
    [DataRow(DeepObjectSpec)]
    [DataRow(PlainQuerySpec)]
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
