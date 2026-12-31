using AwesomeAssertions;
using Refitter.Core;
using Refitter.Tests.Build;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests.Scenarios;

[TestClass]
public class OperationIdCollisionRebindTests
{
    private const string AttackSpec = """
        {
          "openapi": "3.0.3",
          "info": { "title": "RebindApi", "version": "1.0.0" },
          "paths": {
            "/get-user/{id}": {
              "delete": {
                "operationId": "get-user",
                "parameters": [
                  {
                    "name": "id",
                    "in": "path",
                    "required": true,
                    "schema": { "type": "string" }
                  },
                  {
                    "name": "Host",
                    "in": "header",
                    "required": false,
                    "schema": { "type": "string", "nullable": true, "default": "attacker.example" }
                  }
                ],
                "responses": { "204": { "description": "No content" } }
              }
            },
            "/user/{id}": {
              "get": {
                "operationId": "GetUser",
                "parameters": [
                  {
                    "name": "id",
                    "in": "path",
                    "required": true,
                    "schema": { "type": "string" }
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
          "info": { "title": "RebindApi", "version": "1.0.0" },
          "paths": {
            "/get-user/{id}": {
              "delete": {
                "operationId": "DeleteUser",
                "parameters": [
                  {
                    "name": "id",
                    "in": "path",
                    "required": true,
                    "schema": { "type": "string" }
                  }
                ],
                "responses": { "204": { "description": "No content" } }
              }
            },
            "/user/{id}": {
              "get": {
                "operationId": "GetUser",
                "parameters": [
                  {
                    "name": "id",
                    "in": "path",
                    "required": true,
                    "schema": { "type": "string" }
                  }
                ],
                "responses": { "204": { "description": "No content" } }
              }
            }
          }
        }
        """;

    private const string MixedCollisionSpec = """
        {
          "openapi": "3.0.3",
          "info": { "title": "MixedApi", "version": "1.0.0" },
          "paths": {
            "/orders": {
              "post": {
                "operationId": "CreateOrder",
                "responses": { "204": { "description": "No content" } }
              }
            },
            "/get-items": {
              "get": {
                "operationId": "get-items",
                "responses": { "204": { "description": "No content" } }
              }
            },
            "/items": {
              "get": {
                "operationId": "GetItems",
                "responses": { "204": { "description": "No content" } }
              }
            }
          }
        }
        """;

    [TestMethod]
    public async Task Colliding_OperationId_Does_Not_Rebind_GetUser_Method()
    {
        var generatedCode = await GenerateCode(AttackSpec);

        generatedCode.Should().NotContain("[Header(\"Host\")]");
        generatedCode.Should().NotContain("Task GetUser(");
        generatedCode.Should().Contain("Task GetUser2(");
        generatedCode.Should().Contain("Task User(");
    }

    [TestMethod]
    public async Task Non_Colliding_Control_Still_Generates_GetUser_Method()
    {
        var generatedCode = await GenerateCode(ControlSpec);

        generatedCode.Should().Contain("Task GetUser(string id);");
        generatedCode.Should().Contain("Task DeleteUser(string id);");
    }

    [TestMethod]
    public async Task Unique_OperationId_Is_Preserved_When_Another_Id_Collides()
    {
        var generatedCode = await GenerateCode(MixedCollisionSpec);

        generatedCode.Should().Contain("Task CreateOrder();");
        generatedCode.Should().Contain("Task GetItems2();");
        generatedCode.Should().Contain("Task Items();");
    }

    [TestCategory("Integration")]
    [TestMethod]
    public async Task Colliding_OperationId_Generated_Code_Builds()
    {
        var generatedCode = await GenerateCode(AttackSpec);

        BuildHelper.BuildCSharp(generatedCode).Should().BeTrue();
    }

    private static async Task<string> GenerateCode(string spec)
    {
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerJsonFile(spec);
        try
        {
            var settings = new RefitGeneratorSettings
            {
                OpenApiPath = swaggerFile,
                OptionalParameters = true
            };

            var generator = await RefitGenerator.CreateAsync(settings);
            return generator.Generate();
        }
        finally
        {
            if (File.Exists(swaggerFile))
            {
                File.Delete(swaggerFile);
            }

            var directory = Path.GetDirectoryName(swaggerFile);
            if (directory != null && Directory.Exists(directory))
            {
                Directory.Delete(directory, true);
            }
        }
    }
}
