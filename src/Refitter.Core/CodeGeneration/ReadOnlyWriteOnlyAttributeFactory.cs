using NJsonSchema;
using NJsonSchema.CodeGeneration.CSharp;
using NJsonSchema.CodeGeneration.CSharp.Models;
using NSwag;

namespace Refitter.Core;

/// <summary>
/// Keeps the OpenAPI direction annotations on a shared DTO. A <c>readOnly</c> property may be deserialized
/// from a response but is not serialized into a request; a <c>writeOnly</c> property is serialized into a
/// request but is not deserialized from a response. See GHSA-qrwx-7j23-j4f3 and GHSA-q3w2-3jj5-8vjf.
/// </summary>
internal sealed class ReadOnlyWriteOnlyAttributeFactory(decimal jsonLibraryVersion) : IPropertyAttributeFactory
{
    private const decimal DirectionalIgnoreVersion = 10.0m;

    private const string WhenWriting =
        "[System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWriting)]";

    private const string WhenReading =
        "[System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenReading)]";

    public IEnumerable<string> CreateAttributes(PropertyModel property, JsonSchemaProperty schema)
    {
        var isReadOnly = HasFlag(schema, "readOnly", property => property.IsReadOnly);
        var isWriteOnly = HasFlag(schema, "writeOnly", property => property.IsWriteOnly);
        if (isReadOnly && isWriteOnly)
        {
            yield return "[System.Text.Json.Serialization.JsonIgnore]";
            yield break;
        }

        // NJsonSchema already emits DateFormatConverter for date properties, and a second JsonConverter
        // attribute does not compile. Pre-10 compatibility cannot compose the direction converter with it.
        if (jsonLibraryVersion < DirectionalIgnoreVersion && property.IsDate)
            yield break;

        var propertyType = property.Type.TrimEnd('?');
        if (isReadOnly)
        {
            yield return jsonLibraryVersion >= DirectionalIgnoreVersion
                ? WhenWriting
                : $"[System.Text.Json.Serialization.JsonConverter(typeof(RefitterReadOnlyJsonConverter<{propertyType}>))]";
        }

        if (isWriteOnly)
        {
            yield return jsonLibraryVersion >= DirectionalIgnoreVersion
                ? WhenReading
                : $"[System.Text.Json.Serialization.JsonConverter(typeof(RefitterWriteOnlyJsonConverter<{propertyType}>))]";
        }
    }

    internal static bool HasDirectionalProperties(OpenApiDocument document)
    {
        var found = false;
        SchemaWalker.TraverseDocumentSchemas(
            document,
            schema =>
            {
                if (!found && schema.Properties?.Values.Any(
                        property => HasFlag(property, "readOnly", item => item.IsReadOnly) ||
                                    HasFlag(property, "writeOnly", item => item.IsWriteOnly)) == true)
                    found = true;
            });
        return found;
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

    internal static string CreateConverterSource(string contractsNamespace) => $$"""
        namespace {{contractsNamespace}}
        {
            internal sealed class RefitterReadOnlyJsonConverter<T> : global::System.Text.Json.Serialization.JsonConverter<T>
            {
                public override T Read(ref global::System.Text.Json.Utf8JsonReader reader, global::System.Type typeToConvert, global::System.Text.Json.JsonSerializerOptions options)
                    => global::System.Text.Json.JsonSerializer.Deserialize(ref reader, GetTypeInfo(options))!;

                public override void Write(global::System.Text.Json.Utf8JsonWriter writer, T value, global::System.Text.Json.JsonSerializerOptions options)
                    => global::System.Text.Json.JsonSerializer.Serialize(writer, default(T), GetTypeInfo(options));

                private static global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<T> GetTypeInfo(global::System.Text.Json.JsonSerializerOptions options)
                    => options.GetTypeInfo(typeof(T)) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<T>
                       ?? throw new global::System.InvalidOperationException("Missing JSON type metadata for converter.");
            }

            internal sealed class RefitterWriteOnlyJsonConverter<T> : global::System.Text.Json.Serialization.JsonConverter<T>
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
        }
        """;
}
