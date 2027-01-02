using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using NJsonSchema;
using NJsonSchema.CodeGeneration.CSharp;
using NJsonSchema.CodeGeneration.CSharp.Models;

namespace Refitter.Core;

/// <summary>
/// Keeps the OpenAPI direction annotations on a shared DTO. A <c>readOnly</c> property may be deserialized
/// from a response but is not serialized into a request; a <c>writeOnly</c> property is serialized into a
/// request but is not deserialized from a response. See GHSA-qrwx-7j23-j4f3 and GHSA-q3w2-3jj5-8vjf.
/// </summary>
internal sealed class ReadOnlyWriteOnlyAttributeFactory(decimal jsonLibraryVersion) : IPropertyAttributeFactory
{
    private const decimal DirectionalIgnoreVersion = 10.0m;

    internal const string ReadOnlyMarker = "RefitterReadOnlyProperty";
    internal const string WriteOnlyMarker = "RefitterWriteOnlyProperty";
    internal const string IgnoreMarker = "RefitterIgnoreProperty";
    internal const string WriteOnlyConverter = "RefitterWriteOnlyJsonConverter";
    internal const string WriteOnlyDateFormatConverter = "RefitterWriteOnlyDateFormatConverter";

    private const string JsonIgnoreAttribute = "[System.Text.Json.Serialization.JsonIgnore]";

    private const string WhenWriting =
        "[System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWriting)]";

    private const string WhenReading =
        "[System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenReading)]";

    public IEnumerable<string> CreateAttributes(PropertyModel property, JsonSchemaProperty schema)
    {
        var isReadOnly = HasFlag(schema, "readOnly", item => item.IsReadOnly);
        var isWriteOnly = HasFlag(schema, "writeOnly", item => item.IsWriteOnly);
        if (isReadOnly && isWriteOnly)
        {
            yield return jsonLibraryVersion >= DirectionalIgnoreVersion
                ? JsonIgnoreAttribute
                : $"[{IgnoreMarker}]";
            yield break;
        }

        if (jsonLibraryVersion >= DirectionalIgnoreVersion)
        {
            if (isReadOnly)
                yield return WhenWriting;

            if (isWriteOnly)
                yield return WhenReading;

            yield break;
        }

        // System.Text.Json 8 and 9 cannot express these directions with JsonIgnore conditions. The contract
        // rewriter turns these markers into directional shadow properties backed by standard attributes.
        if (isReadOnly)
            yield return $"[{ReadOnlyMarker}]";

        if (isWriteOnly)
            yield return $"[{WriteOnlyMarker}]";
    }

    private static bool HasFlag(
        JsonSchemaProperty schema,
        string extension,
        Func<JsonSchemaProperty, bool> getter)
    {
        if (getter(schema))
            return true;

        var actual = schema.ActualSchema;
        if (actual is JsonSchemaProperty actualProperty && getter(actualProperty))
            return true;

        return actual.ExtensionData != null &&
               actual.ExtensionData.TryGetValue(extension, out var value) &&
               (value is true ||
                (value is string text && string.Equals(text, "true", StringComparison.OrdinalIgnoreCase)));
    }

    internal static string CreateConverterSource(string contractsNamespace, string contracts)
    {
        var includeWriteOnly = contracts.Contains($"{WriteOnlyConverter}<", StringComparison.Ordinal);
        var includeDateFormat = contracts.Contains(WriteOnlyDateFormatConverter, StringComparison.Ordinal);
        if (!includeWriteOnly && !includeDateFormat)
            return string.Empty;

        var source = new StringBuilder();
        source.AppendLine($"namespace {contractsNamespace}");
        source.AppendLine("{");
        if (includeWriteOnly)
        {
            source.AppendLine($$"""
                internal sealed class {{WriteOnlyConverter}}<T> : global::System.Text.Json.Serialization.JsonConverter<T>
                {
                    public override T Read(ref global::System.Text.Json.Utf8JsonReader reader, global::System.Type typeToConvert, global::System.Text.Json.JsonSerializerOptions options)
                    {
                        if (!reader.TrySkip())
                            throw new global::System.Text.Json.JsonException("Unable to skip write-only JSON value.");
                        return default!;
                    }

                    public override void Write(global::System.Text.Json.Utf8JsonWriter writer, T value, global::System.Text.Json.JsonSerializerOptions options)
                        => global::System.Text.Json.JsonSerializer.Serialize(writer, value, GetTypeInfo(options));

                    private static global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<T> GetTypeInfo(global::System.Text.Json.JsonSerializerOptions options)
                        => options.GetTypeInfo(typeof(T)) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<T>
                           ?? throw new global::System.InvalidOperationException("Missing JSON type metadata for converter.");
                }
                """);
        }

        if (includeDateFormat && FindDateFormatConverter(contracts) is { } dateFormatConverter)
        {
            source.AppendLine($$"""
                internal sealed class {{WriteOnlyDateFormatConverter}} : {{dateFormatConverter.TypeName}}
                {
                    public override {{dateFormatConverter.ValueType}} Read(ref global::System.Text.Json.Utf8JsonReader reader, global::System.Type typeToConvert, global::System.Text.Json.JsonSerializerOptions options)
                    {
                        if (!reader.TrySkip())
                            throw new global::System.Text.Json.JsonException("Unable to skip write-only JSON value.");
                        return default!;
                    }
                }
                """);
        }

        source.AppendLine("}");
        return source.ToString();
    }

    private static DateFormatConverterInfo? FindDateFormatConverter(string contracts)
    {
        var root = CSharpSyntaxTree.ParseText(contracts).GetCompilationUnitRoot();
        foreach (var declaration in root.DescendantNodes().OfType<ClassDeclarationSyntax>())
        {
            if (!declaration.Identifier.ValueText.StartsWith("DateFormatConverter", StringComparison.Ordinal) ||
                GetBaseConverterType(declaration) is not { } valueType)
            {
                continue;
            }

            return new DateFormatConverterInfo(declaration.Identifier.ValueText, valueType);
        }

        return null;
    }

    private static string? GetBaseConverterType(ClassDeclarationSyntax declaration)
    {
        if (declaration.BaseList?.Types.FirstOrDefault()?.Type is not { } baseType)
            return null;

        var generic = baseType switch
        {
            GenericNameSyntax name => name,
            QualifiedNameSyntax { Right: GenericNameSyntax name } => name,
            AliasQualifiedNameSyntax { Name: GenericNameSyntax name } => name,
            _ => null,
        };
        if (generic is null ||
            generic.Identifier.ValueText != "JsonConverter" ||
            generic.TypeArgumentList.Arguments.Count != 1)
        {
            return null;
        }

        return generic.TypeArgumentList.Arguments[0].WithoutTrivia().ToString();
    }

    private sealed record DateFormatConverterInfo(string TypeName, string ValueType);
}
