using NSwag;

namespace Refitter.Core;

internal sealed class DisableAdditionalPropertiesMutator(bool generateDefaultAdditionalProperties)
    : IOpenApiDocumentMutator
{
    public void Mutate(OpenApiDocument document)
    {
        if (generateDefaultAdditionalProperties)
            return;

        // Inline schemas composed into a named component generate their own DTO members, so the
        // setting has to reach every composed branch and nested schema, not only the component root.
        // An explicit additionalProperties schema is not the generator default and stays untouched.
        SchemaWalker.TraverseDocumentSchemas(
            document,
            schema =>
            {
                if (schema.AdditionalPropertiesSchema == null)
                    schema.AllowAdditionalProperties = false;
            });
    }
}
