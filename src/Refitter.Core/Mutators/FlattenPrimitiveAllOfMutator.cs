using NJsonSchema;
using NSwag;

namespace Refitter.Core;

/// <summary>
/// Collapses a schema whose <c>allOf</c> contains a single primitive sub-schema
/// (e.g. <c>{ "allOf": [ { "type": "string" } ] }</c>) into that primitive type.
/// </summary>
/// <remarks>
/// OpenAPI specifications frequently wrap a primitive in <c>allOf</c> purely to
/// attach a description (since a sibling <c>description</c> next to a <c>$ref</c>
/// is not allowed in OpenAPI 3.0). NSwag treats every <c>allOf</c> as
/// composition and would otherwise generate a class deriving from the primitive
/// type, e.g. <c>public partial class Parent : string</c>, which is invalid C#
/// because <see cref="string"/> and the other primitive types are sealed.
/// </remarks>
internal sealed class FlattenPrimitiveAllOfMutator : IOpenApiDocumentMutator
{
    public void Mutate(OpenApiDocument document)
    {
        SchemaWalker.TraverseDocumentSchemas(document, Flatten);
    }

    private static void Flatten(JsonSchema schema) =>
        Flatten(schema, new HashSet<JsonSchema>());

    // The walker can reach a wrapper before the wrapper it wraps, so inner wrappers are flattened first to give the
    // same result in one pass. The visited set stops at allOf references that lead back to the schema.
    private static void Flatten(JsonSchema schema, HashSet<JsonSchema> visited)
    {
        if (schema.AllOf.Count != 1 || !visited.Add(schema))
            return;

        if (schema.Type == JsonObjectType.Object ||
            schema.Properties.Count != 0 ||
            schema.OneOf.Count != 0 ||
            schema.AnyOf.Count != 0)
            return;

        JsonSchema? inner = schema.AllOf.First().ActualSchema;
        if (inner == null)
            return;

        Flatten(inner, visited);
        if (!IsPrimitive(inner.Type))
            return;

        schema.Type = inner.Type;
        schema.Format = inner.Format;
        if (schema is JsonSchemaProperty property && inner is JsonSchemaProperty innerProperty)
        {
            property.IsReadOnly |= innerProperty.IsReadOnly;
            property.IsWriteOnly |= innerProperty.IsWriteOnly;
        }
        else if (schema is JsonSchemaProperty directionalProperty)
        {
            directionalProperty.IsReadOnly |= IsTrue(inner, "readOnly");
            directionalProperty.IsWriteOnly |= IsTrue(inner, "writeOnly");
        }

        if (schema is not JsonSchemaProperty)
        {
            if (IsTrue(inner, "readOnly"))
            {
                schema.ExtensionData ??= new Dictionary<string, object?>();
                schema.ExtensionData!["readOnly"] = true;
            }

            if (IsTrue(inner, "writeOnly"))
            {
                schema.ExtensionData ??= new Dictionary<string, object?>();
                schema.ExtensionData!["writeOnly"] = true;
            }
        }

        if (string.IsNullOrEmpty(schema.Description))
            schema.Description = inner.Description;

        if (inner.IsEnumeration)
        {
            foreach (object? value in inner.Enumeration)
                schema.Enumeration.Add(value);

            foreach (string name in inner.EnumerationNames)
                schema.EnumerationNames.Add(name);
        }

        schema.AllOf.Clear();
    }

    private static bool IsPrimitive(JsonObjectType type) =>
        type == JsonObjectType.String ||
        type == JsonObjectType.Integer ||
        type == JsonObjectType.Number ||
        type == JsonObjectType.Boolean;

    private static bool IsTrue(JsonSchema schema, string extension)
    {
        if (schema.ExtensionData == null || !schema.ExtensionData.TryGetValue(extension, out var value))
            return false;

        return value is true ||
               (value is string text && string.Equals(text, "true", StringComparison.OrdinalIgnoreCase));
    }
}
