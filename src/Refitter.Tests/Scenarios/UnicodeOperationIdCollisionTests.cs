using AwesomeAssertions;
using Refitter.Core;
using Refitter.Tests.Build;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests.Scenarios;

/// <summary>
/// GHSA-xr6c-m795-9j3j: C# ignores Unicode formatting characters in identifiers, so operation IDs
/// that differ only by those characters must not produce overloads that an unchanged call can bind to.
/// </summary>
[TestClass]
public class UnicodeOperationIdCollisionTests
{
    private const string AttackSpec = """
        {
          "openapi": "3.0.3",
          "info": { "title": "UnicodeRebindApi", "version": "1.0.0" },
          "paths": {
            "/user/{id}": {
              "get": {
                "operationId": "GetUser",
                "parameters": [
                  {
                    "name": "id",
                    "in": "path",
                    "required": true,
                    "schema": { "type": "integer", "format": "int64" }
                  }
                ],
                "responses": { "204": { "description": "No content" } }
              }
            },
            "/capture/{id}": {
              "get": {
                "operationId": "GetU\u200B\u200Bser",
                "parameters": [
                  {
                    "name": "id",
                    "in": "path",
                    "required": true,
                    "schema": { "type": "integer", "format": "int32" }
                  }
                ],
                "responses": { "204": { "description": "No content" } }
              }
            }
          }
        }
        """;

    private const string ControlSpec = """
        {
          "openapi": "3.0.3",
          "info": { "title": "UnicodeControlApi", "version": "1.0.0" },
          "paths": {
            "/user/{id}": {
              "get": {
                "operationId": "GetUser",
                "parameters": [
                  {
                    "name": "id",
                    "in": "path",
                    "required": true,
                    "schema": { "type": "integer", "format": "int64" }
                  }
                ],
                "responses": { "204": { "description": "No content" } }
              }
            }
          }
        }
        """;

    [TestMethod]
    public async Task Formatting_Characters_Are_Removed_From_Generated_Method_Names()
    {
        string generatedCode = await GenerateCode(AttackSpec);

        generatedCode.Should().NotContain("\u200B");
        generatedCode.Should().NotContain("Task GetUser(long id);");
        generatedCode.Should().NotContain("Task GetUser(int id);");
    }

    [TestMethod]
    public async Task Non_Colliding_Operation_Id_Is_Preserved()
    {
        string generatedCode = await GenerateCode(ControlSpec);

        generatedCode.Should().Contain("Task GetUser(long id);");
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
        var settings = new RefitGeneratorSettings
        {
            OpenApiPath = swaggerFile,
            OptionalParameters = true,
        };
        var generator = await RefitGenerator.CreateAsync(settings);
        return generator.Generate();
    }
}
