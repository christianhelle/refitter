using NJsonSchema;
using NJsonSchema.Generation;
using NJsonSchema.References;

namespace Refitter.Core;

/// <summary>
/// Prevents a serialized document clone from fetching external schema references. Callers that only
/// restructure an in-memory document have no checked reference set, so an external reference is rejected
/// instead of being resolved from the network or filesystem. See GHSA-m58q-4wj8-v3fj.
/// </summary>
internal sealed class UnresolvedReferenceResolver(JsonSchemaAppender schemaAppender)
    : JsonReferenceResolver(schemaAppender)
{
    public override Task<IJsonReference> ResolveUrlReferenceAsync(
        string url,
        CancellationToken cancellationToken = default) =>
        throw Blocked(url);

    public override Task<IJsonReference> ResolveFileReferenceAsync(
        string filePath,
        CancellationToken cancellationToken = default) =>
        throw Blocked(filePath);

    private static ReferenceResolutionException Blocked(string path) =>
        new($"External reference \"{Describe(path)}\" cannot be resolved while cloning an in-memory document. " +
            "Refitter does not fetch external references while filtering.");

    private static string Describe(string path)
    {
        if (Uri.TryCreate(path, UriKind.Absolute, out var uri) &&
            (uri.Scheme.Equals("http", StringComparison.OrdinalIgnoreCase) ||
             uri.Scheme.Equals("https", StringComparison.OrdinalIgnoreCase)))
        {
            return uri.GetLeftPart(UriPartial.Path);
        }

        return path;
    }
}
