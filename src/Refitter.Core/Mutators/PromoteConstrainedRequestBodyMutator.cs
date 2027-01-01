using NJsonSchema;
using NSwag;

namespace Refitter.Core;

/// <summary>
/// Promotes inline closed empty object schemas to named schemas. NSwag otherwise maps an empty object schema
/// to <c>object</c>, which lets a runtime subtype serialize properties the schema forbids (GHSA-r6w8-jm39-89r6,
/// GHSA-h2x3-p665-p33x and GHSA-jrc6-pwfp-29q4).
/// </summary>
internal sealed class PromoteConstrainedRequestBodyMutator : IOpenApiDocumentMutator
{
    public void Mutate(OpenApiDocument document)
    {
        var knownTypeNames = new HashSet<string>(document.Components.Schemas.Keys, StringComparer.Ordinal);
        knownTypeNames.UnionWith(document.Definitions.Keys);
        var visited = new HashSet<JsonSchema>(JsonSchemaReferenceComparer.Instance);

        foreach (var schema in document.Components.Schemas.Values.ToArray())
            Traverse(schema, null);

        foreach (var pathItem in document.Paths.Values.Where(pathItem => pathItem != null))
        {
            foreach (var parameter in pathItem.Parameters)
                Visit(parameter, null);

            foreach (var operation in pathItem.Values.Where(operation => operation != null))
            {
                foreach (var parameter in operation.ActualParameters)
                    Visit(parameter, null);

                if (operation.RequestBody?.Content != null)
                {
                    foreach (var mediaType in operation.RequestBody.Content.Values)
                        Visit(mediaType.Schema, null);
                }

                foreach (var response in operation.ActualResponses.Values)
                {
                    foreach (var header in response.Headers.Values)
                        Visit(header, null);

                    foreach (var mediaType in response.Content.Values)
                        Visit(mediaType.Schema, null);
                }
            }
        }

        void Visit(JsonSchema? schema, string? nameHint)
        {
            if (schema == null)
                return;

            if (!schema.HasReference && IsConstrainedEmptyObject(schema))
            {
                Promote(schema, nameHint);
                return;
            }

            Traverse(schema, nameHint);
        }

        void Traverse(JsonSchema schema, string? nameHint)
        {
            if (schema.HasReference)
                return;

            var actualSchema = schema.ActualSchema;
            if (!visited.Add(actualSchema))
                return;

            Visit(actualSchema.AdditionalItemsSchema, nameHint);
            Visit(actualSchema.AdditionalPropertiesSchema, nameHint);
            Visit(actualSchema.DictionaryKey, nameHint);
            Visit(actualSchema.Item, nameHint);

            foreach (var item in actualSchema.Items)
                Visit(item, nameHint);

            Visit(actualSchema.Not, nameHint);

            foreach (var property in actualSchema.Properties)
                Visit(property.Value, property.Key);

            foreach (var property in actualSchema.PatternProperties)
                Visit(property.Value, nameHint);

            foreach (var subSchema in actualSchema.AllOf)
                Visit(subSchema, nameHint);

            foreach (var subSchema in actualSchema.OneOf)
                Visit(subSchema, nameHint);

            foreach (var subSchema in actualSchema.AnyOf)
                Visit(subSchema, nameHint);

            foreach (var definition in actualSchema.Definitions)
                Visit(definition.Value, definition.Key);
        }

        void Promote(JsonSchema schema, string? nameHint)
        {
            var baseName = string.IsNullOrWhiteSpace(nameHint)
                ? "Body"
                : IdentifierUtils.Sanitize(nameHint!.CapitalizeFirstCharacter());
            var typeName = IdentifierUtils.Counted(knownTypeNames, baseName);
            knownTypeNames.Add(typeName);

            var promotedSchema = new JsonSchema
            {
                Type = JsonObjectType.Object,
                AllowAdditionalProperties = false,
                Description = schema.Description,
            };
            foreach (var patternProperty in schema.PatternProperties)
                promotedSchema.PatternProperties.Add(patternProperty);
            document.Components.Schemas[typeName] = promotedSchema;

            schema.Reference = promotedSchema;
            schema.Type = JsonObjectType.None;
            schema.Properties.Clear();
            schema.AllOf.Clear();
            schema.AnyOf.Clear();
            schema.OneOf.Clear();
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
