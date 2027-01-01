using AwesomeAssertions;
using Refitter.Core;
using Refitter.Tests.Build;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests.Scenarios;

/// <summary>
/// GHSA-6xvf-c4hm-227x: Refit formats path parameters with ToString(), so an object path parameter
/// can serialize caller-owned fields into the request URI.
/// </summary>
[TestClass]
public class ObjectPathParameterTests
{
    private const string AttackSpec = """
        {
          "openapi": "3.0.3",
          "info": { "title": "PathObjectAttack", "version": "1.0.0" },
          "paths": {
            "/capture/{routeValue}": {
              "get": {
                "operationId": "GetProbe",
                "parameters": [
                  {
                    "name": "routeValue",
                    "in": "path",
                    "required": true,
                    "schema": { "type": "object" }
                  }
                ],
                "responses": { "204": { "description": "No Content" } }
              }
            }
          }
        }
        """;

    private const string ControlSpec = """
        {
          "openapi": "3.0.3",
          "info": { "title": "PathObjectControl", "version": "1.0.0" },
          "paths": {
            "/capture/{routeValue}": {
              "get": {
                "operationId": "GetProbe",
                "parameters": [
                  {
                    "name": "routeValue",
                    "in": "path",
                    "required": true,
                    "schema": { "type": "string" }
                  }
                ],
                "responses": { "204": { "description": "No Content" } }
              }
            }
          }
        }
        """;

    [TestMethod]
    public async Task Rejects_Bare_Object_Path_Parameter()
    {
        var act = async () => await GenerateCode(AttackSpec);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*path parameter 'routeValue'*object*");
    }

    [TestMethod]
    public async Task Accepts_String_Path_Parameter()
    {
        string generatedCode = await GenerateCode(ControlSpec);

        generatedCode.Should().Contain("Task GetProbe(string routeValue);");
    }

    [TestCategory("Integration")]
    [TestMethod]
    public async Task String_Path_Parameter_Code_Compiles()
    {
        string generatedCode = await GenerateCode(ControlSpec);

        BuildHelper.BuildCSharp(generatedCode).Should().BeTrue();
    }

    private static async Task<string> GenerateCode(string spec)
    {
        string swaggerFile = await SwaggerFileHelper.CreateSwaggerJsonFile(spec);
        var generator = await RefitGenerator.CreateAsync(new RefitGeneratorSettings { OpenApiPath = swaggerFile });
        return generator.Generate();
    }
}
