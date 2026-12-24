using System.Diagnostics;
using Microsoft.OpenApi;
using Refitter.Core;
using Refitter.Core.Validation;

namespace Refitter;

public static class GenerationOrchestrator
{
    public static async Task<int> RunAsync(
        RefitGeneratorSettings generatorSettings,
        Settings cliSettings,
        IGenerationReporter reporter,
        CancellationToken cancellationToken)
    {
        try
        {
            var stopwatch = Stopwatch.StartNew();
            reporter.ReportHeader(VersionHelper.GetVersion());

            var supportKey = cliSettings.NoLogging
                ? "Unavailable when logging is disabled"
                : SupportInformation.GetSupportKey();

            reporter.ReportSupportKey(supportKey);

            string? settingsFilePath = cliSettings.SettingsFilePath;
            if (!string.IsNullOrWhiteSpace(settingsFilePath))
            {
                RefitterSettingsLoader.ResolveRelativeSpecPaths(
                    generatorSettings,
                    Path.GetDirectoryName(Path.GetFullPath(settingsFilePath)) ?? string.Empty);
            }

            var writer = new CliFileWriter(reporter);
            IValidator? validator = cliSettings.SkipValidation
                ? null
                : new OpenApiValidatorAdapter();

            var runner = new RefitterRunner();
            var result = await runner.RunAsync(
                generatorSettings,
                writer,
                validator,
                settingsFilePath,
                cliSettings.OutputPath,
                cancellationToken);

            if (result.ExitCode != 0)
                throw result.Exception ?? new InvalidOperationException(
                    result.Diagnostics.FirstOrDefault()?.Message ?? "Unknown error");

            Analytics.LogFeatureUsage(cliSettings, generatorSettings);

            if (string.IsNullOrWhiteSpace(cliSettings.SettingsFilePath))
                await GenerateCommand.WriteRefitterSettingsFile(
                    cliSettings,
                    generatorSettings,
                    cancellationToken);

            ReportWarnings(result, generatorSettings, reporter);

            stopwatch.Stop();
            reporter.ReportSuccess(stopwatch.Elapsed, generatorSettings.GenerateMultipleFiles);

            if (!cliSettings.NoBanner)
                reporter.ReportDonationBanner();

            return 0;
        }
        catch (Exception exception)
        {
            return await HandleFailureAsync(exception, cliSettings, reporter);
        }
    }

    private static void ReportWarnings(
        RunResult result,
        RefitGeneratorSettings generatorSettings,
        IGenerationReporter reporter)
    {
        if (result.Warnings.Count > 0)
            reporter.ReportConfigurationWarnings(result.Warnings);

        var filteredPaths = result.Diagnostics
            .FirstOrDefault(d => d.Kind == RunnerDiagnosticKind.AllPathsFiltered);
        if (filteredPaths != null)
            reporter.ReportAllPathsFilteredWarning(generatorSettings.IncludePathMatches);

        var missingOperationIds = result.Diagnostics
            .Where(d => d.Kind == RunnerDiagnosticKind.OperationIdNotFound)
            .Select(d => d.Message)
            .ToArray();
        if (missingOperationIds.Length > 0)
            reporter.ReportOperationIdNotFoundWarnings(missingOperationIds);
    }

    private static async Task<int> HandleFailureAsync(
        Exception exception,
        Settings cliSettings,
        IGenerationReporter reporter)
    {
        reporter.ReportGenerationFailed();

        if (exception is OpenApiUnsupportedSpecVersionException unsupportedSpecVersionException)
            reporter.ReportUnsupportedVersion(unsupportedSpecVersionException.SpecificationVersion);

        if (exception is OpenApiValidationException validationException)
            ReportValidationDiagnostics(reporter, validationException);
        else
            reporter.ReportExceptionDetails(exception);

        if (!cliSettings.SkipValidation)
            reporter.ReportSkipValidationSuggestion();

        reporter.ReportSupportHelp();

        await Analytics.LogError(exception, cliSettings);
        return ToProcessExitCode(exception);
    }

    internal static void ReportValidationDiagnostics(
        IGenerationReporter reporter,
        OpenApiValidationException exception)
    {
        reporter.ReportValidationFailed();

        foreach (OpenApiError error in exception.ValidationResult.Diagnostics.Errors)
            reporter.ReportValidationDiagnostic(error, isError: true);

        foreach (OpenApiError warning in exception.ValidationResult.Diagnostics.Warnings)
            reporter.ReportValidationDiagnostic(warning, isError: false);
    }

    /// <summary>
    /// Maps an exception to a process exit code that stays non-zero after the platform
    /// truncates it. Unix keeps only the low 8 bits, so HResults ending in 0x00 - such as
    /// 0x80131500, the default for <see cref="Exception"/> and therefore for
    /// <c>OpenApiValidationException</c> - would otherwise be reported as success.
    /// </summary>
    internal static int ToProcessExitCode(Exception exception) =>
        (exception.HResult & 0xFF) != 0 ? exception.HResult : 1;
}
