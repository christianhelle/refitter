using AwesomeAssertions;
using NSwag;
using Refitter.Core;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests.Scenarios;

/// <summary>
/// GHSA-8v7v-fpgr-wqwj: disabling default additional properties must also apply to inline schemas
/// composed into a named component, not only the component schema itself.
/// </summary>
[TestClass]
public class ComposedAdditionalPropertiesTests
{
    private const string OpenApiSpec = """
        openapi: 3.0.3
        info: { title: Composed, version: 1.0.0 }
        paths:
          /payload:
            get:
              operationId: GetPayload
              responses:
                '200':
                  description: ok
                  content:
                    application/json:
                      schema: { $ref: '#/components/schemas/Payload' }
        components:
          schemas:
            Payload:
              allOf:
                - type: object
                  properties:
                    declared: { type: string }
        """;

    [TestMethod]
    public async Task Does_Not_Generate_Extension_Data_For_Inline_Composed_Branches()
    {
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerFile(OpenApiSpec);
        var settings = new RefitGeneratorSettings
        {
            OpenApiPath = swaggerFile,
            GenerateDefaultAdditionalProperties = false
        };
        var generator = await RefitGenerator.CreateAsync(settings);

        var generatedCode = generator.Generate();

        generatedCode.Should().Contain("public string Declared");
        generatedCode.Should().NotContain("JsonExtensionData");
    }

    [TestMethod]
    public async Task Mutator_Disables_Additional_Properties_On_Inline_AllOf_Branches()
    {
        var document = await OpenApiDocument.FromJsonAsync("""
            {
              "openapi": "3.0.1",
              "info": { "title": "Test", "version": "1.0" },
              "paths": {},
              "components": {
                "schemas": {
                  "Payload": {
                    "allOf": [
                      { "type": "object", "properties": { "declared": { "type": "string" } } }
                    ]
                  }
                }
              }
            }
            """);

        new DisableAdditionalPropertiesMutator(generateDefaultAdditionalProperties: false).Mutate(document);

        document.Components.Schemas["Payload"].ActualSchema.AllOf.First()
            .ActualSchema.AllowAdditionalProperties.Should().BeFalse();
    }
}
