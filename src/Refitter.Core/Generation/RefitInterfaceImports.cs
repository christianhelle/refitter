using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace Refitter.Core;

internal static class RefitInterfaceImports
{
    private static readonly string[] defaultNamespases =
    [
        "Refit",
        "System.Collections.Generic",
        "System.Text.Json.Serialization",
    ];

    public static string[] GetImportedNamespaces(
        RefitGeneratorSettings settings,
        bool usesHttpResponseMessage = false,
        bool usesStream = false)
    {
        var namespaces = new List<string>(defaultNamespases);

        if (settings.ApizrSettings?.WithRequestOptions == true)
        {
            namespaces.Add("Apizr.Configuring.Request");
        }
        else if (settings.UseCancellationTokens)
        {
            namespaces.Add("System.Threading");
        }

        namespaces.Add(
            settings.ReturnIObservable
                ? "System.Reactive"
                : "System.Threading.Tasks");

        if (usesHttpResponseMessage)
        {
            namespaces.Add("System.Net.Http");
        }

        if (usesStream)
        {
            namespaces.Add("System.IO");
        }

        if (settings.ExcludeNamespaces.Length != 0)
        {
            var exclusionNamespacesRegexes = settings.ExcludeNamespaces
                .Where(n => !string.IsNullOrWhiteSpace(n))
                .Select(x => new Regex(x, RegexOptions.Compiled, TimeSpan.FromSeconds(1)))
                .ToList();

            var excludedNamespaces = exclusionNamespacesRegexes.SelectMany(k => namespaces.Where(x => k.IsMatch(x)));
            namespaces = namespaces.Except(excludedNamespaces).ToList();
        }

        if (settings.ContractsNamespace is not null && settings.Namespace != settings.ContractsNamespace)
        {
            namespaces.Add(settings.ContractsNamespace);
        }

        return namespaces.ToArray();
    }

    [SuppressMessage(
        "MicrosoftCodeAnalysisCorrectness",
        "RS1035:Do not use APIs banned for analyzers",
        Justification = "This tool is cross platform")]
    public static string GenerateNamespaceImports(
        RefitGeneratorSettings settings,
        bool usesHttpResponseMessage = false,
        bool usesStream = false)
    {
        var namespaces = GetImportedNamespaces(settings, usesHttpResponseMessage, usesStream);
        return namespaces.Length == 0
            ? string.Empty
            : string.Join(
                Environment.NewLine,
                namespaces.Select(ns => $"using {ns};"));
    }
}
