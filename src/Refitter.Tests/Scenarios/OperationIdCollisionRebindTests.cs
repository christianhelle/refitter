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

    private const string EmittedOperationNameCollisionSpec = """
        {
          "openapi": "3.0.3",
          "info": { "title": "EmittedNameApi", "version": "1.0.0" },
          "paths": {
            "/a/List": {
              "get": {
                "operationId": "Duplicate",
                "responses": { "204": { "description": "No content" } }
              }
            },
            "/b/Other": {
              "get": {
                "operationId": "duplicate",
                "responses": { "204": { "description": "No content" } }
              }
            },
            "/users": {
              "get": {
                "operationId": "Users_List",
                "responses": { "204": { "description": "No content" } }
              }
            }
          }
        }
        """;

    private const string FallbackSuffixCollisionSpec = """
        {
          "openapi": "3.0.3",
          "info": { "title": "SuffixApi", "version": "1.0.0" },
          "paths": {
            "/a/items": {
              "get": {
                "operationId": "GetItems",
                "responses": { "204": { "description": "No content" } }
              }
            },
            "/b/items": {
              "get": {
                "operationId": "GetItems",
                "responses": { "204": { "description": "No content" } }
              }
            },
            "/safe": {
              "get": {
                "operationId": "ItemsGet2",
                "responses": { "204": { "description": "No content" } }
              }
            }
          }
        }
        """;

    private const string FallbackOverloadCollisionSpec = """
        {
          "openapi": "3.0.3",
          "info": { "title": "OverloadSuffixApi", "version": "1.0.0" },
          "paths": {
            "/a/items": {
              "get": {
                "operationId": "GetItems",
                "responses": { "204": { "description": "No content" } }
              }
            },
            "/a/items/{id}": {
              "get": {
                "operationId": "GetItems",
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
            "/safe": {
              "get": {
                "operationId": "ItemsGet2",
                "responses": { "204": { "description": "No content" } }
              }
            }
          }
        }
        """;

    private const string TagEqualsTitleCollisionSpec = """
        {
          "openapi": "3.0.3",
          "info": { "title": "RebindApi", "version": "1.0.0" },
          "paths": {
            "/get-user/{id}": {
              "delete": {
                "operationId": "get-user",
                "tags": ["RebindApi"],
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
    public async Task Fallback_Does_Not_Take_Emitted_Operation_Name()
    {
        var generatedCode = await GenerateCode(EmittedOperationNameCollisionSpec);

        generatedCode.Should().MatchRegex(@"\[Get\(""/a/List""\)\]\s+Task List2\(\);");
        generatedCode.Should().MatchRegex(@"\[Get\(""/users""\)\]\s+Task List\(\);");
    }

    [TestMethod]
    public async Task Fallback_Suffix_Does_Not_Take_Explicit_OperationId()
    {
        var generatedCode = await GenerateCode(FallbackSuffixCollisionSpec);

        generatedCode.Should().MatchRegex(@"\[Get\(""/a/items""\)\]\s+Task ItemsGet\(\);");
        generatedCode.Should().MatchRegex(@"\[Get\(""/b/items""\)\]\s+Task ItemsGet3\(\);");
        generatedCode.Should().MatchRegex(@"\[Get\(""/safe""\)\]\s+Task ItemsGet2\(\);");
    }

    [TestMethod]
    public async Task Fallback_Overload_Gets_A_Unique_Name_When_Suffix_Is_Reserved()
    {
        var generatedCode = await GenerateCode(FallbackOverloadCollisionSpec);

        generatedCode.Should().MatchRegex(@"\[Get\(""/a/items""\)\]\s+Task ItemsGet\(\);");
        generatedCode.Should().MatchRegex(@"\[Get\(""/a/items/\{id\}""\)\]\s+Task ItemsGet3\(string id\);");
        generatedCode.Should().MatchRegex(@"\[Get\(""/safe""\)\]\s+Task ItemsGet2\(\);");
    }

    [TestMethod]
    public async Task Colliding_OperationId_Does_Not_Take_A_Path_Derived_No_OperationId_Name()
    {
        const string spec = """
            {
              "openapi": "3.0.3",
              "info": { "title": "SharedFallbackApi", "version": "1.0.0" },
              "paths": {
                "/trusted/items/{id}": {
                  "get": {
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
                "/a/items/{id}": {
                  "get": {
                    "operationId": "GetUser",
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
                },
                "/b/items/{id}": {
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

        var generatedCode = await GenerateCode(spec);

        generatedCode.Should().MatchRegex(@"\[Get\(""/trusted/items/\{id\}""\)\]\s+Task ItemsGet\(long id\);");
        generatedCode.Should().MatchRegex(@"\[Get\(""/a/items/\{id\}""\)\]\s+Task ItemsGet2\(int id\);");
        generatedCode.Should().MatchRegex(@"\[Get\(""/b/items/\{id\}""\)\]\s+Task ItemsGet3\(long id\);");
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

    [TestMethod]
    public async Task ByEndpoint_Fallback_Does_Not_Take_Explicit_Interface_Name()
    {
        var generatedCode = await GenerateCode(
            FallbackSuffixCollisionSpec,
            settings => settings.MultipleInterfaces = MultipleInterfaces.ByEndpoint);

        generatedCode.Should().NotContain("IItemsGet22Endpoint");
        generatedCode.Should().MatchRegex(
            @"(?s)interface IItemsGet2Endpoint\s*\{.*?\[Get\(\""/safe\""\)\]\s+Task Execute\(\);");
        generatedCode.Should().MatchRegex(
            @"(?s)interface IItemsGet3Endpoint\s*\{.*?\[Get\(\""/b/items\""\)\]\s+Task Execute\(\);");
    }

    [TestMethod]
    public async Task ByTag_Group_Key_Matches_Name_Of_Tag_Equal_To_Title()
    {
        var generatedCode = await GenerateCode(
            TagEqualsTitleCollisionSpec,
            settings => settings.MultipleInterfaces = MultipleInterfaces.ByTag);

        generatedCode.Should().Contain("public partial interface IRebindApiApi");
        generatedCode.Should().NotContain("Task GetUser(");
        generatedCode.Should().MatchRegex(
            @"\[Delete\(\""/get-user/\{id\}\""\)\]\s+Task \w+\(string id\);");
        generatedCode.Should().MatchRegex(
            @"\[Get\(\""/user/\{id\}\""\)\]\s+Task \w+\(string id\);");
    }

    [TestCategory("Integration")]
    [TestMethod]
    public async Task Colliding_OperationId_Generated_Code_Builds()
    {
        var generatedCode = await GenerateCode(AttackSpec);

        BuildHelper.BuildCSharp(generatedCode).Should().BeTrue();
    }

    private static async Task<string> GenerateCode(
        string spec,
        Action<RefitGeneratorSettings>? configure = null)
    {
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerJsonFile(spec);
        try
        {
            var settings = new RefitGeneratorSettings
            {
                OpenApiPath = swaggerFile,
                OptionalParameters = true
            };
            configure?.Invoke(settings);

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
