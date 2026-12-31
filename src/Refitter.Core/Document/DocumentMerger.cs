using OpenApiDocument = NSwag.OpenApiDocument;

namespace Refitter.Core;

internal sealed class DocumentMerger
{
    private readonly DocumentEquivalenceComparer comparer;

    /// <summary>
    /// Initializes a new instance of the DocumentMerger class.
    /// </summary>
    /// <param name="comparer">The comparer used to detect equivalent document elements during merging.</param>
    public DocumentMerger(DocumentEquivalenceComparer comparer)
    {
        this.comparer = comparer;
    }

    /// <summary>
    /// Merges multiple OpenAPI documents into a single document.
    /// </summary>
    /// <param name="documents">The array of OpenAPI documents to merge.</param>
    /// <param name="multipleInterfaces">The requested interface grouping mode used to determine which merge validations apply.</param>
    /// <returns>A merged OpenAPI document containing all paths, schemas, and other elements from the input documents.</returns>
    public OpenApiDocument Merge(
        OpenApiDocument[] documents,
        MultipleInterfaces multipleInterfaces = MultipleInterfaces.Unset)
    {
        if (documents == null || documents.Length == 0)
            throw new ArgumentException("The documents parameter cannot be null or empty.", nameof(documents));

        if (multipleInterfaces == MultipleInterfaces.ByTag)
            ValidateTagCollisions(documents);

        var baseDocument = CloneDocument(documents[0]);
        var tagNames = new HashSet<string>(baseDocument.Tags.Select(t => t.Name), StringComparer.Ordinal);

        for (var i = 1; i < documents.Length; i++)
        {
            var document = documents[i];
            MergeAll(baseDocument.Paths, document.Paths, "path");
            MergeAll(baseDocument.Components.Schemas, document.Components.Schemas, "schema");
            MergeAll(baseDocument.Definitions, document.Definitions, "definition");
            MergeAll(baseDocument.SecurityDefinitions, document.SecurityDefinitions, "security scheme");

            foreach (var tag in document.Tags.Where(tag => tagNames.Add(tag.Name)))
            {
                baseDocument.Tags.Add(tag);
            }
        }

        return baseDocument;
    }

    private static OpenApiDocument CloneDocument(OpenApiDocument document)
        => RefitDocumentFilter.CloneDocument(document);

    private static void ValidateTagCollisions(IEnumerable<OpenApiDocument> documents)
    {
        var tagNamesByKey = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var document in documents)
        {
            foreach (var tagName in GetTagNames(document))
            {
                if (string.IsNullOrWhiteSpace(tagName))
                    continue;

                var key = tagName.SanitizeControllerTag();
                if (tagNamesByKey.TryGetValue(key, out var existingTagName)
                    && !string.Equals(existingTagName, tagName, StringComparison.Ordinal))
                {
                    throw new InvalidOperationException(
                        $"Cannot merge OpenAPI documents because tags '{existingTagName}' and '{tagName}' collide after sanitization to '{key}'. Refitter fails fast on tag collisions to avoid ambiguous interface grouping and documentation.");
                }

                tagNamesByKey[key] = tagName;
            }
        }
    }

    private static IEnumerable<string> GetTagNames(OpenApiDocument document)
    {
        foreach (var tag in document.Tags ?? [])
        {
            if (tag?.Name != null)
                yield return tag.Name;
        }

        foreach (var operation in document.Paths
                     .SelectMany(path => path.Value, (_, operation) => operation.Value))
        {
            if (operation?.Tags == null)
                continue;

            foreach (var tag in operation.Tags)
            {
                if (tag != null)
                    yield return tag;
            }
        }
    }

    private void MergeAll<TValue>(
        IDictionary<string, TValue> target,
        IDictionary<string, TValue> source,
        string itemType)
    {
        foreach (var item in source)
        {
            MergeIfMissingOrThrowOnConflict(target, item.Key, item.Value, itemType);
        }
    }

    private void MergeIfMissingOrThrowOnConflict<TValue>(
        IDictionary<string, TValue> target,
        string key,
        TValue value,
        string itemType)
    {
        if (!target.TryGetValue(key, out var existingValue))
        {
            target[key] = value;
            return;
        }

        if (!comparer.AreEquivalent(existingValue, value))
            throw CreateMergeConflictException(itemType, key);
    }

    private static InvalidOperationException CreateMergeConflictException(string itemType, string key) =>
        new($"Cannot merge OpenAPI documents because a duplicate {itemType} '{key}' was found. Refitter fails fast on merge collisions to avoid silent data loss.");
}
