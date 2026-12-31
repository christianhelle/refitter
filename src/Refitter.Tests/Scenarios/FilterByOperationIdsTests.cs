using AwesomeAssertions;
using Refitter.Core;
using Refitter.Tests.Build;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests.Scenarios;

[TestClass]
public class FilterByOperationIdsTests
{
    private const string OpenApiSpec = @"
openapi: '3.0.0'
info:
  title: 'Items API'
  version: '1.0'
paths:
  /items:
    get:
      operationId: 'GetItems'
      responses:
        '200':
          description: 'successful operation'
          content:
            application/json:
              schema:
                type: array
                items:
                  $ref: '#/components/schemas/ItemDto'
    post:
      operationId: 'CreateItem'
      requestBody:
        required: true
        content:
          application/json:
            schema:
              $ref: '#/components/schemas/CreateItemRequest'
      responses:
        '201':
          description: 'created'
    put:
      operationId: 'UpdateItem'
      requestBody:
        required: true
        content:
          application/json:
            schema:
              $ref: '#/components/schemas/UpdateItemRequest'
      responses:
        '200':
          description: 'updated'
  /other:
    get:
      operationId: 'GetOther'
      responses:
        '200':
          description: 'successful operation'
components:
  schemas:
    ItemDto:
      type: object
      properties:
        id:
          type: string
        name:
          type: string
    CreateItemRequest:
      type: object
      properties:
        name:
          type: string
    UpdateItemRequest:
      type: object
      properties:
        id:
          type: string
        name:
          type: string
    UnusedSchema:
      type: object
      properties:
        id:
          type: string
";

    [TestMethod]
    public async Task Generates_Only_Included_Operation_Method()
    {
        string generatedCode = await GenerateCode(trimUnusedSchema: false);

        generatedCode.Should().Contain("[Get(\"/items\")]");
        generatedCode.Should().Contain("GetItems");
        generatedCode.Should().NotContain("[Post(\"/items\")]");
        generatedCode.Should().NotContain("[Put(\"/items\")]");
        generatedCode.Should().NotContain("CreateItem(");
        generatedCode.Should().NotContain("UpdateItem(");
        generatedCode.Should().NotContain("/other");
    }

    [TestMethod]
    public async Task Trims_Unused_Schemas_For_Excluded_Operations()
    {
        string generatedCode = await GenerateCode(trimUnusedSchema: true);

        generatedCode.Should().Contain("class ItemDto");
        generatedCode.Should().NotContain("class CreateItemRequest");
        generatedCode.Should().NotContain("class UpdateItemRequest");
        generatedCode.Should().NotContain("class UnusedSchema");
    }

    [TestCategory("Integration")]
    [TestMethod]
    public async Task Can_Build_Generated_Code()
    {
        string generatedCode = await GenerateCode(trimUnusedSchema: true);

        BuildHelper
            .BuildCSharp(generatedCode)
            .Should()
            .BeTrue();
    }

    private static async Task<string> GenerateCode(bool trimUnusedSchema)
    {
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerFile(OpenApiSpec);
        try
        {
            var settings = new RefitGeneratorSettings
            {
                OpenApiPath = swaggerFile,
                TrimUnusedSchema = trimUnusedSchema,
                IncludeOperationIds = ["GetItems"]
            };

            var sut = await RefitGenerator.CreateAsync(settings);
            return sut.Generate();
        }
        finally
        {
            if (File.Exists(swaggerFile)) File.Delete(swaggerFile);
            var directory = Path.GetDirectoryName(swaggerFile);
            if (directory != null && Directory.Exists(directory))
                Directory.Delete(directory, true);
        }
    }
}
