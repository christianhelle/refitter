using System.Diagnostics;
using Refitter.Core.Validation;

namespace Refitter.Core;

/// <summary>
/// Encapsulates the shared generation workflow across all distribution forms (CLI, MSBuild, Source Generator).
/// Handles generator creation, code generation, output planning, validation, warning detection, and file writing.
/// </summary>
public class RefitterRunner
{
    /// <summary>
    /// Runs the complete generation workflow.
    /// </summary>
    /// <param name="settings">The generator settings.</param>
    /// <param name="writer">Optional file writer for writing output files. When null, files are not written.</param>
    /// <param name="validator">Optional validator for OpenAPI spec validation. When null, validation is skipped.</param>
    /// <param name="settingsFilePath">Optional path to the .refitter settings file, used for resolving relative output paths.</param>
    /// <param name="outputPath">Optional CLI output path override.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>A <see cref="RunResult"/> containing generated files, warnings, diagnostics, and the exit code.</returns>
#pragma warning disable S2325 // Instance method kept for public API compatibility
    public async Task<RunResult> RunAsync(
#pragma warning restore S2325
        RefitGeneratorSettings settings,
        IFileWriter? writer = null,
        IValidator? validator = null,
        string? settingsFilePath = null,
        string? outputPath = null,
        CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();
        var warnings = new List<Warning>();
        var diagnostics = new List<RunnerDiagnostic>();

        try
        {
            var documentSets = await RefitGenerator.ReadDocumentSetsAsync(
                settings,
                cancellationToken);

            var generator = await RefitGenerator.CreateAsync(
                settings,
                documentSets,
                cancellationToken);

            var output = GenerateCode(generator, settings);

            var plannedFiles = OutputPlanner.Plan(
                output,
                settings,
                settingsFilePath,
                outputPath);

            if (validator != null)
            {
                await ValidateOpenApiSpecsAsync(
                    settings,
                    documentSets,
                    validator,
                    diagnostics,
                    cancellationToken);
            }

            if (writer != null)
            {
                await WriteFilesAsync(plannedFiles, writer, cancellationToken);
            }

            DetectWarnings(settings, warnings);

            DetectPathFilteringDiagnostics(settings, generator, diagnostics);

            DetectOperationIdFilteringDiagnostics(settings, generator, diagnostics);

            stopwatch.Stop();

            return new RunResult(
                plannedFiles,
                warnings.AsReadOnly(),
                diagnostics.AsReadOnly(),
                stopwatch.Elapsed,
                ExitCode: 0);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();

            var errorDiagnostics = new List<RunnerDiagnostic>(diagnostics)
            {
                new RunnerDiagnostic(ex.Message, IsError: true)
            };

            return new RunResult(
                Array.Empty<PlannedFile>(),
                warnings.AsReadOnly(),
                errorDiagnostics.AsReadOnly(),
                stopwatch.Elapsed,
                ex.HResult,
                ex);
        }
    }

    private static GeneratorOutput GenerateCode(RefitGenerator generator, RefitGeneratorSettings settings)
    {
        if (settings.GenerateMultipleFiles)
        {
            return generator.GenerateMultipleFiles();
        }
        else
        {
            var code = generator.Generate()
                .Replace("\r\n", "\n")
                .Replace("\n", "\r\n");
            return new GeneratorOutput(
                new List<GeneratedCode> { new(string.Empty, code) });
        }
    }

    private static async Task ValidateOpenApiSpecsAsync(
        RefitGeneratorSettings settings,
        IReadOnlyList<DocumentSet> documentSets,
        IValidator validator,
        List<RunnerDiagnostic> diagnostics,
        CancellationToken cancellationToken)
    {
        var openApiPaths = GetOpenApiPaths(settings);
        for (var i = 0; i < documentSets.Count; i++)
        {
            // The built-in validator validates what was read for generation. A custom validator is handed the
            // path, and reads the document itself
            var validationResult = validator is OpenApiValidatorAdapter
                ? await OpenApiValidator.ValidateAsync(documentSets[i], cancellationToken)
                : await validator.ValidateAsync(
                    openApiPaths[i],
                    settings.AllowRemoteReferences,
                    cancellationToken);

            foreach (var error in validationResult.Diagnostics.Errors)
                diagnostics.Add(new RunnerDiagnostic(error.Message, IsError: true));

            foreach (var warning in validationResult.Diagnostics.Warnings)
                diagnostics.Add(new RunnerDiagnostic(warning.Message, IsError: false));

            validationResult.ThrowIfInvalid();
        }
    }

    private static async Task WriteFilesAsync(
        IReadOnlyList<PlannedFile> plannedFiles,
        IFileWriter writer,
        CancellationToken cancellationToken)
    {
        foreach (var file in plannedFiles)
        {
            await writer.WriteAsync(file, cancellationToken);
        }
    }

    private static void DetectPathFilteringDiagnostics(
        RefitGeneratorSettings settings,
        RefitGenerator generator,
        List<RunnerDiagnostic> diagnostics)
    {
        if (generator.AllPathsFilteredByPathMatch)
        {
            diagnostics.Add(new RunnerDiagnostic(
                $"All paths were filtered out by include path patterns: [{string.Join(", ", settings.IncludePathMatches)}]",
                IsError: false)
            {
                Kind = RunnerDiagnosticKind.AllPathsFiltered,
            });
        }
    }

    private static void DetectOperationIdFilteringDiagnostics(
        RefitGeneratorSettings settings,
        RefitGenerator generator,
        List<RunnerDiagnostic> diagnostics)
    {
        if (settings.IncludeOperationIds is not { Length: > 0 })
            return;

        HashSet<string> availableIds = generator.AvailableOperationIds;
        HashSet<string> documentIds = generator.DocumentOperationIds;
        HashSet<string> seen = new HashSet<string>(StringComparer.Ordinal);

        foreach (string requestedId in settings.IncludeOperationIds)
        {
            string normalizedId = requestedId ?? string.Empty;
            if (!seen.Add(normalizedId))
                continue;

            if (!string.IsNullOrWhiteSpace(normalizedId) && availableIds.Contains(normalizedId))
                continue;

            string message = FormatOperationIdNotFoundMessage(normalizedId, availableIds, documentIds);
            diagnostics.Add(new RunnerDiagnostic(message, IsError: false)
            {
                Kind = RunnerDiagnosticKind.OperationIdNotFound,
            });
        }
    }

    private static string FormatOperationIdNotFoundMessage(
        string normalizedId,
        HashSet<string> availableIds,
        HashSet<string> documentIds)
    {
        if (!string.IsNullOrWhiteSpace(normalizedId) && documentIds.Contains(normalizedId))
        {
            return $"Operation ID '{normalizedId}' exists in the OpenAPI document, " +
                "but was excluded by includeTags or includePathMatches.";
        }

        string trimmed = normalizedId.Trim();
        string[] caseInsensitiveMatches = string.IsNullOrWhiteSpace(trimmed)
            ? Array.Empty<string>()
            : availableIds
                .Where(id => string.Equals(id, trimmed, StringComparison.OrdinalIgnoreCase))
                .OrderBy(id => id, StringComparer.Ordinal)
                .ToArray();

        return caseInsensitiveMatches.Length switch
        {
            1 => $"Operation ID '{normalizedId}' was not found in the OpenAPI document. " +
                $"Did you mean '{caseInsensitiveMatches[0]}'? (operationId matching is exact and case-sensitive)",
            > 1 => $"Operation ID '{normalizedId}' was not found in the OpenAPI document. " +
                $"Did you mean one of: {string.Join(", ", caseInsensitiveMatches.Select(id => $"'{id}'"))}? " +
                "(operationId matching is exact and case-sensitive)",
            _ => $"Operation ID '{normalizedId}' was not found in the OpenAPI document.",
        };
    }

    internal static string[] GetOpenApiPaths(RefitGeneratorSettings settings)
    {
        if (settings.OpenApiPaths is { Length: > 0 })
            return settings.OpenApiPaths;

        if (settings.OpenApiPath is not null)
            return new[] { settings.OpenApiPath };

        return Array.Empty<string>();
    }

    /// <summary>
    /// Detects configuration warnings in the settings and adds them to the provided list.
    /// </summary>
    internal static void DetectWarnings(
        RefitGeneratorSettings settings,
        List<Warning> warnings)
    {
        if (settings is { UseIsoDateFormat: true, CodeGeneratorSettings.DateFormat: not null })
        {
            warnings.Add(
                new Warning(
                    "Date Format Override",
                    "'codeGeneratorSettings.dateFormat' will be ignored due to 'useIsoDateFormat' set to true")
                {
                    Kind = WarningKind.DateFormatOverride,
                });
        }

#pragma warning disable CS0618
        if (settings.DependencyInjectionSettings?.UsePolly is true)
#pragma warning restore CS0618
        {
            warnings.Add(
                new Warning(
                    "Deprecated Setting",
                    "The 'usePolly' property is deprecated. Use 'transientErrorHandler: Polly' instead")
                {
                    Kind = WarningKind.DeprecatedSetting,
                });
        }
    }
}
