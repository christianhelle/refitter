using AwesomeAssertions;
using NSwag;
using Refitter.Core;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests;


[TestClass]
public class RefitGeneratorTests
{
    private const string OpenApiSpec = @"
openapi: '3.0.0'
info:
  title: Test API
  version: '1.0'
paths:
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
  /baz:
    get:
      tags: ['Baz']
      operationId: 'GetAllBazs'
      responses:
        '200':
          description: success
";

    [TestMethod]
    public async Task CreateAsync_LoadsAndProcessesDocument()
    {
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerFile(OpenApiSpec);
        var settings = new RefitGeneratorSettings
        {
            OpenApiPath = swaggerFile,
            Namespace = "PipelineTest",
            IncludeTags = ["Foo", "Bar"]
        };

        var sut = await RefitGenerator.CreateAsync(settings);

        sut.Should().NotBeNull();
        sut.OpenApiDocument.Paths.Should().ContainKey("/foo");
        sut.OpenApiDocument.Paths.Should().ContainKey("/bar");
        sut.OpenApiDocument.Paths.Should().NotContainKey("/baz");
        var generatedCode = sut.Generate();
        generatedCode.Should().NotBeNullOrWhiteSpace();
        generatedCode.Should().Contain("PipelineTest");
    }

    [TestMethod]
    public async Task CreateAsync_WithFilteredDocument_ReturnsGeneratorWithFilteredDocument()
    {
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerFile(OpenApiSpec);
        var settings = new RefitGeneratorSettings
        {
            OpenApiPath = swaggerFile,
            Namespace = "PipelineTest",
            IncludePathMatches = ["^/foo"]
        };

        var generator = await RefitGenerator.CreateAsync(settings);
        generator.OpenApiDocument.Paths.Should().ContainKey("/foo");
        generator.OpenApiDocument.Paths.Should().NotContainKey("/bar");
        generator.OpenApiDocument.Paths.Should().NotContainKey("/baz");
        var generatedCode = generator.Generate();

        generatedCode.Should().NotBeNullOrWhiteSpace();
        generatedCode.Should().Contain("PipelineTest");
    }

    [TestMethod]
    public async Task CreateAsync_FilterByTagsAndOperationIds_CombinesFilters()
    {
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerFile(OpenApiSpec);
        var settings = new RefitGeneratorSettings
        {
            OpenApiPath = swaggerFile,
            Namespace = "PipelineTest",
            IncludeTags = ["Foo", "Bar"],
            IncludeOperationIds = ["GetAllBars", "GetAllBazs"]
        };

        var generator = await RefitGenerator.CreateAsync(settings);
        generator.OpenApiDocument.Paths.Should().ContainKey("/bar");
        generator.OpenApiDocument.Paths.Should().NotContainKey("/foo");
        generator.OpenApiDocument.Paths.Should().NotContainKey("/baz");
    }

    [TestMethod]
    public async Task CreateAsync_WithNullIncludeOperationIds_TreatsFilterAsEmpty()
    {
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerFile(OpenApiSpec);
        var settings = new RefitGeneratorSettings
        {
            OpenApiPath = swaggerFile,
            Namespace = "PipelineTest",
            IncludeOperationIds = null!
        };

        var generator = await RefitGenerator.CreateAsync(settings);
        generator.OpenApiDocument.Paths.Should().ContainKey("/foo");
        generator.OpenApiDocument.Paths.Should().ContainKey("/bar");
        generator.OpenApiDocument.Paths.Should().ContainKey("/baz");
    }

    [TestMethod]
    public async Task CreateAsync_WithMergedSpecsAndDuplicatePathWithoutOperationId_ExcludesSyntheticOperationId()
    {
        const string firstSpec = """
            openapi: '3.0.1'
            info:
              title: 'First API'
              version: '1.0'
            paths:
              /pets:
                get:
                  responses:
                    '200':
                      description: 'ok'
            """;
        const string secondSpec = """
            openapi: '3.0.1'
            info:
              title: 'Second API'
              version: '1.0'
            paths:
              /pets:
                get:
                  responses:
                    '200':
                      description: 'ok'
              /items:
                get:
                  operationId: 'GetItems'
                  responses:
                    '200':
                      description: 'ok'
            """;

        string firstFile = await SwaggerFileHelper.CreateSwaggerFile(firstSpec);
        string secondFile = await SwaggerFileHelper.CreateSwaggerFile(secondSpec);
        try
        {
            RefitGeneratorSettings settings = new RefitGeneratorSettings
            {
                OpenApiPaths = [firstFile, secondFile],
                Namespace = "PipelineTest",
                IncludeOperationIds = ["pets"]
            };

            RefitGenerator generator = await RefitGenerator.CreateAsync(settings);

            generator.OpenApiDocument.Paths.Should().BeEmpty();
            generator.DocumentOperationIds.Should().NotContain("pets");
            generator.AvailableOperationIds.Should().NotContain("pets");
        }
        finally
        {
            foreach (string file in new[] { firstFile, secondFile })
            {
                if (File.Exists(file))
                    File.Delete(file);

                string? directory = Path.GetDirectoryName(file);
                if (directory != null && Directory.Exists(directory))
                    Directory.Delete(directory, true);
            }
        }
    }

    [TestMethod]
    public async Task CreateAsync_FilterByTags_PreservesOnlyMatchingPaths()
    {
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerFile(OpenApiSpec);
        var settings = new RefitGeneratorSettings
        {
            OpenApiPath = swaggerFile,
            Namespace = "PipelineTest",
            IncludeTags = ["Foo"]
        };

        var generator = await RefitGenerator.CreateAsync(settings);
        generator.OpenApiDocument.Paths.Should().ContainKey("/foo");
        generator.OpenApiDocument.Paths.Should().NotContainKey("/bar");
        generator.OpenApiDocument.Paths.Should().NotContainKey("/baz");
        var generatedCode = generator.Generate();

        generatedCode.Should().NotBeNullOrWhiteSpace();
        generatedCode.Should().Contain("PipelineTest");
    }

    [TestMethod]
    public async Task Generate_ProducesValidCode()
    {
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerFile(OpenApiSpec);
        var settings = new RefitGeneratorSettings
        {
            OpenApiPath = swaggerFile,
            Namespace = "PipelineTest"
        };

        var sut = await RefitGenerator.CreateAsync(settings);
        var generatedCode = sut.Generate();

        generatedCode.Should().NotBeNullOrWhiteSpace();
        generatedCode.Should().Contain("PipelineTest");
    }

    [TestMethod]
    public async Task GenerateMultipleFiles_ProducesOutput()
    {
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerFile(OpenApiSpec);
        var settings = new RefitGeneratorSettings
        {
            OpenApiPath = swaggerFile,
            Namespace = "PipelineTest",
            GenerateMultipleFiles = true,
            GenerateContracts = true,
            GenerateClients = true
        };

        var sut = await RefitGenerator.CreateAsync(settings);
        var result = sut.GenerateMultipleFiles();

        result.Files.Should().NotBeEmpty();
    }

    [TestMethod]
    public async Task CreateAsync_WithSwagger20_LoadsAndProcessesDocument()
    {
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerFile(SwaggerSpec);
        var settings = new RefitGeneratorSettings
        {
            OpenApiPath = swaggerFile,
            Namespace = "PipelineTest",
            IncludeTags = ["Foo", "Bar"]
        };

        var sut = await RefitGenerator.CreateAsync(settings);

        sut.Should().NotBeNull();
        sut.OpenApiDocument.Paths.Should().ContainKey("/foo");
        sut.OpenApiDocument.Paths.Should().ContainKey("/bar");
        sut.OpenApiDocument.Paths.Should().NotContainKey("/baz");
        var generatedCode = sut.Generate();
        generatedCode.Should().NotBeNullOrWhiteSpace();
        generatedCode.Should().Contain("PipelineTest");
    }

    [TestMethod]
    public async Task Generate_WithSwagger20_ProducesValidCode()
    {
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerFile(SwaggerSpec);
        var settings = new RefitGeneratorSettings
        {
            OpenApiPath = swaggerFile,
            Namespace = "PipelineTest"
        };

        var sut = await RefitGenerator.CreateAsync(settings);
        var generatedCode = sut.Generate();

        generatedCode.Should().NotBeNullOrWhiteSpace();
        generatedCode.Should().Contain("PipelineTest");
    }
}
