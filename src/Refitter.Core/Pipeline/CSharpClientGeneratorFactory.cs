using NJsonSchema;
using NJsonSchema.CodeGeneration;
using NJsonSchema.CodeGeneration.CSharp;
using NSwag;
using NSwag.CodeGeneration.CSharp;

namespace Refitter.Core;

internal class CSharpClientGeneratorFactory
{
    private readonly ICodeGenerationConfiguration codeGeneration;
    private readonly INamingConfiguration naming;
    private readonly OpenApiDocument document;
    private readonly IReadOnlyList<IOpenApiDocumentMutator> mutators;

    public CSharpClientGeneratorFactory(
        ICodeGenerationConfiguration codeGeneration,
        INamingConfiguration naming,
        ISchemaConfiguration schema,
        OpenApiDocument document,
        IReadOnlyList<IOpenApiDocumentMutator>? mutators = null)
    {
        this.codeGeneration = codeGeneration;
        this.naming = naming;
        this.document = document;
        this.mutators = mutators ?? CreateDefaultMutators(schema, codeGeneration);
    }

    public CSharpClientGeneratorFactory(
        RefitGeneratorSettings settings,
        OpenApiDocument document,
        IReadOnlyList<IOpenApiDocumentMutator>? mutators = null)
        : this(settings, settings, settings, document, mutators)
    {
    }

    private static IReadOnlyList<IOpenApiDocumentMutator> CreateDefaultMutators(
        ISchemaConfiguration schema,
        ICodeGenerationConfiguration codeGeneration) =>
    [
        new DisableAdditionalPropertiesMutator(schema.GenerateDefaultAdditionalProperties),
        new ForceAdditionalPropertiesMutator(schema.ForceAdditionalProperties),
        new PromoteConstrainedRequestBodyMutator(),
        new FlattenPrimitiveAllOfMutator(),
        new OneOfDiscriminatorToAllOfMutator(),
        new InlineOneOfDerivedTypesToBaseTypeMutator(),
        new FixMissingIntegerTypesMutator(),
        new CustomIntegerTypeMutator(codeGeneration.CodeGeneratorSettings?.IntegerType ?? IntegerType.Int32),
    ];

    public CustomCSharpClientGenerator Create()
    {
        foreach (var mutator in mutators)
            mutator.Mutate(document);

        // Always on, last, so no other mutator can bring back a value that NJsonSchema emits unescaped
        new NonLiteralValueMutator().Mutate(document);

        // Doc comments are XML, which rejects control characters (#1428)
        new XmlInvalidCharacterMutator().Mutate(document);

        // Doc comments are parsed as Markdown by DocFX, where an unescaped opener is an include or a link.
        // Runs after XML-character removal so escaping sees the final text.
        new MarkdownDocumentationMutator().Mutate(document);

        // The property name generator needs the contract type names, which the generator resolves
        CustomCSharpClientGenerator? generator = null;

        var csharpClientGeneratorSettings = new CSharpClientGeneratorSettings
        {
            GenerateClientClasses = false,
            GenerateDtoTypes = true,
            GenerateClientInterfaces = false,
            GenerateExceptionClasses = false,
            CodeGeneratorSettings =
            {
                PropertyNameGenerator = CreatePropertyNameGenerator(schema => generator!.GetTypeName(schema)),
                TypeNameGenerator = CreateTypeNameGenerator(),
                EnumNameGenerator = new UniqueEnumNameGenerator(),
            },
            CSharpGeneratorSettings =
            {
                Namespace = naming.ContractsNamespace ?? naming.Namespace,
                JsonLibrary = CSharpJsonLibrary.SystemTextJson,
                JsonPolymorphicSerializationStyle =
                    codeGeneration.UsePolymorphicSerialization
                        ? CSharpJsonPolymorphicSerializationStyle.SystemTextJson
                        : CSharpJsonPolymorphicSerializationStyle.NJsonSchema,
                TypeAccessModifier = codeGeneration.TypeAccessibility.ToString().ToLowerInvariant(),
                ClassStyle =
                    codeGeneration.ImmutableRecords ||
                    codeGeneration.CodeGeneratorSettings?.GenerateNativeRecords is true
                        ? CSharpClassStyle.Record
                        : CSharpClassStyle.Poco,
                GenerateNativeRecords =
                    codeGeneration.ImmutableRecords ||
                    codeGeneration.CodeGeneratorSettings?.GenerateNativeRecords is true,
                TemplateDirectory = codeGeneration.CustomTemplateDirectory,
            },
        };
        csharpClientGeneratorSettings.CSharpGeneratorSettings.PropertyAttributeFactory =
            new ReadOnlyWriteOnlyAttributeFactory(
                codeGeneration.CodeGeneratorSettings?.JsonLibraryVersion ?? 8.0m);

        if (codeGeneration.ParameterNameGenerator != null)
        {
            csharpClientGeneratorSettings.ParameterNameGenerator = codeGeneration.ParameterNameGenerator;
        }

        csharpClientGeneratorSettings.CSharpGeneratorSettings.TemplateFactory
            = new CustomTemplateFactory(csharpClientGeneratorSettings.CSharpGeneratorSettings);

        generator = new CustomCSharpClientGenerator(
            document,
            csharpClientGeneratorSettings);

        var csharpGeneratorSettings = generator.Settings.CSharpGeneratorSettings;
        ApplyCodeGeneratorSettings(codeGeneration.CodeGeneratorSettings, csharpGeneratorSettings);

        // NSwag still emits named collection types that inlining leaves unreferenced (#1398)
        csharpGeneratorSettings.ExcludedTypeNames =
        [
            .. csharpGeneratorSettings.ExcludedTypeNames ?? [],
            .. generator.GetInlinedCollectionTypeNames(),
        ];

        var useNativeRecords = codeGeneration.ImmutableRecords || csharpGeneratorSettings.GenerateNativeRecords;
        csharpGeneratorSettings.GenerateNativeRecords = useNativeRecords;
        csharpGeneratorSettings.ClassStyle = useNativeRecords
            ? CSharpClassStyle.Record
            : CSharpClassStyle.Poco;

        return generator;
    }

    private IPropertyNameGenerator CreatePropertyNameGenerator(Func<JsonSchema, string?> getTypeName)
    {
        if (codeGeneration.CodeGeneratorSettings?.PropertyNameGenerator is { } propertyNameGenerator)
        {
            return propertyNameGenerator;
        }

        IPropertyNameGenerator inner = naming.PropertyNamingPolicy switch
        {
            PropertyNamingPolicy.PreserveOriginal => new PreserveOriginalPropertyNameGenerator(),
            _ => new CustomCSharpPropertyNameGenerator(),
        };

        return new UniquePropertyNameGenerator(inner, getTypeName);
    }

    private SafeSchemaTypeNameGenerator CreateTypeNameGenerator()
    {
        var preferredExactTypeNameHints = GetNamedSchemaHints()
            .Where(
                typeNameHint => string.Equals(
                    IdentifierUtils.NormalizeSchemaTypeNameHint(typeNameHint),
                    typeNameHint,
                    StringComparison.Ordinal))
            .ToList();

        return new(new(preferredExactTypeNameHints, StringComparer.Ordinal));
    }

    private IEnumerable<string> GetNamedSchemaHints()
    {
        foreach (var schemaName in document.Components.Schemas.Keys)
        {
            yield return schemaName;
        }

        foreach (var definition in document.Definitions.Keys)
        {
            yield return definition;
        }
    }

    private static void ApplyCodeGeneratorSettings(
        CodeGeneratorSettings? source,
        CSharpGeneratorSettings destination)
    {
        if (source is null)
        {
            return;
        }

        destination.RequiredPropertiesMustBeDefined = source.RequiredPropertiesMustBeDefined;
        destination.GenerateDataAnnotations = source.GenerateDataAnnotations;
        destination.AnyType = source.AnyType;
        destination.DateType = source.DateType;
        destination.DateTimeType = source.DateTimeType;
        destination.TimeType = source.TimeType;
        destination.TimeSpanType = source.TimeSpanType;
        destination.ArrayType = source.ArrayType;
        destination.DictionaryType = source.DictionaryType;
        destination.ArrayInstanceType = source.ArrayInstanceType;
        destination.DictionaryInstanceType = source.DictionaryInstanceType;
        destination.ArrayBaseType = source.ArrayBaseType;
        destination.DictionaryBaseType = source.DictionaryBaseType;
        destination.PropertySetterAccessModifier = source.PropertySetterAccessModifier;
        destination.JsonConverters = source.JsonConverters;
        destination.GenerateImmutableArrayProperties = source.GenerateImmutableArrayProperties;
        destination.GenerateImmutableDictionaryProperties = source.GenerateImmutableDictionaryProperties;
        destination.HandleReferences = source.HandleReferences;
        destination.JsonSerializerSettingsTransformationMethod = source.JsonSerializerSettingsTransformationMethod;
        destination.GenerateJsonMethods = source.GenerateJsonMethods;
        destination.EnforceFlagEnums = source.EnforceFlagEnums;
        destination.InlineNamedDictionaries = source.InlineNamedDictionaries;
        destination.InlineNamedTuples = source.InlineNamedTuples;
        destination.InlineNamedArrays = source.InlineNamedArrays;
        destination.GenerateOptionalPropertiesAsNullable = source.GenerateOptionalPropertiesAsNullable;
        destination.GenerateNullableReferenceTypes = source.GenerateNullableReferenceTypes;
        destination.GenerateNativeRecords = source.GenerateNativeRecords;
        destination.GenerateDefaultValues = source.GenerateDefaultValues;
        destination.InlineNamedAny = source.InlineNamedAny;
        destination.ExcludedTypeNames = source.ExcludedTypeNames;
        destination.JsonLibraryVersion = source.JsonLibraryVersion;

        if (source.PropertyNameGenerator != null)
        {
            destination.PropertyNameGenerator = source.PropertyNameGenerator;
        }
    }
}
