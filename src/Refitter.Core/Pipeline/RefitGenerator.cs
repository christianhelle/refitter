using System.Text;
using NSwag;

namespace Refitter.Core;

/// <summary>
/// Generates Refit clients and interfaces based on an OpenAPI specification.
/// </summary>
public class RefitGenerator(
    RefitGeneratorSettings settings,
    OpenApiDocument document)
{
    /// <summary>
    /// OpenAPI specifications used to generate Refit clients and interfaces.
    /// This is the filtered/cleaned document after pipeline processing.
    /// </summary>
    public OpenApiDocument OpenApiDocument => document;

    /// <summary>
    /// Indicates whether <see cref="RefitGeneratorSettings.IncludePathMatches"/> removed every path
    /// from the document before operationId filtering ran.
    /// </summary>
    internal bool AllPathsFilteredByPathMatch { get; init; }

    /// <summary>
    /// Operation IDs present in the OpenAPI document before tag, path, or operationId filtering.
    /// Populated by <see cref="CreateAsync(RefitGeneratorSettings, IReadOnlyList{DocumentSet}, CancellationToken)"/>
    /// when <see cref="RefitGeneratorSettings.IncludeOperationIds"/> is non-empty.
    /// </summary>
    internal HashSet<string> DocumentOperationIds { get; init; } = new(StringComparer.Ordinal);

    /// <summary>
    /// Operation IDs remaining after tag and path filtering, immediately before operationId filtering.
    /// Populated by <see cref="CreateAsync(RefitGeneratorSettings, IReadOnlyList{DocumentSet}, CancellationToken)"/>
    /// when <see cref="RefitGeneratorSettings.IncludeOperationIds"/> is non-empty.
    /// </summary>
    internal HashSet<string> AvailableOperationIds { get; init; } = new(StringComparer.Ordinal);

    /// <summary>
    /// Creates a new instance of the <see cref="RefitGenerator"/> class asynchronously
    /// by loading the document from settings, then filtering, and cleaning it.
    /// </summary>
    public static async Task<RefitGenerator> CreateAsync(
        RefitGeneratorSettings settings,
        CancellationToken cancellationToken = default)
    {
        if (settings == null) throw new ArgumentNullException(nameof(settings));

        var sets = await ReadDocumentSetsAsync(settings, cancellationToken).ConfigureAwait(false);
        return await CreateAsync(settings, sets, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a generator from document sets that were already read, so that the OpenAPI documents are
    /// not read again.
    /// </summary>
    internal static async Task<RefitGenerator> CreateAsync(
        RefitGeneratorSettings settings,
        IReadOnlyList<DocumentSet> documentSets,
        CancellationToken cancellationToken = default)
    {
        if (settings == null) throw new ArgumentNullException(nameof(settings));

        var openApiDocument = await OpenApiDocumentFactory
            .CreateAsync(documentSets, cancellationToken)
            .ConfigureAwait(false);
        var includeOperationIds = settings.IncludeOperationIds ?? [];
        var documentOperationIds = includeOperationIds.Length > 0
            ? CollectOperationIds(openApiDocument)
            : new HashSet<string>(StringComparer.Ordinal);
        var processed = RefitDocumentFilter.FilterByTags(openApiDocument, settings.IncludeTags);
        processed = RefitDocumentFilter.FilterByPath(processed, settings.IncludePathMatches);
        var allPathsFilteredByPathMatch = settings.IncludePathMatches is { Length: > 0 } && processed.Paths.Count == 0;
        HashSet<string> availableOperationIds = new HashSet<string>(StringComparer.Ordinal);
        if (includeOperationIds.Length > 0)
        {
            bool hasPriorFilter = settings.IncludeTags is { Length: > 0 } ||
                settings.IncludePathMatches is { Length: > 0 };
            availableOperationIds = hasPriorFilter
                ? CollectOperationIds(processed)
                : documentOperationIds;
        }
        processed = RefitDocumentFilter.FilterByOperationIds(processed, includeOperationIds);
        processed = await CleanSchemaAsync(
                processed,
                settings.TrimUnusedSchema,
                settings.KeepSchemaPatterns,
                settings.IncludeInheritanceHierarchy)
            .ConfigureAwait(false);

        return new(settings, processed)
        {
            AllPathsFilteredByPathMatch = allPathsFilteredByPathMatch,
            DocumentOperationIds = documentOperationIds,
            AvailableOperationIds = availableOperationIds,
        };
    }

    private static HashSet<string> CollectOperationIds(OpenApiDocument document) =>
        new(
            document.Paths.Values
                .Where(pathItem => pathItem != null)
                .SelectMany(pathItem => pathItem.Values)
                .Select(operation => operation?.OperationId)
                .OfType<string>()
                .Where(operationId => !string.IsNullOrWhiteSpace(operationId)),
            StringComparer.Ordinal);

    /// <summary>
    /// Reads the OpenAPI documents of the settings, and every file they reference, once.
    /// </summary>
    internal static async Task<IReadOnlyList<DocumentSet>> ReadDocumentSetsAsync(
        RefitGeneratorSettings settings,
        CancellationToken cancellationToken = default)
    {
        string[] paths;
        if (settings.OpenApiPaths is { Length: > 0 })
        {
            paths = settings.OpenApiPaths;
        }
        else if (settings.OpenApiPath is { } openApiPath && !string.IsNullOrWhiteSpace(openApiPath))
        {
            paths = new[] { openApiPath };
        }
        else
        {
            throw new ArgumentException(
                "Either OpenApiPath or OpenApiPaths must be provided with at least one valid OpenAPI specification path.",
                nameof(settings));
        }

        var sets = new List<DocumentSet>(paths.Length);
        foreach (var path in paths)
        {
            cancellationToken.ThrowIfCancellationRequested();
            sets.Add(await OpenApiDocumentFactory
                .ReadAsync(path, settings.AllowRemoteReferences, cancellationToken)
                .ConfigureAwait(false));
        }

        return sets;
    }

    private static async Task<OpenApiDocument> CleanSchemaAsync(
        OpenApiDocument document,
        bool removeUnusedSchema,
        string[] keepSchemaPatterns,
        bool includeInheritanceHierarchy)
    {
        if (keepSchemaPatterns == null) throw new ArgumentNullException(nameof(keepSchemaPatterns));

        if (!removeUnusedSchema)
            return document;

        var result = await CloneDocumentAsync(document).ConfigureAwait(false);
        var cleaner = new SchemaCleaner(result, keepSchemaPatterns)
        {
            IncludeInheritanceHierarchy = includeInheritanceHierarchy
        };

        cleaner.RemoveUnreferencedSchema();
        return result;
    }

    private static Task<OpenApiDocument> CloneDocumentAsync(OpenApiDocument document)
        => Task.FromResult(RefitDocumentFilter.CloneDocument(document));

    /// <summary>
    /// Generates Refit clients and interfaces based on an OpenAPI specification
    /// and returns the generated code as a string.
    /// </summary>
    /// <returns>The generated code as a string.</returns>
    public string Generate() =>
        UnicodeLineTerminatorSanitizer.Sanitize(
            MarkdownDocumentationSanitizer.EscapeGeneratedXmlDocumentation(
                FormatSingleFile(RunPipeline(document, settings), settings, document)));

    /// <summary>
    /// Generates multiple files containing Refit interfaces and contracts.
    /// </summary>
    /// <returns>A GeneratorOutput containing all generated code files.</returns>
    public GeneratorOutput GenerateMultipleFiles() =>
        new(
            FormatMultipleFiles(RunPipeline(document, settings), settings, document)
                .Select(
                    f => f with
                    {
                        Content = UnicodeLineTerminatorSanitizer.Sanitize(
                            MarkdownDocumentationSanitizer.EscapeGeneratedXmlDocumentation(f.Content))
                    })
                .ToList());

    private static GenerationResult RunPipeline(
        OpenApiDocument document,
        RefitGeneratorSettings settings)
    {
        var factory = new CSharpClientGeneratorFactory(settings, document);
        var generator = factory.Create();
        var docGenerator = new XmlDocumentationGenerator(settings);
        var interfaceGenerator = new InterfaceGenerator(settings, document, generator, docGenerator);

        var pipeline = new GeneratorPipeline(
            interfaceGenerator,
            [
                new Swagger2OptionalReferenceNullabilityNormalizer(),
                new EnumStringConverterInjector(),
                new ClassBaseRecordConverter(),
            ]);

        return pipeline.Run(document, settings, generator);
    }

    private static string FormatSingleFile(
        GenerationResult result,
        RefitGeneratorSettings settings,
        OpenApiDocument document)
    {
        var contracts = settings.GenerateClients
            ? RefitInterfaceImports
                .GetImportedNamespaces(settings)
                .Aggregate(
                    result.Contracts,
                    (current, import) => current.Replace($"{import}.", string.Empty))
            : result.Contracts;
        var output = new StringBuilder()
            .AppendLine(
                settings.GenerateClients
                    ? string.Join("", result.Interfaces.Select(c => c.Content))
                    : string.Empty)
            .AppendLine()
            .AppendLine(settings.GenerateContracts ? contracts : string.Empty)
            .AppendLine(result.SerializerContext)
            .AppendLine(result.DependencyInjectionCode)
            .ToString()
            .TrimEnd();

        var formatted = ApplyContractTypeSuffix(output, settings);
        return settings.GenerateContracts
            ? WithDirectionalConverters(formatted, settings, document)
            : formatted;
    }

    private static IReadOnlyList<GeneratedCode> FormatMultipleFiles(
        GenerationResult result,
        RefitGeneratorSettings settings,
        OpenApiDocument document)
    {
        var generatedFiles = new List<GeneratedCode>(result.Interfaces);

        if (settings.GenerateContracts)
        {
            generatedFiles.Add(new(TypenameConstants.Contracts, result.Contracts));
        }

        if (!string.IsNullOrWhiteSpace(result.SerializerContext))
        {
            generatedFiles.Add(
                new(
                    ClientNaming.Create(settings.Naming, document.Info?.Title).SerializerContextTypeName,
                    result.SerializerContext));
        }

        if (!string.IsNullOrWhiteSpace(result.DependencyInjectionCode))
        {
            generatedFiles.Add(
                new(
                    TypenameConstants.DependencyInjection,
                    result.DependencyInjectionCode));
        }

        var suffixed = ApplyContractTypeSuffix(generatedFiles, settings);
        if (!settings.GenerateContracts)
            return suffixed;

        return suffixed
            .Select(
                file => file.TypeName == TypenameConstants.Contracts
                    ? file with { Content = WithDirectionalConverters(file.Content, settings, document) }
                    : file)
            .ToList();
    }

    private static string ApplyContractTypeSuffix(string content, INamingConfiguration naming)
    {
        var contractTypeSuffix = naming.ContractTypeSuffix;
        return contractTypeSuffix is not null && !string.IsNullOrWhiteSpace(contractTypeSuffix)
            ? ContractTypeSuffixApplier.ApplySuffix(content, contractTypeSuffix)
            : content;
    }

    private static IReadOnlyList<GeneratedCode> ApplyContractTypeSuffix(
        IReadOnlyList<GeneratedCode> generatedFiles,
        INamingConfiguration naming)
    {
        var contractTypeSuffix = naming.ContractTypeSuffix;
        return contractTypeSuffix is not null && !string.IsNullOrWhiteSpace(contractTypeSuffix)
            ? generatedFiles
                .Select(
                    f => f with
                    {
                        Content = ContractTypeSuffixApplier.ApplySuffix(f.Content, contractTypeSuffix)
                    })
                .ToList()
            : generatedFiles;
    }

    private static string WithDirectionalConverters(
        string contracts,
        RefitGeneratorSettings settings,
        OpenApiDocument document)
    {
        var jsonLibraryVersion = settings.CodeGeneratorSettings?.JsonLibraryVersion ?? 8.0m;
        if (jsonLibraryVersion >= 10.0m ||
            string.IsNullOrWhiteSpace(contracts) ||
            !ReadOnlyWriteOnlyAttributeFactory.HasDirectionalProperties(document))
        {
            return contracts;
        }

        var contractsNamespace = settings.ContractsNamespace ?? settings.Namespace;
        return contracts.TrimEnd() + Environment.NewLine + Environment.NewLine +
               ReadOnlyWriteOnlyAttributeFactory.CreateConverterSource(contractsNamespace);
    }
}
