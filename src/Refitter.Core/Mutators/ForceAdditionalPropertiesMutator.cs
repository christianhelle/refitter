using NSwag;

namespace Refitter.Core;

internal sealed class ForceAdditionalPropertiesMutator(bool forceAdditionalProperties)
    : IOpenApiDocumentMutator
{
    public void Mutate(OpenApiDocument document)
    {
        if (!forceAdditionalProperties)
            return;

        // The force setting must reopen every schema the disable setting can close, including inline
        // composed branches and nested schemas. An explicit additionalProperties schema stays untouched.
        SchemaWalker.TraverseDocumentSchemas(
            document,
            schema =>
            {
                if (schema.AdditionalPropertiesSchema is null)
                    schema.AllowAdditionalProperties = true;
            });
    }
}
