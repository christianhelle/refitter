using NJsonSchema;
using NSwag;

namespace Refitter.Core;

/// <summary>
/// Escapes Markdown link and DocFX directive openers in documentation text that the generator carries into
/// XML documentation comments. Covers the descriptions rendered by NJsonSchema templates (class, property,
/// enum) and the descriptions emitted by <see cref="XmlDocumentationGenerator"/>.
/// </summary>
internal sealed class MarkdownDocumentationMutator : IOpenApiDocumentMutator
{
    public void Mutate(OpenApiDocument document)
    {
        if (document.Info != null)
            Apply(document.Info.Description, text => document.Info.Description = text);

        foreach (var tag in document.Tags?.Where(tag => tag != null) ?? [])
            Apply(tag.Description, text => tag.Description = text);

        foreach (var pathItem in (document.Paths?.Values ?? []).Where(pathItem => pathItem != null))
        {
            foreach (var parameter in pathItem.Parameters ?? [])
                Apply(parameter.Description, text => parameter.Description = text);

            foreach (var operation in pathItem.Values.Where(operation => operation != null))
                MutateOperation(operation);
        }

        foreach (var response in (document.Responses?.Values ?? []).Where(response => response != null))
            MutateResponse(response);

        foreach (var parameter in (document.Parameters?.Values ?? []).Where(parameter => parameter != null))
            Apply(parameter.Description, text => parameter.Description = text);

        SchemaWalker.TraverseDocumentSchemas(
            document,
            schema => Apply(schema.Description, text => schema.Description = text));
    }

    private static void MutateOperation(OpenApiOperation operation)
    {
        Apply(operation.Summary, text => operation.Summary = text);
        Apply(operation.Description, text => operation.Description = text);

        foreach (var parameter in (operation.Parameters ?? []).Where(parameter => parameter != null))
            Apply(parameter.Description, text => parameter.Description = text);

        if (operation.RequestBody != null)
            Apply(operation.RequestBody.Description, text => operation.RequestBody.Description = text);

        foreach (var response in (operation.Responses?.Values ?? []).Where(response => response != null))
            MutateResponse(response);
    }

    private static void MutateResponse(OpenApiResponse response)
    {
        Apply(response.Description, text => response.Description = text);

        foreach (var header in (response.Headers?.Values ?? []).Where(header => header != null))
            Apply(header.Description, text => header.Description = text);
    }

    private static void Apply(string? text, Action<string> assign)
    {
        var escaped = MarkdownDocumentationSanitizer.Escape(text);
        if (escaped != null && !ReferenceEquals(escaped, text))
            assign(escaped);
    }
}
