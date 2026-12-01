using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;
using Exceptionless;
using Exceptionless.Plugins;
using Microsoft.ApplicationInsights;
using Microsoft.ApplicationInsights.Extensibility;
using Refitter.Core;
using Spectre.Console.Cli;

namespace Refitter;

[ExcludeFromCodeCoverage]
public static class Analytics
{
    // API keys are stored in the source code because I'm interested in how forks of this project are used.
    private const string ExceptionlessApiKey = "pRql7vmgecZ0Iph6MU5TJE5XsZeesdTe0yx7TN4f";
    private const string ApplicationInsightsConnectionString = "InstrumentationKey=470c204f-b460-493a-9e31-d9b2f5e25abb;IngestionEndpoint=https://westeurope-5.in.applicationinsights.azure.com/;LiveEndpoint=https://westeurope.livediagnostics.monitor.azure.com/;ApplicationId=0836c3ac-e8ac-4e0c-ade8-3e0fadb9b40c";
    private static TelemetryClient telemetryClient = null!;

    internal static void SetTelemetryClient(TelemetryClient? client) =>
        telemetryClient = client!;

    internal static TelemetryClient? GetTelemetryClient() =>
        telemetryClient;

    public static void Configure()
    {
        ExceptionlessClient.Default.Configuration.SetUserIdentity(
            SupportInformation.GetAnonymousIdentity(),
            SupportInformation.GetSupportKey());

        ExceptionlessClient.Default.Configuration.UseSessions();
        ExceptionlessClient.Default.Configuration.SetVersion(typeof(GenerateCommand).Assembly.GetName().Version!);
        ExceptionlessClient.Default.Startup(ExceptionlessApiKey);

        var configuration = TelemetryConfiguration.CreateDefault();
        configuration.ConnectionString = ApplicationInsightsConnectionString;

        telemetryClient = new(configuration);
        telemetryClient.Context.User.Id = SupportInformation.GetSupportKey();
        telemetryClient.Context.Session.Id = Guid.NewGuid().ToString();
        telemetryClient.Context.Operation.Id = Guid.NewGuid().ToString();
        telemetryClient.Context.Device.OperatingSystem = Environment.OSVersion.ToString();
        telemetryClient.Context.Component.Version = typeof(Analytics).Assembly.GetName().Version!.ToString();
        telemetryClient.TelemetryConfiguration.TelemetryInitializers.Add(new SupportKeyInitializer());
    }

    public static void LogFeatureUsage(
        Settings settings,
        RefitGeneratorSettings refitGeneratorSettings)
    {
        if (settings.NoLogging)
            return;

        ApplyTelemetrySource(settings);

        foreach (var property in typeof(Settings).GetProperties())
        {
            if (!CanLogFeature(settings, property))
            {
                continue;
            }

            property.GetCustomAttributes(typeof(CommandOptionAttribute), true)
                .OfType<CommandOptionAttribute>()
                .Where(
                    attribute =>
                        !attribute.LongNames.Contains("namespace") &&
                        !attribute.LongNames.Contains("output") &&
                        !attribute.LongNames.Contains("no-logging") &&
                        !attribute.LongNames.Contains("telemetry-source") &&
                        !attribute.LongNames.Contains("telemetry-file-count") &&
                        !attribute.LongNames.Contains("telemetry-runtime"))
                .ToList()
                .ForEach(attribute => LogFeatureUsage(attribute, property));
        }

        // Like the source generator, report which settings the file uses but never paths, URLs or other free text
        if (!string.IsNullOrWhiteSpace(settings.SettingsFilePath) &&
            ReadSettingsFile(settings.SettingsFilePath!) is { } contents &&
            SettingsSanitizer.Sanitize(contents) is { } sanitizedSettings)
        {
            telemetryClient.TrackEvent(
                "settings-file",
                new Dictionary<string, string>
                {
                    { "settings", sanitizedSettings }
                });
            telemetryClient.Flush();
        }

        LogMsbuildInvocation(settings);
    }

    private static string? ReadSettingsFile(string settingsFilePath)
    {
        try
        {
            return File.ReadAllText(settingsFilePath);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    private static void LogFeatureUsage(CommandOptionAttribute attribute, PropertyInfo property)
    {
        var featureName = attribute.LongNames.FirstOrDefault() ?? property.Name;

        telemetryClient.TrackEvent(featureName);
        telemetryClient.Flush();
    }

    internal static bool IsMsbuildInvocation(string? telemetrySource) =>
        string.Equals(telemetrySource, "msbuild", StringComparison.OrdinalIgnoreCase);

    private static void ApplyTelemetrySource(Settings settings)
    {
        if (string.IsNullOrWhiteSpace(settings.TelemetrySource))
        {
            return;
        }

        telemetryClient.Context.GlobalProperties["telemetry-source"] = settings.TelemetrySource;
        ExceptionlessClient.Default.Configuration.DefaultData["telemetry-source"] = settings.TelemetrySource;
    }

    private static void LogMsbuildInvocation(Settings settings)
    {
        if (!IsMsbuildInvocation(settings.TelemetrySource))
        {
            return;
        }

        Dictionary<string, string> properties = new();
        if (settings.TelemetryFileCount is not null)
        {
            properties["file-count"] = settings.TelemetryFileCount.Value.ToString(CultureInfo.InvariantCulture);
        }

        if (!string.IsNullOrWhiteSpace(settings.TelemetryRuntime))
        {
            properties["runtime"] = settings.TelemetryRuntime;
        }

        telemetryClient.TrackEvent("msbuild-invocation", properties);
        telemetryClient.Flush();
    }

    private static bool CanLogFeature(Settings settings, PropertyInfo property)
    {
        var value = property.GetValue(settings);
        if (value is null or false)
            return false;

        if (property.PropertyType == typeof(string[]) && ((string[])value).Length == 0)
            return false;

        if (property.PropertyType == typeof(MultipleInterfaces) &&
            ((MultipleInterfaces)value) == MultipleInterfaces.Unset)
            return false;

        if (property.PropertyType == typeof(OperationNameGeneratorTypes) &&
            ((OperationNameGeneratorTypes)value) == OperationNameGeneratorTypes.Default)
            return false;

        return true;
    }

    // The OpenAPI path can be a URL with credentials, which must never leave the machine
    internal static string SerializeSettings(Settings settings) =>
        UriCredentialRedactor.Redact(Serializer.Serialize(settings));

    // Redacting withholds the whole text when matching times out, and that text is not JSON
    internal static Dictionary<string, object> SettingsProperties(string json) =>
        json == UriCredentialRedactor.TimedOutMessage
            ? new Dictionary<string, object> { ["settings"] = json }
            : Serializer.Deserialize<Dictionary<string, object>>(json)!;

    // Inner exceptions keep their original messages, which can contain the OpenAPI document URL. When any text
    // of the exception carries URL credentials, a copy of its redacted text is reported instead
    internal static Exception RedactForTelemetry(Exception exception)
    {
        var text = exception.ToString();
        var redacted = UriCredentialRedactor.Redact(text);
        return ReferenceEquals(redacted, text) ? exception : new RedactedException(redacted);
    }

    private sealed class RedactedException(string message) : Exception(message);

    public static async Task LogError(Exception exception, Settings settings)
    {
        if (settings.NoLogging)
            return;

        ApplyTelemetrySource(settings);

        string json = SerializeSettings(settings);
        var properties = SettingsProperties(json);
        var reported = RedactForTelemetry(exception);
        reported
            .ToExceptionless(
                new ContextData(
                    properties))
            .Submit();

        await ExceptionlessClient.Default.ProcessQueueAsync();

        telemetryClient.TrackException(
            reported,
            new Dictionary<string, string>
            {
                { "settings", json }
            });
    }
}
