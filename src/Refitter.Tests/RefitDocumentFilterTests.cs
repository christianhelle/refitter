using AwesomeAssertions;
using NSwag;
using Refitter.Core;

namespace Refitter.Tests;


[TestClass]
public class RefitDocumentFilterTests
{
    private const string OpenApiSpec = @"
openapi: '3.0.0'
info:
  title: Test API
  version: '1.0'
paths:
  /foo/{id}:
    get:
      tags: ['Foo']
      operationId: 'GetFooById'
      responses:
        '200':
          description: success
  /foo:
    get:
      tags: ['Foo']
      operationId: 'GetAllFoos'
      responses:
        '200':
          description: success
  /bar:
    get:
      tags: ['Bar']
      operationId: 'GetAllBars'
      responses:
        '200':
          description: success
  /bar/{id}:
    get:
      tags: ['Bar']
      operationId: 'GetBarById'
      responses:
        '200':
          description: success
  /baz:
    get:
      tags: ['Baz']
      operationId: 'GetAllBazs'
      responses:
        '200':
          description: success
";

    private const string SwaggerSpec = @"
swagger: '2.0'
info:
  title: Test API
  version: '1.0'
host: api.example.com
basePath: /v1
paths:
  /foo/{id}:
    get:
      tags: ['Foo']
      operationId: 'GetFooById'
      responses:
        '200':
          description: success
  /foo:
    get:
      tags: ['Foo']
      operationId: 'GetAllFoos'
      responses:
        '200':
          description: success
  /bar:
    get:
      tags: ['Bar']
      operationId: 'GetAllBars'
      responses:
        '200':
          description: success
  /bar/{id}:
    get:
      tags: ['Bar']
      operationId: 'GetBarById'
      responses:
        '200':
          description: success
  /baz:
    get:
      tags: ['Baz']
      operationId: 'GetAllBazs'
      responses:
        '200':
          description: success
";

    private static async Task<OpenApiDocument> LoadDocument()
    {
        var json = OpenApiYamlDocument.FromYamlAsync(OpenApiSpec)
            .ContinueWith(t => t.Result.ToJson());
        return await OpenApiDocument.FromJsonAsync(await json);
    }

    private static async Task<OpenApiDocument> LoadSwaggerDocument()
    {
        var json = OpenApiYamlDocument.FromYamlAsync(SwaggerSpec)
            .ContinueWith(t => t.Result.ToJson());
        return await OpenApiDocument.FromJsonAsync(await json);
    }

    [TestMethod]
    public async Task FilterByTags_WithEmptyTags_ReturnsSameDocument()
    {
        var document = await LoadDocument();
        var result = RefitDocumentFilter.FilterByTags(document, []);

        result.Paths.Count.Should().Be(document.Paths.Count);
    }

    [TestMethod]
    public void FilterByTags_Throws_On_Null_Document()
    {
        var act = () => RefitDocumentFilter.FilterByTags(null!, ["Foo"]);

        act.Should().Throw<ArgumentNullException>();
    }

    [TestMethod]
    public async Task FilterByTags_Throws_On_Null_Tags()
    {
        var document = await LoadDocument();

        var act = () => RefitDocumentFilter.FilterByTags(document, null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [TestMethod]
    public async Task FilterByTags_Preserves_An_Explicit_Empty_Operation_Security()
    {
        var document = await OpenApiDocument.FromJsonAsync("""
            {
              "openapi": "3.0.3",
              "info": { "title": "Security", "version": "1.0.0" },
              "security": [ { "bearer": [] } ],
              "components": {
                "securitySchemes": {
                  "bearer": { "type": "http", "scheme": "bearer" }
                }
              },
              "paths": {
                "/probe": {
                  "get": {
                    "tags": [ "Probe" ],
                    "operationId": "Probe",
                    "security": [],
                    "responses": { "200": { "description": "ok" } }
                  }
                }
              }
            }
            """);
        document.Paths["/probe"].Values.Single().Security.Should().NotBeNull().And.BeEmpty();

        var result = RefitDocumentFilter.FilterByTags(document, ["Probe"]);

        var operation = result.Paths["/probe"].Values.Single();
        operation.Security.Should().NotBeNull("an explicit empty security override removes the root requirement");
        operation.Security.Should().BeEmpty();
    }

    [TestMethod]
    public void FilterByPath_Throws_On_Null_Document()
    {
        var act = () => RefitDocumentFilter.FilterByPath(null!, ["^/foo"]);

        act.Should().Throw<ArgumentNullException>();
    }

    [TestMethod]
    public async Task FilterByPath_Throws_On_Null_Patterns()
    {
        var document = await LoadDocument();

        var act = () => RefitDocumentFilter.FilterByPath(document, null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [TestMethod]
    public async Task FilterByTags_RemovesNonMatchingOperations()
    {
        var document = await LoadDocument();
        var result = RefitDocumentFilter.FilterByTags(document, ["Bar"]);

        result.Paths.Should().ContainKey("/bar");
        result.Paths.Should().ContainKey("/bar/{id}");
        result.Paths.Should().NotContainKey("/foo");
        result.Paths.Should().NotContainKey("/baz");
    }

    [TestMethod]
    public async Task FilterByTags_MultipleTags_KeepsAllMatching()
    {
        var document = await LoadDocument();
        var result = RefitDocumentFilter.FilterByTags(document, ["Foo", "Baz"]);

        result.Paths.Should().ContainKey("/foo");
        result.Paths.Should().ContainKey("/foo/{id}");
        result.Paths.Should().ContainKey("/baz");
        result.Paths.Should().NotContainKey("/bar");
        result.Paths.Should().NotContainKey("/bar/{id}");
    }

    [TestMethod]
    public async Task FilterByTags_DoesNotMutateOriginalDocument()
    {
        var document = await LoadDocument();
        var originalCount = document.Paths.Count;

        RefitDocumentFilter.FilterByTags(document, ["Bar"]);

        document.Paths.Count.Should().Be(originalCount);
    }

    [TestMethod]
    public async Task FilterByPath_WithEmptyPatterns_ReturnsSameDocument()
    {
        var document = await LoadDocument();
        var result = RefitDocumentFilter.FilterByPath(document, []);

        result.Paths.Count.Should().Be(document.Paths.Count);
    }

    [TestMethod]
    public async Task FilterByPath_KeepsMatchingPaths()
    {
        var document = await LoadDocument();
        var result = RefitDocumentFilter.FilterByPath(document, ["^/foo"]);

        result.Paths.Should().ContainKey("/foo");
        result.Paths.Should().ContainKey("/foo/{id}");
        result.Paths.Should().NotContainKey("/bar");
        result.Paths.Should().NotContainKey("/baz");
    }

    [TestMethod]
    public async Task FilterByPath_MultiplePatterns_KeepsAllMatching()
    {
        var document = await LoadDocument();
        var result = RefitDocumentFilter.FilterByPath(document, ["^/bar$", "^/baz"]);

        result.Paths.Should().ContainKey("/bar");
        result.Paths.Should().ContainKey("/baz");
        result.Paths.Should().NotContainKey("/foo");
        result.Paths.Should().NotContainKey("/foo/{id}");
        result.Paths.Should().NotContainKey("/bar/{id}");
    }

    [TestMethod]
    public async Task FilterByPath_DoesNotMutateOriginalDocument()
    {
        var document = await LoadDocument();
        var originalCount = document.Paths.Count;

        RefitDocumentFilter.FilterByPath(document, ["^/bar$"]);

        document.Paths.Count.Should().Be(originalCount);
    }

    [TestMethod]
    public async Task FilterByTags_WithSwagger20_RemovesNonMatchingOperations()
    {
        var document = await LoadSwaggerDocument();
        var result = RefitDocumentFilter.FilterByTags(document, ["Bar"]);

        result.Paths.Should().ContainKey("/bar");
        result.Paths.Should().ContainKey("/bar/{id}");
        result.Paths.Should().NotContainKey("/foo");
        result.Paths.Should().NotContainKey("/baz");
    }

    [TestMethod]
    public async Task FilterByTags_WithSwagger20_MultipleTags_KeepsAllMatching()
    {
        var document = await LoadSwaggerDocument();
        var result = RefitDocumentFilter.FilterByTags(document, ["Foo", "Baz"]);

        result.Paths.Should().ContainKey("/foo");
        result.Paths.Should().ContainKey("/foo/{id}");
        result.Paths.Should().ContainKey("/baz");
        result.Paths.Should().NotContainKey("/bar");
        result.Paths.Should().NotContainKey("/bar/{id}");
    }

    [TestMethod]
    public async Task FilterByPath_WithSwagger20_KeepsMatchingPaths()
    {
        var document = await LoadSwaggerDocument();
        var result = RefitDocumentFilter.FilterByPath(document, ["^/foo"]);

        result.Paths.Should().ContainKey("/foo");
        result.Paths.Should().ContainKey("/foo/{id}");
        result.Paths.Should().NotContainKey("/bar");
        result.Paths.Should().NotContainKey("/baz");
    }

    [TestMethod]
    public async Task FilterByTags_RemovesOperationsWithoutTags()
    {
        var document = await OpenApiDocument.FromJsonAsync("""
            {
              "openapi": "3.0.1",
              "info": { "title": "Test", "version": "1.0" },
              "paths": {
                "/tagged": {
                  "get": {
                    "operationId": "getTagged",
                    "tags": [ "Foo" ],
                    "responses": { "200": { "description": "ok" } }
                  }
                },
                "/untagged": {
                  "get": {
                    "operationId": "getUntagged",
                    "responses": { "200": { "description": "ok" } }
                  }
                }
              }
            }
            """);

        var result = RefitDocumentFilter.FilterByTags(document, ["Foo"]);

        result.Paths.Should().ContainKey("/tagged");
        result.Paths.Should().NotContainKey("/untagged");
    }

    [TestMethod]
    public void FilterByOperationIds_Throws_On_Null_Document()
    {
        var act = () => RefitDocumentFilter.FilterByOperationIds(null!, ["GetFooById"]);

        act.Should().Throw<ArgumentNullException>();
    }

    [TestMethod]
    public async Task FilterByOperationIds_Throws_On_Null_OperationIds()
    {
        var document = await LoadDocument();

        var act = () => RefitDocumentFilter.FilterByOperationIds(document, null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [TestMethod]
    public async Task FilterByOperationIds_WithEmptyOperationIds_ReturnsSameDocument()
    {
        var document = await LoadDocument();
        var result = RefitDocumentFilter.FilterByOperationIds(document, []);

        result.Should().BeSameAs(document);
    }

    [TestMethod]
    public async Task FilterByOperationIds_MultipleOperationIds_KeepsAllMatching()
    {
        var document = await LoadDocument();
        var result = RefitDocumentFilter.FilterByOperationIds(document, ["GetAllFoos", "GetAllBazs"]);

        result.Paths.Should().ContainKey("/foo");
        result.Paths.Should().ContainKey("/baz");
        result.Paths.Should().NotContainKey("/foo/{id}");
        result.Paths.Should().NotContainKey("/bar");
        result.Paths.Should().NotContainKey("/bar/{id}");
    }

    [TestMethod]
    public async Task FilterByOperationIds_IsCaseSensitive()
    {
        var document = await LoadDocument();
        var result = RefitDocumentFilter.FilterByOperationIds(document, ["getallfoos"]);

        result.Paths.Should().BeEmpty();
    }

    [TestMethod]
    public async Task FilterByOperationIds_KeepsOnlyMatchingMethodOnSharedPath_And_RemovesEmptyPaths()
    {
        var document = await OpenApiDocument.FromJsonAsync("""
            {
              "openapi": "3.0.1",
              "info": { "title": "Test", "version": "1.0" },
              "paths": {
                "/items": {
                  "get": {
                    "operationId": "GetItems",
                    "responses": { "200": { "description": "ok" } }
                  },
                  "post": {
                    "operationId": "CreateItem",
                    "responses": { "201": { "description": "created" } }
                  },
                  "put": {
                    "operationId": "UpdateItem",
                    "responses": { "200": { "description": "updated" } }
                  }
                },
                "/other": {
                  "get": {
                    "operationId": "GetOther",
                    "responses": { "200": { "description": "ok" } }
                  },
                  "post": {
                    "operationId": "CreateOther",
                    "responses": { "201": { "description": "created" } }
                  }
                }
              }
            }
            """);

        var result = RefitDocumentFilter.FilterByOperationIds(document, ["GetItems"]);

        result.Paths.Should().ContainKey("/items");
        result.Paths["/items"].Keys.Should().ContainSingle().Which.Should().Be(OpenApiOperationMethod.Get);
        result.Paths.Should().NotContainKey("/other");
    }

    [TestMethod]
    public async Task FilterByOperationIds_RemovesInitiallyEmptyPathItem()
    {
        var document = await OpenApiDocument.FromJsonAsync("""
            {
              "openapi": "3.0.1",
              "info": { "title": "Test", "version": "1.0" },
              "paths": {
                "/empty": {},
                "/valid": {
                  "get": {
                    "operationId": "GetValid",
                    "responses": { "200": { "description": "ok" } }
                  }
                }
              }
            }
            """);

        var result = RefitDocumentFilter.FilterByOperationIds(document, ["GetValid"]);

        result.Paths.Should().NotContainKey("/empty");
        result.Paths.Should().ContainKey("/valid");
    }

    [TestMethod]
    public async Task FilterByOperationIds_Excludes_Missing_Empty_And_Whitespace_OperationIds()
    {
        var document = await OpenApiDocument.FromJsonAsync("""
            {
              "openapi": "3.0.1",
              "info": { "title": "Test", "version": "1.0" },
              "paths": {
                "/valid": {
                  "get": {
                    "operationId": "GetValid",
                    "responses": { "200": { "description": "ok" } }
                  }
                },
                "/missing": {
                  "get": {
                    "responses": { "200": { "description": "ok" } }
                  }
                },
                "/empty": {
                  "get": {
                    "operationId": "",
                    "responses": { "200": { "description": "ok" } }
                  }
                },
                "/whitespace": {
                  "get": {
                    "operationId": "   ",
                    "responses": { "200": { "description": "ok" } }
                  }
                }
              }
            }
            """);

        var result = RefitDocumentFilter.FilterByOperationIds(document, ["GetValid", "", "   "]);

        result.Paths.Keys.Should().ContainSingle().Which.Should().Be("/valid");
    }

    [TestMethod]
    public async Task FilterByOperationIds_DoesNotFallbackToGeneratedOperationName()
    {
        var document = await OpenApiDocument.FromJsonAsync("""
            {
              "openapi": "3.0.1",
              "info": { "title": "Test", "version": "1.0" },
              "paths": {
                "/pets": {
                  "get": {
                    "responses": { "200": { "description": "ok" } }
                  }
                }
              }
            }
            """);

        var result = RefitDocumentFilter.FilterByOperationIds(document, ["pets", "Pets", "GetPets"]);

        result.Paths.Should().BeEmpty();
        document.Paths["/pets"][OpenApiOperationMethod.Get].OperationId.Should().BeNull();
    }

    [TestMethod]
    public async Task FilterByTags_ThenFilterByOperationIds_ExcludesOperationWithoutId()
    {
        var document = await OpenApiDocument.FromJsonAsync("""
            {
              "openapi": "3.0.1",
              "info": { "title": "Test", "version": "1.0" },
              "paths": {
                "/pets": {
                  "get": {
                    "tags": ["pets"],
                    "responses": { "200": { "description": "ok" } }
                  }
                }
              }
            }
            """);

        var byTag = RefitDocumentFilter.FilterByTags(document, ["pets"]);
        var result = RefitDocumentFilter.FilterByOperationIds(byTag, ["pets"]);

        result.Paths.Should().BeEmpty();
        document.Paths["/pets"][OpenApiOperationMethod.Get].OperationId.Should().BeNull();
    }

    [TestMethod]
    public async Task Filters_DoNotMutateOriginalOperationIdsOrRenameCollidingIds()
    {
        var document = await OpenApiDocument.FromJsonAsync("""
            {
              "openapi": "3.0.1",
              "info": { "title": "Test", "version": "1.0" },
              "paths": {
                "/pets": {
                  "get": {
                    "tags": ["pets"],
                    "operationId": "pets",
                    "responses": { "200": { "description": "ok" } }
                  },
                  "post": {
                    "tags": ["pets"],
                    "responses": { "201": { "description": "created" } }
                  }
                }
              }
            }
            """);

        var byTag = RefitDocumentFilter.FilterByTags(document, ["pets"]);
        var byPath = RefitDocumentFilter.FilterByPath(byTag, ["^/pets$"]);
        var result = RefitDocumentFilter.FilterByOperationIds(byPath, ["pets"]);

        document.Paths["/pets"][OpenApiOperationMethod.Get].OperationId.Should().Be("pets");
        document.Paths["/pets"][OpenApiOperationMethod.Post].OperationId.Should().BeNull();
        result.Paths.Should().ContainKey("/pets");
        result.Paths["/pets"].Keys.Should().ContainSingle().Which.Should().Be(OpenApiOperationMethod.Get);
        result.Paths["/pets"][OpenApiOperationMethod.Get].OperationId.Should().Be("pets");
    }

    [TestMethod]
    public async Task FilterByOperationIds_DoesNotMutateOriginalDocument()
    {
        var document = await LoadDocument();
        var originalCount = document.Paths.Count;

        var result = RefitDocumentFilter.FilterByOperationIds(document, ["GetAllBars"]);

        result.Should().NotBeSameAs(document);
        document.Paths.Count.Should().Be(originalCount);
    }

    [TestMethod]
    public async Task FilterByOperationIds_Preserves_An_Explicit_Empty_Operation_Security()
    {
        var document = await OpenApiDocument.FromJsonAsync("""
            {
              "openapi": "3.0.3",
              "info": { "title": "Security", "version": "1.0.0" },
              "security": [ { "bearer": [] } ],
              "components": {
                "securitySchemes": {
                  "bearer": { "type": "http", "scheme": "bearer" }
                }
              },
              "paths": {
                "/probe": {
                  "get": {
                    "operationId": "Probe",
                    "security": [],
                    "responses": { "200": { "description": "ok" } }
                  }
                }
              }
            }
            """);
        document.Paths["/probe"].Values.Single().Security.Should().NotBeNull().And.BeEmpty();

        var result = RefitDocumentFilter.FilterByOperationIds(document, ["Probe"]);

        var operation = result.Paths["/probe"].Values.Single();
        operation.Security.Should().NotBeNull("an explicit empty security override removes the root requirement");
        operation.Security.Should().BeEmpty();
    }

    [TestMethod]
    public async Task FilterByOperationIds_WithSwagger20_RemovesNonMatchingOperations()
    {
        var document = await LoadSwaggerDocument();
        var result = RefitDocumentFilter.FilterByOperationIds(document, ["GetAllBars"]);

        result.Paths.Should().ContainKey("/bar");
        result.Paths.Should().NotContainKey("/bar/{id}");
        result.Paths.Should().NotContainKey("/foo");
        result.Paths.Should().NotContainKey("/foo/{id}");
        result.Paths.Should().NotContainKey("/baz");
    }
}
