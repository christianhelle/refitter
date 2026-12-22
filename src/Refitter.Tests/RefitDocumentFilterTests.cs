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
}
