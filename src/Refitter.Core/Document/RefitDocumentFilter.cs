using System.Text.RegularExpressions;

using Newtonsoft.Json;
using NJsonSchema;
using NJsonSchema.Generation;
using NJsonSchema.Infrastructure;
using NSwag;

namespace Refitter.Core;

/// <summary>
/// Filters an OpenAPI document by tags, path patterns, and operation IDs.
/// Each filter operation returns a new document without mutating the input.
/// </summary>
public static class RefitDocumentFilter
{
    /// <summary>
    /// Removes operations from the document that do not match any of the specified tags.
    /// Returns a new document; the original is not modified.
    /// </summary>
    /// <param name="document">The OpenAPI document to filter.</param>
    /// <param name="includeTags">Tags to include. When empty, all operations are kept.</param>
    /// <returns>A new OpenAPI document with only matching operations.</returns>
    public static OpenApiDocument FilterByTags(OpenApiDocument document, string[] includeTags)
    {
        if (document == null) throw new ArgumentNullException(nameof(document));
        if (includeTags == null) throw new ArgumentNullException(nameof(includeTags));

        if (includeTags.Length == 0)
            return document;

        var result = CloneDocument(document);
        var clonedPaths = result.Paths
            .Where(pair => pair.Value != null)
            .ToArray();

        foreach (var path in clonedPaths)
        {
            var methods = path.Value
                .Where(pair => pair.Value != null)
                .ToArray();

            foreach (var method in methods.Where(method => method.Value.Tags?.Exists(includeTags.Contains) != true))
            {
                path.Value.Remove(method.Key);
            }

            if (methods.Length > 0 && path.Value.Count == 0)
                result.Paths.Remove(path.Key);
        }

        return result;
    }

    /// <summary>
    /// Removes paths from the document that do not match any of the specified regular expressions.
    /// Returns a new document; the original is not modified.
    /// </summary>
    /// <param name="document">The OpenAPI document to filter.</param>
    /// <param name="includePathMatches">Regular expressions to match paths against. When empty, all paths are kept.</param>
    /// <returns>A new OpenAPI document with only matching paths.</returns>
    public static OpenApiDocument FilterByPath(OpenApiDocument document, string[] includePathMatches)
    {
        if (document == null) throw new ArgumentNullException(nameof(document));
        if (includePathMatches == null) throw new ArgumentNullException(nameof(includePathMatches));

        if (includePathMatches.Length == 0)
            return document;

        var result = CloneDocument(document);
        var regexes = includePathMatches
            .Select(x => new Regex(x, RegexOptions.Compiled, TimeSpan.FromSeconds(1)))
            .ToArray();
        var paths = result.Paths.Keys
            .Where(pathKey => regexes.All(t => !t.IsMatch(pathKey)))
            .ToArray();

        foreach (string pathKey in paths)
            result.Paths.Remove(pathKey);

        return result;
    }

    /// <summary>
    /// Removes operations from the document whose operation ID does not match any of the specified operation IDs.
    /// Operations without an operation ID are excluded when filtering is active.
    /// Returns a new document; the original is not modified.
    /// </summary>
    /// <param name="document">The OpenAPI document to filter.</param>
    /// <param name="includeOperationIds">Operation IDs to include (exact ordinal match). When empty, all operations are kept.</param>
    /// <returns>A new OpenAPI document with only matching operations.</returns>
    public static OpenApiDocument FilterByOperationIds(OpenApiDocument document, string[] includeOperationIds)
    {
        if (document == null) throw new ArgumentNullException(nameof(document));
        if (includeOperationIds == null) throw new ArgumentNullException(nameof(includeOperationIds));

        if (includeOperationIds.Length == 0)
            return document;

        var includedSet = new HashSet<string>(includeOperationIds, StringComparer.Ordinal);
        var result = CloneDocument(document);
        var clonedPaths = result.Paths
            .Where(pair => pair.Value != null)
            .ToArray();

        foreach (var path in clonedPaths)
        {
            var methods = path.Value
                .Where(pair => pair.Value != null)
                .ToArray();

            foreach (var method in methods.Where(method =>
                string.IsNullOrWhiteSpace(method.Value.OperationId) ||
                !includedSet.Contains(method.Value.OperationId)))
            {
                path.Value.Remove(method.Key);
            }

            if (!path.Value.Any(pair => pair.Value != null))
                result.Paths.Remove(path.Key);
        }

        return result;
    }

    internal static OpenApiDocument CloneDocument(OpenApiDocument document)
    {
        // NSwag omits an explicit empty security array when serializing, so the clone loses the
        // operation-level override that removes root security. Remember those operations and restore
        // the empty collection after parsing. See GHSA-h5h5-3q8g-36cj.
        var emptySecurityOverrides = new List<(string Path, string Method)>();
        foreach (var path in document.Paths)
        {
            if (path.Value == null)
                continue;

            foreach (var method in path.Value)
            {
                if (method.Value?.Security is { Count: 0 })
                    emptySecurityOverrides.Add((path.Key, method.Key));
            }
        }

        string json = SerializeWithoutGeneratingOperationIds(document);

        OpenApiDocument clone;
        try
        {
            clone = OpenApiDocument.FromJsonAsync(
                json,
                Directory.GetCurrentDirectory(),
                SchemaType.Swagger2,
                target => new UnresolvedReferenceResolver(
                    new OpenApiSchemaResolver(target, new SystemTextJsonSchemaGeneratorSettings())))
                .GetAwaiter()
                .GetResult();
        }
        catch (InvalidOperationException ex) when (ReferenceResolutionException.FindIn(ex) is { } rejection)
        {
            throw rejection;
        }

        foreach (var (path, method) in emptySecurityOverrides)
        {
            if (clone.Paths.TryGetValue(path, out var pathItem) &&
                pathItem.TryGetValue(method, out var operation))
            {
                operation.Security = new List<OpenApiSecurityRequirement>();
            }
        }

        return clone;
    }

    // OpenApiDocument.ToJson() calls GenerateOperationIds() first, which writes synthetic
    // operationIds into the source document and renames colliding ones. Serialize without it.
    internal static string SerializeWithoutGeneratingOperationIds(OpenApiDocument document) =>
        JsonSchemaSerialization.ToJson(
            document,
            document.SchemaType,
            OpenApiDocument.GetJsonSerializerContractResolver(document.SchemaType),
            Formatting.Indented);
}
