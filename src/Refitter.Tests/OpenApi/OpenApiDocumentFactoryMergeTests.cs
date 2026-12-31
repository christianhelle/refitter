using AwesomeAssertions;
using Newtonsoft.Json.Linq;
using NJsonSchema;
using NSwag;
using Refitter.Core;
using Refitter.Tests.Resources;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests.OpenApi;


[TestClass]
public class OpenApiDocumentFactoryMergeTests
{
    private static readonly DocumentEquivalenceComparer Comparer = new();
    private static readonly DocumentMerger Merger = new(Comparer);
    [TestMethod]
    public async Task Merge_Preserves_Tags_From_Base_Document()
    {
        // Test that when the base document has tags defined, they are preserved in the merge
        var specWithTags = @"openapi: '3.0.0'
info:
  title: API With Tags
  version: '1.0'
tags:
  - name: users
    description: User operations
  - name: pets
    description: Pet operations
paths:
  /users:
    get:
      operationId: listUsers
      tags:
        - users
      responses:
        '200':
          description: Success
";

        var specWithoutTags = @"openapi: '3.0.0'
info:
  title: API Without Tags
  version: '1.0'
paths:
  /products:
    get:
      operationId: listProducts
      responses:
        '200':
          description: Success
";

        var file1 = await TestFile.CreateSwaggerFile(specWithTags, "with-tags.yaml");
        var file2 = await TestFile.CreateSwaggerFile(specWithoutTags, "without-tags.yaml");

        var merged = await OpenApiDocumentFactory.CreateAsync(new[] { file1, file2 });

        merged.Should().NotBeNull();
        merged.Tags.Should().NotBeNull();
        merged.Tags.Should().HaveCount(2);
        merged.Tags.Should().Contain(t => t.Name == "users");
        merged.Tags.Should().Contain(t => t.Name == "pets");
    }

    [TestMethod]
    public async Task Merge_Combines_Tags_From_Multiple_Documents()
    {
        // Test that tags from both documents are merged, testing the tag name selector lambda
        var spec1 = @"openapi: '3.0.0'
info:
  title: API 1
  version: '1.0'
tags:
  - name: users
    description: User operations
paths:
  /users:
    get:
      operationId: listUsers
      tags:
        - users
      responses:
        '200':
          description: Success
";

        var spec2 = @"openapi: '3.0.0'
info:
  title: API 2
  version: '1.0'
tags:
  - name: products
    description: Product operations
  - name: orders
    description: Order operations
paths:
  /products:
    get:
      operationId: listProducts
      tags:
        - products
      responses:
        '200':
          description: Success
";

        var file1 = await TestFile.CreateSwaggerFile(spec1, "api1.yaml");
        var file2 = await TestFile.CreateSwaggerFile(spec2, "api2.yaml");

        var merged = await OpenApiDocumentFactory.CreateAsync(new[] { file1, file2 });

        merged.Should().NotBeNull();
        merged.Tags.Should().NotBeNull();
        merged.Tags.Should().HaveCount(3);
        merged.Tags.Should().Contain(t => t.Name == "users");
        merged.Tags.Should().Contain(t => t.Name == "products");
        merged.Tags.Should().Contain(t => t.Name == "orders");
    }

    [TestMethod]
    public async Task Merge_Does_Not_Duplicate_Tags_With_Same_Name()
    {
        // Test that when multiple documents have the same tag name, it's not duplicated
        var spec1 = @"openapi: '3.0.0'
info:
  title: API 1
  version: '1.0'
tags:
  - name: shared
    description: Shared operations from API 1
paths:
  /users:
    get:
      operationId: listUsers
      tags:
        - shared
      responses:
        '200':
          description: Success
";

        var spec2 = @"openapi: '3.0.0'
info:
  title: API 2
  version: '1.0'
tags:
  - name: shared
    description: Shared operations from API 2
paths:
  /products:
    get:
      operationId: listProducts
      tags:
        - shared
      responses:
        '200':
          description: Success
";

        var file1 = await TestFile.CreateSwaggerFile(spec1, "api1-shared.yaml");
        var file2 = await TestFile.CreateSwaggerFile(spec2, "api2-shared.yaml");

        var merged = await OpenApiDocumentFactory.CreateAsync(new[] { file1, file2 });

        merged.Should().NotBeNull();
        merged.Tags.Should().NotBeNull();
        merged.Tags.Should().HaveCount(1);
        merged.Tags.Should().Contain(t => t.Name == "shared");
    }

    [TestMethod]
    public async Task Merge_Creates_Tags_Collection_When_Base_Has_None_But_Second_Does()
    {
        // Test that when base document has no tags but second document does, tags are added
        var specWithoutTags = @"openapi: '3.0.0'
info:
  title: API Without Tags
  version: '1.0'
paths:
  /users:
    get:
      operationId: listUsers
      responses:
        '200':
          description: Success
";

        var specWithTags = @"openapi: '3.0.0'
info:
  title: API With Tags
  version: '1.0'
tags:
  - name: products
    description: Product operations
paths:
  /products:
    get:
      operationId: listProducts
      tags:
        - products
      responses:
        '200':
          description: Success
";

        var file1 = await TestFile.CreateSwaggerFile(specWithoutTags, "no-tags.yaml");
        var file2 = await TestFile.CreateSwaggerFile(specWithTags, "with-tags.yaml");

        var merged = await OpenApiDocumentFactory.CreateAsync(new[] { file1, file2 });

        merged.Should().NotBeNull();
        merged.Tags.Should().NotBeNull();
        merged.Tags.Should().HaveCount(1);
        merged.Tags.Should().Contain(t => t.Name == "products");
    }

    [TestMethod]
    public async Task PopulateMissingRequiredFields_Handles_External_References()
    {
        // Test that external reference handling works correctly
        var folder = Path.Combine(TestDirectory.Root, Guid.NewGuid().ToString());
        Directory.CreateDirectory(folder);

        var mainSpec = @"{
  ""openapi"": ""3.0.0"",
  ""info"": {
    ""title"": ""Test API"",
    ""version"": ""1.0.0""
  },
  ""paths"": {
    ""/test"": {
      ""get"": {
        ""operationId"": ""getTest"",
        ""responses"": {
          ""200"": {
            ""description"": ""Success"",
            ""content"": {
              ""application/json"": {
                ""schema"": {
                  ""$ref"": ""./components.json#/components/schemas/TestModel""
                }
              }
            }
          }
        }
      }
    }
  }
}";

        var componentsSpec = @"{
  ""components"": {
    ""schemas"": {
      ""TestModel"": {
        ""type"": ""object"",
        ""properties"": {
          ""id"": { ""type"": ""string"" }
        }
      }
    }
  }
}";

        var mainFile = Path.Combine(folder, "test-api.json");
        var componentsFile = Path.Combine(folder, "components.json");
        await File.WriteAllTextAsync(mainFile, mainSpec);
        await File.WriteAllTextAsync(componentsFile, componentsSpec);

        var document = await OpenApiDocumentFactory.CreateAsync(mainFile);

        document.Should().NotBeNull();
        document.Info.Should().NotBeNull();
        document.Info.Title.Should().Be("Test API");
        document.Info.Version.Should().Be("1.0.0");
    }

    [TestMethod]
    public async Task PopulateMissingRequiredFields_Preserves_Existing_Title()
    {
        // Test that when title is present, it's preserved
        var folder = Path.Combine(TestDirectory.Root, Guid.NewGuid().ToString());
        Directory.CreateDirectory(folder);

        var mainSpec = @"{
  ""openapi"": ""3.0.0"",
  ""info"": {
    ""title"": ""My API Spec"",
    ""version"": ""1.0.0""
  },
  ""paths"": {
    ""/test"": {
      ""get"": {
        ""operationId"": ""getTest"",
        ""responses"": {
          ""200"": {
            ""description"": ""Success"",
            ""content"": {
              ""application/json"": {
                ""schema"": {
                  ""$ref"": ""./components.json#/components/schemas/TestModel""
                }
              }
            }
          }
        }
      }
    }
  }
}";

        var componentsSpec = @"{
  ""components"": {
    ""schemas"": {
      ""TestModel"": {
        ""type"": ""object"",
        ""properties"": {
          ""id"": { ""type"": ""string"" }
        }
      }
    }
  }
}";

        var mainFile = Path.Combine(folder, "my-api-spec.json");
        var componentsFile = Path.Combine(folder, "components.json");
        await File.WriteAllTextAsync(mainFile, mainSpec);
        await File.WriteAllTextAsync(componentsFile, componentsSpec);

        var document = await OpenApiDocumentFactory.CreateAsync(mainFile);

        document.Should().NotBeNull();
        document.Info.Should().NotBeNull();
        document.Info.Title.Should().Be("My API Spec");
        document.Info.Version.Should().Be("1.0.0");
    }

    [TestMethod]
    public async Task PopulateMissingRequiredFields_Creates_Info_With_External_Refs()
    {
        // Test that when Info is minimal with external references, it's populated
        var folder = Path.Combine(TestDirectory.Root, Guid.NewGuid().ToString());
        Directory.CreateDirectory(folder);

        var mainSpec = @"{
  ""openapi"": ""3.0.0"",
  ""info"": {
    ""title"": ""Minimal API"",
    ""version"": ""1.0.0""
  },
  ""paths"": {
    ""/test"": {
      ""get"": {
        ""operationId"": ""getTest"",
        ""responses"": {
          ""200"": {
            ""description"": ""Success"",
            ""content"": {
              ""application/json"": {
                ""schema"": {
                  ""$ref"": ""./components.json#/components/schemas/TestModel""
                }
              }
            }
          }
        }
      }
    }
  }
}";

        var componentsSpec = @"{
  ""components"": {
    ""schemas"": {
      ""TestModel"": {
        ""type"": ""object"",
        ""properties"": {
          ""id"": { ""type"": ""string"" }
        }
      }
    }
  }
}";

        var mainFile = Path.Combine(folder, "minimal-info.json");
        var componentsFile = Path.Combine(folder, "components.json");
        await File.WriteAllTextAsync(mainFile, mainSpec);
        await File.WriteAllTextAsync(componentsFile, componentsSpec);

        var document = await OpenApiDocumentFactory.CreateAsync(mainFile);

        document.Should().NotBeNull();
        document.Info.Should().NotBeNull();
        document.Info.Title.Should().NotBeNullOrEmpty();
        document.Info.Version.Should().NotBeNullOrEmpty();
    }

    [TestMethod]
    public async Task Merge_Handles_Three_Documents_With_Tags()
    {
        // Test merging more than two documents with various tag scenarios
        var spec1 = @"openapi: '3.0.0'
info:
  title: API 1
  version: '1.0'
tags:
  - name: users
paths:
  /users:
    get:
      operationId: listUsers
      responses:
        '200':
          description: Success
";

        var spec2 = @"openapi: '3.0.0'
info:
  title: API 2
  version: '1.0'
tags:
  - name: products
paths:
  /products:
    get:
      operationId: listProducts
      responses:
        '200':
          description: Success
";

        var spec3 = @"openapi: '3.0.0'
info:
  title: API 3
  version: '1.0'
tags:
  - name: orders
  - name: users
paths:
  /orders:
    get:
      operationId: listOrders
      responses:
        '200':
          description: Success
";

        var file1 = await TestFile.CreateSwaggerFile(spec1, "api1.yaml");
        var file2 = await TestFile.CreateSwaggerFile(spec2, "api2.yaml");
        var file3 = await TestFile.CreateSwaggerFile(spec3, "api3.yaml");

        var merged = await OpenApiDocumentFactory.CreateAsync(new[] { file1, file2, file3 });

        merged.Should().NotBeNull();
        merged.Tags.Should().NotBeNull();
        merged.Tags.Should().HaveCount(3);
        merged.Tags.Should().Contain(t => t.Name == "users");
        merged.Tags.Should().Contain(t => t.Name == "products");
        merged.Tags.Should().Contain(t => t.Name == "orders");
    }

    [TestMethod]
    public async Task Merge_For_NonConflicting_Documents_Returns_A_New_Document_Without_Mutating_Inputs()
    {
        const string baseSpec = """
            openapi: '3.0.0'
            info:
              title: Base API
              version: '1.0'
            tags:
              - name: users
                description: User operations
            paths:
              /users:
                get:
                  operationId: listUsersBase
                  tags:
                    - users
                  responses:
                    '200':
                      description: Base users
            components:
              schemas:
                User:
                  type: object
                  properties:
                    id:
                      type: string
            """;

        const string secondSpec = """
            openapi: '3.0.0'
            info:
              title: Second API
              version: '1.0'
            tags:
              - name: orders
                description: Order operations
            paths:
              /orders:
                get:
                  operationId: listOrders
                  tags:
                    - orders
                  responses:
                    '200':
                      description: Orders
            components:
              schemas:
                Order:
                  type: object
                  properties:
                    orderId:
                      type: string
            """;

        var baseDocument = await OpenApiYamlDocument.FromYamlAsync(baseSpec);
        var secondDocument = await OpenApiYamlDocument.FromYamlAsync(secondSpec);

        var merged = InvokeMerge(baseDocument, secondDocument);

        merged.Should().NotBeSameAs(baseDocument);
        merged.Paths.Should().ContainKeys("/users", "/orders");
        merged.Components.Schemas.Should().ContainKeys("User", "Order");
        merged.Tags.Should().Contain(t => t.Name == "users");
        merged.Tags.Should().Contain(t => t.Name == "orders");

        baseDocument.Paths.Should().ContainSingle().Which.Key.Should().Be("/users");
        baseDocument.Components.Schemas.Should().ContainSingle().Which.Key.Should().Be("User");
        baseDocument.Tags.Should().ContainSingle().Which.Name.Should().Be("users");

        secondDocument.Paths.Should().ContainSingle().Which.Key.Should().Be("/orders");
        secondDocument.Components.Schemas.Should().ContainSingle().Which.Key.Should().Be("Order");
        secondDocument.Tags.Should().ContainSingle().Which.Name.Should().Be("orders");
    }

    [TestMethod]
    public async Task Merge_With_Equivalent_Recursive_Schema_Duplicate_Ignores_Duplicate()
    {
        const string baseSpec = """
            {
              "openapi": "3.0.0",
              "info": {
                "title": "Base API",
                "version": "1.0"
              },
              "paths": {
                "/nodes": {
                  "get": {
                    "operationId": "ListNodes",
                    "responses": {
                      "200": {
                        "description": "Success",
                        "content": {
                          "application/json": {
                            "schema": {
                              "$ref": "#/components/schemas/Node"
                            }
                          }
                        }
                      }
                    }
                  }
                }
              },
              "components": {
                "schemas": {
                  "Node": {
                    "type": "object",
                    "properties": {
                      "id": {
                        "type": "string"
                      },
                      "next": {
                        "$ref": "#/components/schemas/Node"
                      }
                    }
                  }
                }
              }
            }
            """;

        const string secondSpec = """
            {
              "openapi": "3.0.0",
              "info": {
                "title": "Second API",
                "version": "1.0"
              },
              "paths": {
                "/linked-list": {
                  "get": {
                    "operationId": "GetLinkedList",
                    "responses": {
                      "200": {
                        "description": "Success",
                        "content": {
                          "application/json": {
                            "schema": {
                              "$ref": "#/components/schemas/Node"
                            }
                          }
                        }
                      }
                    }
                  }
                }
              },
              "components": {
                "schemas": {
                  "Node": {
                    "properties": {
                      "next": {
                        "$ref": "#/components/schemas/Node"
                      },
                      "id": {
                        "type": "string"
                      }
                    },
                    "type": "object"
                  }
                }
              }
            }
            """;

        var baseDocument = await ParseJsonDocument(baseSpec);
        var secondDocument = await ParseJsonDocument(secondSpec);

        var merged = InvokeMerge(baseDocument, secondDocument);

        merged.Paths.Should().ContainKeys("/nodes", "/linked-list");
        merged.Components.Schemas.Should().ContainSingle().Which.Key.Should().Be("Node");
        baseDocument.Paths.Should().ContainSingle().Which.Key.Should().Be("/nodes");
        secondDocument.Paths.Should().ContainSingle().Which.Key.Should().Be("/linked-list");
    }

    [TestMethod]
    public async Task Merge_With_Collisions_Throws_And_Does_Not_Mutate_Inputs()
    {
        const string baseSpec = """
            openapi: '3.0.0'
            info:
              title: Base API
              version: '1.0'
            tags:
              - name: users
                description: User operations
            paths:
              /users:
                get:
                  operationId: listUsersBase
                  tags:
                    - users
                  responses:
                    '200':
                      description: Base users
            components:
              schemas:
                User:
                  type: object
                  properties:
                    id:
                      type: string
            """;

        const string secondSpec = """
            openapi: '3.0.0'
            info:
              title: Second API
              version: '1.0'
            tags:
              - name: orders
                description: Order operations
            paths:
              /users:
                get:
                  operationId: listUsersSecond
                  tags:
                    - users
                  responses:
                    '200':
                      description: Second users
              /orders:
                get:
                  operationId: listOrders
                  tags:
                    - orders
                  responses:
                    '200':
                      description: Orders
            components:
              schemas:
                User:
                  type: object
                  properties:
                    email:
                      type: string
                Order:
                  type: object
                  properties:
                    orderId:
                      type: string
            """;

        var baseDocument = await OpenApiYamlDocument.FromYamlAsync(baseSpec);
        var secondDocument = await OpenApiYamlDocument.FromYamlAsync(secondSpec);

        var act = () => InvokeMerge(baseDocument, secondDocument);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*duplicate path '/users'*");

        baseDocument.Paths.Should().ContainSingle().Which.Key.Should().Be("/users");
        baseDocument.Components.Schemas.Should().ContainSingle().Which.Key.Should().Be("User");
        baseDocument.Tags.Should().ContainSingle().Which.Name.Should().Be("users");

        secondDocument.Paths.Should().ContainKeys("/users", "/orders");
        secondDocument.Components.Schemas.Should().ContainKeys("User", "Order");
        secondDocument.Tags.Should().Contain(t => t.Name == "orders");
    }

    [TestMethod]
    public async Task Merge_With_Schema_Collision_Throws_And_Does_Not_Mutate_Inputs()
    {
        const string baseSpec = """
            {
              "openapi": "3.0.0",
              "info": {
                "title": "Base API",
                "version": "1.0"
              },
              "paths": {
                "/users": {
                  "get": {
                    "operationId": "ListUsers",
                    "responses": {
                      "200": {
                        "description": "Success"
                      }
                    }
                  }
                }
              },
              "components": {
                "schemas": {
                  "Shared": {
                    "type": "object",
                    "properties": {
                      "id": {
                        "type": "string"
                      }
                    }
                  }
                }
              }
            }
            """;

        const string secondSpec = """
            {
              "openapi": "3.0.0",
              "info": {
                "title": "Second API",
                "version": "1.0"
              },
              "paths": {
                "/orders": {
                  "get": {
                    "operationId": "ListOrders",
                    "responses": {
                      "200": {
                        "description": "Success"
                      }
                    }
                  }
                }
              },
              "components": {
                "schemas": {
                  "Shared": {
                    "type": "object",
                    "properties": {
                      "email": {
                        "type": "string"
                      }
                    }
                  }
                }
              }
            }
            """;

        var baseDocument = await ParseJsonDocument(baseSpec);
        var secondDocument = await ParseJsonDocument(secondSpec);

        var act = () => InvokeMerge(baseDocument, secondDocument);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*duplicate schema 'Shared'*");

        baseDocument.Paths.Should().ContainSingle().Which.Key.Should().Be("/users");
        baseDocument.Components.Schemas.Should().ContainSingle().Which.Key.Should().Be("Shared");
        secondDocument.Paths.Should().ContainSingle().Which.Key.Should().Be("/orders");
        secondDocument.Components.Schemas.Should().ContainSingle().Which.Key.Should().Be("Shared");
        secondDocument.Components.Schemas["Shared"].Properties.Should().ContainKey("email");
    }

    [TestMethod]
    public async Task Merge_With_Security_Scheme_Collision_Throws_And_Does_Not_Mutate_Inputs()
    {
        const string baseSpec = """
            {
              "swagger": "2.0",
              "info": {
                "title": "Base API",
                "version": "1.0"
              },
              "paths": {
                "/users": {
                  "get": {
                    "operationId": "ListUsers",
                    "responses": {
                      "200": {
                        "description": "Success"
                      }
                    }
                  }
                }
              },
              "securityDefinitions": {
                "ApiKey": {
                  "type": "apiKey",
                  "name": "X-Base-Key",
                  "in": "header"
                }
              }
            }
            """;

        const string secondSpec = """
            {
              "swagger": "2.0",
              "info": {
                "title": "Second API",
                "version": "1.0"
              },
              "paths": {
                "/orders": {
                  "get": {
                    "operationId": "ListOrders",
                    "responses": {
                      "200": {
                        "description": "Success"
                      }
                    }
                  }
                }
              },
              "securityDefinitions": {
                "ApiKey": {
                  "type": "apiKey",
                  "name": "X-Second-Key",
                  "in": "header"
                }
              }
            }
            """;

        var baseDocument = await ParseJsonDocument(baseSpec);
        var secondDocument = await ParseJsonDocument(secondSpec);

        var act = () => InvokeMerge(baseDocument, secondDocument);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*duplicate security scheme 'ApiKey'*");

        baseDocument.Paths.Should().ContainSingle().Which.Key.Should().Be("/users");
        baseDocument.SecurityDefinitions.Should().ContainSingle().Which.Key.Should().Be("ApiKey");
        baseDocument.SecurityDefinitions["ApiKey"].Name.Should().Be("X-Base-Key");
        secondDocument.Paths.Should().ContainSingle().Which.Key.Should().Be("/orders");
        secondDocument.SecurityDefinitions.Should().ContainSingle().Which.Key.Should().Be("ApiKey");
        secondDocument.SecurityDefinitions["ApiKey"].Name.Should().Be("X-Second-Key");
    }

    [TestMethod]
    public async Task Merge_With_Base_Tags_Null_And_Swagger2_Only_Incoming_Document_Merges_Without_Creating_Tags()
    {
        const string baseSpec = """
            {
              "openapi": "3.0.0",
              "info": {
                "title": "Base API",
                "version": "1.0"
              },
              "paths": {
                "/users": {
                  "get": {
                    "operationId": "ListUsers",
                    "responses": {
                      "200": {
                        "description": "Success"
                      }
                    }
                  }
                }
              }
            }
            """;

        const string swagger2IncomingSpec = """
            {
              "swagger": "2.0",
              "info": {
                "title": "Legacy API",
                "version": "1.0"
              },
              "paths": {
                "/orders": {
                  "get": {
                    "operationId": "ListOrders",
                    "responses": {
                      "200": {
                        "description": "Success"
                      }
                    }
                  }
                }
              },
              "definitions": {
                "LegacyOrder": {
                  "type": "object",
                  "properties": {
                    "id": {
                      "type": "string"
                    }
                  }
                }
              }
            }
            """;

        var baseDocument = await ParseJsonDocument(baseSpec);
        var swagger2IncomingDocument = await ParseJsonDocument(swagger2IncomingSpec);

        var merged = InvokeMerge(baseDocument, swagger2IncomingDocument);

        merged.Tags.Should().BeEmpty();
        merged.Paths.Should().ContainKeys("/users", "/orders");
        merged.Definitions.Should().ContainKey("LegacyOrder");
        baseDocument.Tags.Should().BeEmpty();
        baseDocument.Definitions.Should().BeEmpty();
    }

    [TestMethod]
    public async Task Merge_With_Sanitized_Tag_Collision_Throws_And_Does_Not_Mutate_Inputs()
    {
        const string baseSpec = """
            {
              "openapi": "3.0.3",
              "info": {
                "title": "Trusted base",
                "version": "1.0.0"
              },
              "tags": [
                {
                  "name": "Billing API",
                  "description": "[!INCLUDE [private tag docs](../../tag-secret.md)]"
                }
              ],
              "paths": {}
            }
            """;

        const string secondarySpec = """
            {
              "openapi": "3.0.3",
              "info": {
                "title": "Untrusted secondary",
                "version": "1.0.0"
              },
              "tags": [
                {
                  "name": "Billing-API",
                  "description": "Untrusted tag text"
                }
              ],
              "paths": {
                "/probe": {
                  "get": {
                    "tags": ["Billing-API"],
                    "responses": {
                      "200": {
                        "description": "ok"
                      }
                    }
                  }
                }
              }
            }
            """;

        var baseDocument = await ParseJsonDocument(baseSpec);
        var secondaryDocument = await ParseJsonDocument(secondarySpec);

        var act = () => Merger.Merge([baseDocument, secondaryDocument], MultipleInterfaces.ByTag);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*'Billing API'*'Billing-API'*");

        baseDocument.Tags.Should().ContainSingle().Which.Name.Should().Be("Billing API");
        secondaryDocument.Tags.Should().ContainSingle().Which.Name.Should().Be("Billing-API");
    }

    [TestMethod]
    public async Task Merge_With_Operation_Tag_Sanitized_Collision_Throws()
    {
        const string baseSpec = """
            {
              "openapi": "3.0.3",
              "info": {
                "title": "Trusted base",
                "version": "1.0.0"
              },
              "tags": [
                {
                  "name": "Billing API",
                  "description": "Trusted description"
                }
              ],
              "paths": {}
            }
            """;

        const string secondarySpec = """
            {
              "openapi": "3.0.3",
              "info": {
                "title": "Untrusted secondary",
                "version": "1.0.0"
              },
              "paths": {
                "/probe": {
                  "get": {
                    "tags": ["Billing-API"],
                    "responses": {
                      "200": {
                        "description": "ok"
                      }
                    }
                  }
                }
              }
            }
            """;

        var baseDocument = await ParseJsonDocument(baseSpec);
        var secondaryDocument = await ParseJsonDocument(secondarySpec);

        var act = () => Merger.Merge([baseDocument, secondaryDocument], MultipleInterfaces.ByTag);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*'Billing API'*'Billing-API'*");
    }

    [TestMethod]
    public async Task Merge_Allows_Sanitized_Tag_Collision_When_Not_Grouping_By_Tag()
    {
        const string baseSpec = """
            {
              "openapi": "3.0.3",
              "info": {
                "title": "Trusted base",
                "version": "1.0.0"
              },
              "tags": [
                {
                  "name": "Billing API",
                  "description": "Trusted description"
                }
              ],
              "paths": {}
            }
            """;

        const string secondarySpec = """
            {
              "openapi": "3.0.3",
              "info": {
                "title": "Untrusted secondary",
                "version": "1.0.0"
              },
              "tags": [
                {
                  "name": "Billing-API",
                  "description": "Untrusted tag text"
                }
              ],
              "paths": {
                "/probe": {
                  "get": {
                    "tags": ["Billing-API"],
                    "responses": {
                      "200": {
                        "description": "ok"
                      }
                    }
                  }
                }
              }
            }
            """;

        var baseDocument = await ParseJsonDocument(baseSpec);
        var secondaryDocument = await ParseJsonDocument(secondarySpec);

        var merged = Merger.Merge([baseDocument, secondaryDocument], MultipleInterfaces.Unset);

        merged.Tags.Should().HaveCount(2);
        merged.Tags.Should().Contain(t => t.Name == "Billing API");
        merged.Tags.Should().Contain(t => t.Name == "Billing-API");
        merged.Paths.Should().ContainKey("/probe");
    }

    [TestMethod]
    public void CreateCanonicalSchemaToken_Emits_Complex_Schema_Shape_Without_Nulls()
    {
        var schema = new JsonSchema
        {
            Type = JsonObjectType.Object,
            AllowAdditionalProperties = false,
            AdditionalPropertiesSchema = new JsonSchema
            {
                Type = JsonObjectType.String
            },
            Item = new JsonSchema
            {
                Type = JsonObjectType.Integer
            },
            ExtensionData = new Dictionary<string, object?>
            {
                ["x-meta"] = new Dictionary<string, object?>
                {
                    ["beta"] = 2,
                    ["alpha"] = 1
                }
            }
        };
        schema.RequiredProperties.Add("name");
        schema.Properties["name"] = new JsonSchemaProperty
        {
            Type = JsonObjectType.String
        };
        schema.AllOf.Add(new JsonSchema { Type = JsonObjectType.String });
        schema.OneOf.Add(new JsonSchema { Type = JsonObjectType.Integer });
        schema.AnyOf.Add(new JsonSchema { Type = JsonObjectType.Boolean });
        schema.Enumeration.Add("active");
        schema.Enumeration.Add(null);

        var token = InvokeCreateCanonicalSchemaToken(schema, new HashSet<JsonSchema>());

        token.Should().BeOfType<JObject>();
        var json = (JObject)token;
        json.Should().ContainKey("type");
        json["type"]!.Value<string>().Should().Be("Object");
        json.Should().ContainKey("allowAdditionalProperties");
        json["allowAdditionalProperties"]!.Type.Should().Be(JTokenType.Boolean);
        json.Should().ContainKey("additionalProperties");
        json["additionalProperties"]!["type"]!.Value<string>().Should().Be("String");
        json.Should().ContainKey("items");
        json["items"]!["type"]!.Value<string>().Should().Be("Integer");
        json.Should().ContainKey("allOf");
        json.Should().ContainKey("oneOf");
        json.Should().ContainKey("anyOf");
        json.Should().ContainKey("required");
        json["required"]!.Should().BeOfType<JArray>().Which.Select(value => value!.Value<string>()).Should().ContainSingle().Which.Should().Be("name");
        json.Should().ContainKey("properties");
        json["properties"]!["name"]!["type"]!.Value<string>().Should().Be("String");
        json.Should().ContainKey("enum");
        json["enum"]!.Should().BeOfType<JArray>().Which.Should().HaveCount(2);
        json.Should().ContainKey("extensions");
        json["extensions"]!["x-meta"]!["alpha"]!.Value<int>().Should().Be(1);
    }

    [TestMethod]
    public void CreateCanonicalJsonToken_Falls_Back_To_Schema_Canonicalization_For_ReferenceSchema()
    {
        var schema = new JsonSchema
        {
            Reference = new JsonSchema
            {
                Type = JsonObjectType.String
            }
        };

        var token = InvokeCreateCanonicalJsonToken(schema);

        token["type"]!.Value<string>().Should().Be("String");
    }

    [TestMethod]
    public void CreateCanonicalSchemaToken_For_Visited_Reference_Uses_Placeholder()
    {
        var referencedSchema = new JsonSchema
        {
            Type = JsonObjectType.Object
        };
        var schema = new JsonSchema
        {
            Reference = referencedSchema
        };

        var token = InvokeCreateCanonicalSchemaToken(schema, new HashSet<JsonSchema> { referencedSchema });

        token.Should().BeOfType<JObject>();
        ((JObject)token).Properties().Should().ContainSingle();
        token["$ref"]!.Value<string>().Should().Be("#");
    }

    [TestMethod]
    public void CreateCanonicalSchemaToken_For_Unvisited_Reference_Canonicalizes_Referenced_Schema()
    {
        var referencedSchema = new JsonSchema
        {
            Type = JsonObjectType.Object
        };
        var schema = new JsonSchema
        {
            Reference = referencedSchema
        };

        var token = InvokeCreateCanonicalSchemaToken(schema, new HashSet<JsonSchema>());

        token["type"]!.Value<string>().Should().Be("Object");
    }

    [TestMethod]
    public void CreateCanonicalSchemaToken_When_ActualSchema_Is_Already_Visited_Uses_Placeholder()
    {
        var schema = new JsonSchema
        {
            Type = JsonObjectType.Object
        };

        var token = InvokeCreateCanonicalSchemaToken(schema, new HashSet<JsonSchema> { schema });

        token["$ref"]!.Value<string>().Should().Be("#");
    }

    [TestMethod]
    public void GetDefinitionName_Decodes_Url_Encoded_Names()
    {
        var schema = new JsonSchema();
        ((NJsonSchema.References.IJsonReferenceBase)schema).ReferencePath = "#/definitions/Problem%20Details";

        InvokeGetDefinitionName(schema).Should().Be("Problem Details");
    }

    [TestMethod]
    public void GetDefinitionName_Without_Path_Separator_Returns_Null()
    {
        var schema = new JsonSchema();
        ((NJsonSchema.References.IJsonReferenceBase)schema).ReferencePath = "ProblemDetails";

        InvokeGetDefinitionName(schema).Should().BeNull();
    }

    [TestMethod]
    public async Task CreateOpenApiJson_Serializes_OpenApiDocuments_And_Pocos()
    {
        var document = await ParseJsonDocument("""
            {
              "openapi": "3.0.0",
              "info": {
                "title": "Coverage API",
                "version": "1.0"
              },
              "paths": {
                "/coverage": {
                  "get": {
                    "operationId": "GetCoverage",
                    "responses": {
                      "200": {
                        "description": "Success"
                      }
                    }
                  }
                }
              }
            }
            """);

        InvokeCreateOpenApiJson(document).Should().Contain("\"/coverage\"");
        InvokeCreateOpenApiJson(new { Name = "Lambert", Count = 2 })
            .Should()
            .Be("""{"Name":"Lambert","Count":2}""");
    }

    [TestMethod]
    public void AreEquivalent_Returns_False_When_Canonicalization_Throws()
    {
        var left = new SelfReferencingValue();
        left.Self = left;

        var right = new SelfReferencingValue();
        right.Self = right;

        InvokeAreEquivalent(left, right).Should().BeFalse();
    }

    [TestMethod]
    public void RemoveNullProperties_Removes_Only_Null_Values()
    {
        var json = new JObject
        {
            ["type"] = "object",
            ["format"] = JValue.CreateNull(),
            ["description"] = JValue.CreateNull(),
            ["properties"] = new JObject()
        };

        var normalized = InvokeRemoveNullProperties(json);

        normalized.Should().BeSameAs(json);
        normalized.Should().ContainKey("type");
        normalized.Should().ContainKey("properties");
        normalized.Should().NotContainKeys("format", "description");
    }

    [TestMethod]
    public async Task AddReferencedSchemas_Does_Not_Overwrite_Existing_Named_Schema()
    {
        var rootSchema = new JsonSchema
        {
            Type = JsonObjectType.Object
        };
        var referencedChildSchema = await JsonSchema.FromJsonAsync("""
            {
              "type": "object",
              "properties": {
                "id": {
                  "type": "string"
                }
              }
            }
            """);
        var referencedChild = new JsonSchemaProperty
        {
            Reference = referencedChildSchema
        };
        ((NJsonSchema.References.IJsonReferenceBase)referencedChild).ReferencePath = "#/definitions/NamedChild";
        rootSchema.Properties["child"] = referencedChild;

        var existingDefinition = new JsonSchema
        {
            Type = JsonObjectType.Integer
        };
        var definitions = new Dictionary<string, JsonSchema>
        {
            ["NamedChild"] = existingDefinition
        };

        InvokeAddReferencedSchemas(definitions, rootSchema);

        definitions.Should().ContainSingle().Which.Value.Should().BeSameAs(existingDefinition);
    }

    [TestMethod]
    public async Task AddReferencedSchemas_Adds_Named_Property_Schema_To_Empty_Definitions()
    {
        var rootSchema = new JsonSchema
        {
            Type = JsonObjectType.Object
        };
        var referencedChildSchema = await JsonSchema.FromJsonAsync("""
            {
              "type": "object",
              "properties": {
                "name": {
                  "type": "string"
                }
              }
            }
            """);
        var referencedChild = new JsonSchemaProperty
        {
            Reference = referencedChildSchema
        };
        ((NJsonSchema.References.IJsonReferenceBase)referencedChild).ReferencePath = "#/definitions/NamedChild";
        rootSchema.Properties["child"] = referencedChild;

        var definitions = new Dictionary<string, JsonSchema>();

        InvokeAddReferencedSchemas(definitions, rootSchema);

        definitions.Should().ContainSingle().Which.Key.Should().Be("NamedChild");
        definitions["NamedChild"].Should().BeSameAs(referencedChildSchema);
    }

    [TestMethod]
    public void CreateCanonicalSchemaToken_Preserves_Null_And_NonNull_Extension_Values()
    {
        var schema = new JsonSchema
        {
            Type = JsonObjectType.Object,
            ExtensionData = new Dictionary<string, object?>
            {
                ["x-null"] = null,
                ["x-meta"] = new Dictionary<string, object?>
                {
                    ["beta"] = 2
                }
            }
        };

        var token = InvokeCreateCanonicalSchemaToken(schema, new HashSet<JsonSchema>());

        token["extensions"]!["x-null"]!.Type.Should().Be(JTokenType.Null);
        token["extensions"]!["x-meta"]!["beta"]!.Value<int>().Should().Be(2);
    }

    [TestMethod]
    public void AddReferencedSchemas_Adds_Named_Item_Schemas_From_Items_Collection()
    {
        var rootSchema = new JsonSchema
        {
            Type = JsonObjectType.Array
        };
        var referencedItemSchema = new JsonSchema
        {
            Type = JsonObjectType.String
        };
        var namedItemSchema = new JsonSchemaProperty
        {
            Reference = referencedItemSchema
        };
        ((NJsonSchema.References.IJsonReferenceBase)namedItemSchema).ReferencePath = "#/definitions/NamedItem";
        rootSchema.Items.Add(namedItemSchema);

        var definitions = new Dictionary<string, JsonSchema>();

        InvokeAddReferencedSchemas(definitions, rootSchema);

        definitions.Should().ContainSingle().Which.Key.Should().Be("NamedItem");
        definitions["NamedItem"].Should().BeSameAs(referencedItemSchema);
    }

    [TestMethod]
    public async Task ParseJsonDocument_Normalizes_Missing_Components_Schemas_To_Empty_Collections()
    {
        var document = await ParseJsonDocument("""
            {
              "openapi": "3.0.0",
              "info": {
                "title": "Components Coverage API",
                "version": "1.0"
              },
              "paths": {
                "/orders": {
                  "get": {
                    "operationId": "ListOrders",
                    "responses": {
                      "200": {
                        "description": "Success"
                      }
                    }
                  }
                }
              }
            }
            """);

        document.Components.Should().NotBeNull();
        document.Components.Schemas.Should().NotBeNull();
        document.Components.Schemas.Should().BeEmpty();
    }

    [TestMethod]
    public async Task ParseAndCloneDocument_Normalize_Missing_Tags_To_Empty_Collections()
    {
        var parsedDocument = await ParseJsonDocument("""
            {
              "openapi": "3.0.0",
              "info": {
                "title": "Tag Coverage API",
                "version": "1.0"
              },
              "paths": {
                "/users": {
                  "get": {
                    "operationId": "ListUsers",
                    "responses": {
                      "200": {
                        "description": "Success"
                      }
                    }
                  }
                }
              }
            }
            """);
        var clonedDocument = await OpenApiDocument.FromJsonAsync(parsedDocument.ToJson());

        parsedDocument.Tags.Should().NotBeNull();
        parsedDocument.Tags.Should().BeEmpty();
        clonedDocument.Tags.Should().NotBeNull();
        clonedDocument.Tags.Should().BeEmpty();
    }

    [TestMethod]
    [DataRow(SampleOpenSpecifications.SwaggerPetstoreJsonV2)]
    [DataRow(SampleOpenSpecifications.SwaggerPetstoreJsonV3)]
    public async Task ParseAndCloneDocument_RoundTrips_SchemaType_And_Collections(SampleOpenSpecifications version)
    {
        var parsedDocument = await ParseJsonDocument(EmbeddedResources.GetSwaggerPetstore(version));
        var clonedDocument = await OpenApiDocument.FromJsonAsync(parsedDocument.ToJson());

        clonedDocument.SchemaType.Should().Be(parsedDocument.SchemaType);
        clonedDocument.Paths.Keys.Should().BeEquivalentTo(parsedDocument.Paths.Keys);
        clonedDocument.Tags.Select(tag => tag.Name).Should().BeEquivalentTo(parsedDocument.Tags.Select(tag => tag.Name));
        clonedDocument.Components.Schemas.Keys.Should().BeEquivalentTo(parsedDocument.Components.Schemas.Keys);
        clonedDocument.Definitions.Keys.Should().BeEquivalentTo(parsedDocument.Definitions.Keys);
        clonedDocument.SecurityDefinitions.Keys.Should().BeEquivalentTo(parsedDocument.SecurityDefinitions.Keys);
    }

    [TestMethod]
    public async Task Merge_Preserves_OpenApi3_Base_SchemaType_For_Cloned_Document()
    {
        var baseDocument = await ParseJsonDocument("""
            {
              "openapi": "3.0.0",
              "info": {
                "title": "OpenAPI Base",
                "version": "1.0"
              },
              "paths": {
                "/users": {
                  "get": {
                    "operationId": "ListUsers",
                    "responses": {
                      "200": {
                        "description": "Success"
                      }
                    }
                  }
                }
              }
            }
            """);
        var secondDocument = await ParseJsonDocument("""
            {
              "swagger": "2.0",
              "info": {
                "title": "Swagger Incoming",
                "version": "1.0"
              },
              "paths": {
                "/orders": {
                  "get": {
                    "operationId": "ListOrders",
                    "responses": {
                      "200": {
                        "description": "Success"
                      }
                    }
                  }
                }
              }
            }
            """);

        var merged = InvokeMerge(baseDocument, secondDocument);

        merged.SchemaType.Should().Be(SchemaType.OpenApi3);
        JObject.Parse(merged.ToJson())["openapi"]!.Value<string>().Should().Be("3.0.0");
    }

    [TestMethod]
    public async Task Merge_Preserves_Swagger2_Base_SchemaType_For_Cloned_Document()
    {
        var baseDocument = await ParseJsonDocument("""
            {
              "swagger": "2.0",
              "info": {
                "title": "Swagger Base",
                "version": "1.0"
              },
              "paths": {
                "/users": {
                  "get": {
                    "operationId": "ListUsers",
                    "responses": {
                      "200": {
                        "description": "Success"
                      }
                    }
                  }
                }
              }
            }
            """);
        var secondDocument = await ParseJsonDocument("""
            {
              "openapi": "3.0.0",
              "info": {
                "title": "OpenAPI Incoming",
                "version": "1.0"
              },
              "paths": {
                "/orders": {
                  "get": {
                    "operationId": "ListOrders",
                    "responses": {
                      "200": {
                        "description": "Success"
                      }
                    }
                  }
                }
              }
            }
            """);

        var merged = InvokeMerge(baseDocument, secondDocument);

        merged.SchemaType.Should().Be(SchemaType.Swagger2);
        JObject.Parse(merged.ToJson())["swagger"]!.Value<string>().Should().Be("2.0");
    }

    private static Task<OpenApiDocument> ParseJsonDocument(string json)
        => OpenApiDocument.FromJsonAsync(json);

    [TestMethod]
    public void Merge_Throws_On_Null_Documents()
    {
        var act = () => Merger.Merge(null!);

        act.Should().Throw<ArgumentException>();
    }

    [TestMethod]
    public void Merge_Throws_On_Empty_Documents()
    {
        var act = () => Merger.Merge([]);

        act.Should().Throw<ArgumentException>();
    }

    private static OpenApiDocument InvokeMerge(params OpenApiDocument[] documents)
        => Merger.Merge(documents);

    private static bool InvokeAreEquivalent<TValue>(TValue existingValue, TValue incomingValue)
        => Comparer.AreEquivalent(existingValue, incomingValue);

    private static JToken InvokeCreateCanonicalSchemaToken(JsonSchema schema, ISet<JsonSchema> visited)
        => Comparer.CreateCanonicalSchemaToken(schema, visited);

    private static JToken InvokeCreateCanonicalJsonToken(object value)
        => Comparer.CreateCanonicalJsonToken(value);

    private static void InvokeAddReferencedSchemas(IDictionary<string, JsonSchema> definitions, JsonSchema schema)
        => DocumentEquivalenceComparer.AddReferencedSchemas(definitions, schema);

    private static string? InvokeGetDefinitionName(JsonSchema schema)
        => DocumentEquivalenceComparer.GetDefinitionName(schema);

    private static string InvokeCreateOpenApiJson(object value)
        => DocumentEquivalenceComparer.CreateOpenApiJson(value);

    private static JObject InvokeRemoveNullProperties(JObject json)
        => DocumentEquivalenceComparer.RemoveNullProperties(json);

    private sealed class SelfReferencingValue
    {
        public SelfReferencingValue? Self { get; set; }
    }
}
