using NJsonSchema;
using NSwag;

namespace Refitter.Core;

/// <summary>
/// Promotes inline top-level request body objects that disallow additional properties to named schemas.
/// NSwag otherwise maps an empty object schema to <c>object</c>, which lets a runtime subtype serialize
/// properties the request schema forbids (GHSA-r6w8-jm39-89r6).
/// </summary>
internal sealed class PromoteConstrainedRequestBodyMutator : IOpenApiDocumentMutator
{
    public void Mutate(OpenApiDocument document)
    {
        var knownTypeNames = new HashSet<string>(document.Components.Schemas.Keys, StringComparer.Ordinal);
        knownTypeNames.UnionWith(document.Definitions.Keys);

        foreach (var operation in document.Paths.Values.SelectMany(path => path.Values))
        {
            if (operation.RequestBody?.Content == null)
                continue;

            foreach (var mediaType in operation.RequestBody.Content.Values)
            {
                var schema = mediaType.Schema;
                if (schema == null || schema.HasReference || !IsConstrainedEmptyObject(schema))
                    continue;

                var typeName = IdentifierUtils.Counted(knownTypeNames, "Body");
                knownTypeNames.Add(typeName);

                var bodySchema = new JsonSchema
                {
                    Type = JsonObjectType.Object,
                    AllowAdditionalProperties = false,
                    Description = schema.Description,
                };
                document.Components.Schemas[typeName] = bodySchema;
                mediaType.Schema = new JsonSchema { Reference = bodySchema };
            }
        }
    }

    private static bool IsConstrainedEmptyObject(JsonSchema schema) =>
        schema.Type == JsonObjectType.Object &&
        schema.Properties.Count == 0 &&
        schema.AllOf.Count == 0 &&
        schema.AnyOf.Count == 0 &&
        schema.OneOf.Count == 0 &&
        schema.AdditionalPropertiesSchema == null &&
        !schema.AllowAdditionalProperties;
}
