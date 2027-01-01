using AwesomeAssertions;
using Refitter.Core;
using Refitter.Tests.Build;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests.Scenarios;

/// <summary>
/// GHSA-5gj9-m4xc-cv9f: the generated polymorphic converter must not resolve an unrecognized
/// discriminator to an arbitrary type in the model assembly.
/// </summary>
[TestClass]
public class PolymorphicConverterHardeningTests
{
    private const string PolymorphicSpec = """
        openapi: 3.0.3
        info: { title: Discriminator runtime probe, version: 1.0.0 }
        paths:
          /animal:
            get:
              operationId: getAnimal
              responses:
                '200':
                  description: An animal response
                  content:
                    application/json:
                      schema: { $ref: '#/components/schemas/Animal' }
        components:
          schemas:
            Animal:
              type: object
              required: [kind]
              discriminator:
                propertyName: kind
                mapping:
                  cat: '#/components/schemas/Cat'
              properties:
                kind: { type: string }
            Cat:
              allOf:
                - $ref: '#/components/schemas/Animal'
                - type: object
                  properties:
                    name: { type: string }
        """;

    [TestMethod]
    public async Task Generated_Converter_Does_Not_Resolve_Arbitrary_Assembly_Types()
    {
        string generatedCode = await GenerateCode();

        generatedCode.Should().NotContain(".Assembly.GetType(typeName)");
        generatedCode.Should().NotContain("objectType.Namespace + \".\" + discriminatorValue");
        generatedCode.Should().Contain("baseType.IsAssignableFrom(attribute.Type)");
        generatedCode.Should().Contain("[JsonInheritanceAttribute(\"cat\", typeof(Cat))]");
    }

    [TestMethod]
    public async Task Generated_Converter_Rejects_Unmapped_Runtime_Subtypes()
    {
        string generatedCode = await GenerateCode();

        generatedCode.Should().Contain("var valueType = value.GetType();");
        generatedCode.Should().Contain("valueType != typeof(TBase) && GetSubtypeDiscriminator(valueType) == null");
        generatedCode.Should().Contain("throw new System.Text.Json.JsonException(");
    }

    [TestCategory("Integration")]
    [TestMethod]
    public async Task Generated_Polymorphic_Converter_Compiles()
    {
        string generatedCode = await GenerateCode();

        BuildHelper.BuildCSharp(generatedCode).Should().BeTrue();
    }

    [TestMethod]
    public async Task Polymorphic_SystemTextJson_Attributes_Remain_Unchanged()
    {
        string generatedCode = await GenerateCode(settings => settings.UsePolymorphicSerialization = true);

        generatedCode.Should().Contain("[JsonPolymorphic(TypeDiscriminatorPropertyName = \"kind\", UnknownDerivedTypeHandling = JsonUnknownDerivedTypeHandling.FallBackToBaseType, IgnoreUnrecognizedTypeDiscriminators = true)]");
        generatedCode.Should().Contain("[JsonDerivedType(typeof(Cat), typeDiscriminator: \"cat\")]");
        generatedCode.Should().NotContain("JsonInheritanceConverter");
    }

    private static async Task<string> GenerateCode(Action<RefitGeneratorSettings>? configure = null)
    {
        string swaggerFile = await SwaggerFileHelper.CreateSwaggerFile(PolymorphicSpec);
        var settings = new RefitGeneratorSettings { OpenApiPath = swaggerFile };
        configure?.Invoke(settings);

        var generator = await RefitGenerator.CreateAsync(settings);
        return generator.Generate();
    }
}
