using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using H.Generators.Extensions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;
using Refitter.Core;

namespace Refitter.SourceGenerator;

/// <summary>
/// Source generator for Refitter that generates Refit interfaces from .refitter configuration files.
/// </summary>
[ExcludeFromCodeCoverage]
[Generator(LanguageNames.CSharp)]
internal sealed class RefitterSourceGenerator : IIncrementalGenerator
{
    internal const string Category = "Refitter";
    private const string RefitterDiagnosticTitle = Category;

    /// <summary>
    /// Initializes the incremental generator with the necessary configurations.
    /// </summary>
    /// <param name="context">The initialization context for the incremental generator.</param>
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var refitterFiles = context
            .AdditionalTextsProvider
            .Where(text => text.Path.EndsWith(".refitter", StringComparison.InvariantCultureIgnoreCase));

        // collect and sort the paths of the .refitter files for logging
        var refitterPathList = refitterFiles
            .Select((t, _) => t.Path)
            .CollectAsEquatableArray()
            .Select((arr, _) => arr.AsImmutableArray().Sort(StringComparer.InvariantCultureIgnoreCase).AsEquatableArray());

        // add a source output that warns when no .refitter files were found
        context.RegisterSourceOutput(refitterPathList, static (spc, paths) =>
        {
            if (paths.IsEmpty)
            {
                spc.ReportDiagnostic(CreateDiagnostic(CreateNoRefitterFilesFoundDiagnostic()));
            }
        });

        // generate code for each .refitter file and add it to the compilation, with hint names
        // made unique across all .refitter files since Roslyn requires that per generator
        // Refit 17 dropped the reflection-based APIs, so the generated code adapts to the referenced Refit version
        var refitReference = context.CompilationProvider
            .Select((compilation, _) =>
            {
                var references = compilation.ReferencedAssemblyNames
                    .Select(identity => (identity.Name, identity.Version))
                    .ToArray();
                return (
                    MajorVersion: RefitVersion.FindMajorVersion(references),
                    ReflectionRegistration: RefitVersion.ReferencesReflectionRegistration(references));
            });
        var refitGeneratorRuns = context.AnalyzerConfigOptionsProvider
            .Select((options, _) => RunsRefitGenerator(options));
        var generatedCode = refitterFiles
            .Combine(refitReference.Combine(refitGeneratorRuns))
            .Select((input, cancellationToken) => GenerateCode(
                input.Left,
                input.Right.Left.MajorVersion,
                input.Right.Left.ReflectionRegistration,
                input.Right.Right,
                cancellationToken))
            .Collect()
            .Select((results, _) => AssignUniqueHintNames(results));
        context.RegisterSourceOutput(generatedCode, ProcessResults);

        // run the generators that need to see Refitter's output, since generators can't see each other's sources
        var nestedInputs = context.CompilationProvider
            .Combine(generatedCode.Select((results, _) => results
                .SelectMany(code => code.Sources)
                .ToImmutableArray()
                .AsEquatableArray()))
            .Combine(context.ParseOptionsProvider)
            .Combine(context.AnalyzerConfigOptionsProvider);

        context.RegisterImplementationSourceOutput(
            nestedInputs,
            static (spc, input) => RunNestedGenerators(
                spc,
                input.Left.Left.Left,
                input.Left.Left.Right,
                (CSharpParseOptions)input.Left.Right,
                input.Right));
    }

    private static void RunNestedGenerators(
        SourceProductionContext context,
        Compilation compilation,
        EquatableArray<GeneratedSource> refitterSources,
        CSharpParseOptions parseOptions,
        AnalyzerConfigOptionsProvider optionsProvider)
    {
        var refitterTrees = refitterSources
            .Select(source => CSharpSyntaxTree.ParseText(
                SourceText.From(source.Content, Encoding.UTF8),
                parseOptions,
                source.HintName,
                context.CancellationToken))
            .ToArray();

        var augmentedCompilation = compilation.AddSyntaxTrees(refitterTrees);

        RunJsonGenerator(context, compilation, augmentedCompilation, refitterTrees, parseOptions, optionsProvider);
        RunRefitGenerator(context, compilation, augmentedCompilation, parseOptions, optionsProvider);
    }

    private static void RunJsonGenerator(
        SourceProductionContext context,
        Compilation compilation,
        Compilation augmentedCompilation,
        IReadOnlyList<SyntaxTree> refitterTrees,
        CSharpParseOptions parseOptions,
        AnalyzerConfigOptionsProvider optionsProvider)
    {
        // System.Text.Json's own pass can't see the JsonSerializerContext that Refitter generates
        var contextNames = new HashSet<string>(
            refitterTrees
                .SelectMany(tree => tree.GetRoot(context.CancellationToken).DescendantNodes())
                .OfType<ClassDeclarationSyntax>()
                .Where(IsJsonSerializerContext)
                .Select(declaration => declaration.Identifier.ValueText),
            StringComparer.Ordinal);

        if (contextNames.Count == 0)
        {
            return;
        }

        var generator = LoadedGeneratorLocator.CreateJsonGenerator(compilation);
        if (generator is null)
        {
            context.ReportDiagnostic(CreateDiagnostic(CreateJsonGeneratorNotFoundDiagnostic()));
            return;
        }

        // the nested run also covers the project's own contexts, which System.Text.Json already generated
        RunGenerator(
            context,
            compilation,
            augmentedCompilation,
            new NestedGenerator(generator, "System.Text.Json", optionsProvider),
            parseOptions,
            hintName => contextNames.Any(name => hintName.StartsWith(name + ".", StringComparison.Ordinal)),
            diagnostic => diagnostic.Location.SourceTree is { } tree && !compilation.ContainsSyntaxTree(tree));
    }

    private static bool IsJsonSerializerContext(ClassDeclarationSyntax declaration) =>
        declaration.AttributeLists
            .SelectMany(list => list.Attributes)
            .Any(attribute => attribute.Name.ToString().EndsWith("JsonSerializable", StringComparison.Ordinal));

    private static void RunRefitGenerator(
        SourceProductionContext context,
        Compilation compilation,
        Compilation augmentedCompilation,
        CSharpParseOptions parseOptions,
        AnalyzerConfigOptionsProvider optionsProvider)
    {
        if (!RunsRefitGenerator(optionsProvider))
        {
            return;
        }

        var generator = LoadedGeneratorLocator.CreateRefitGenerator(compilation);
        if (generator is null)
        {
            context.ReportDiagnostic(CreateDiagnostic(CreateRefitGeneratorNotFoundDiagnostic()));
            return;
        }

        RunGenerator(
            context,
            compilation,
            augmentedCompilation,
            new NestedGenerator(generator, "Refit", new RefitGeneratorOptionsProvider(optionsProvider)),
            parseOptions,
            _ => true,
            _ => true);

        ReportRefitAnalyzerDiagnostics(context, compilation, augmentedCompilation, optionsProvider);
    }

    private static void ReportRefitAnalyzerDiagnostics(
        SourceProductionContext context,
        Compilation compilation,
        Compilation augmentedCompilation,
        AnalyzerConfigOptionsProvider optionsProvider)
    {
        // Refit's analyzer skips its generation checks (such as RF006) while its generator is disabled,
        // so report the diagnostics it only finds when the generator is enabled
        var analyzer = LoadedGeneratorLocator.CreateRefitAnalyzer(compilation);
        if (analyzer is null)
        {
            return;
        }

        try
        {
            var reported = new HashSet<(string, Location, string)>(
                GetAnalyzerDiagnostics(augmentedCompilation, analyzer, optionsProvider, context.CancellationToken)
                    .Select(GetDiagnosticKey));

            var diagnostics = GetAnalyzerDiagnostics(
                augmentedCompilation,
                analyzer,
                new RefitGeneratorOptionsProvider(optionsProvider),
                context.CancellationToken);

            foreach (var diagnostic in diagnostics.Where(d => !reported.Contains(GetDiagnosticKey(d))))
            {
                context.ReportDiagnostic(RelocateDiagnostic(compilation, diagnostic));
            }
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            context.ReportDiagnostic(CreateDiagnostic(CreateNestedGeneratorFailedDiagnostic("Refit analyzer", e)));
        }
    }

    private static ImmutableArray<Diagnostic> GetAnalyzerDiagnostics(
        Compilation compilation,
        DiagnosticAnalyzer analyzer,
        AnalyzerConfigOptionsProvider optionsProvider,
        CancellationToken cancellationToken) =>
        compilation
            .WithAnalyzers(
                ImmutableArray.Create(analyzer),
                new AnalyzerOptions(ImmutableArray<AdditionalText>.Empty, optionsProvider),
                cancellationToken)
            .GetAnalyzerDiagnosticsAsync(cancellationToken)
            .GetAwaiter()
            .GetResult();

    private static (string, Location, string) GetDiagnosticKey(Diagnostic diagnostic) =>
        (diagnostic.Id, diagnostic.Location, diagnostic.GetMessage());

    private static void RunGenerator(
        SourceProductionContext context,
        Compilation compilation,
        Compilation augmentedCompilation,
        NestedGenerator nestedGenerator,
        CSharpParseOptions parseOptions,
        Func<string, bool> includeSource,
        Func<Diagnostic, bool> includeDiagnostic)
    {
        try
        {
            var driver = CSharpGeneratorDriver.Create(
                new[] { nestedGenerator.Generator.AsSourceGenerator() },
                parseOptions: parseOptions,
                optionsProvider: nestedGenerator.OptionsProvider);

            var runResult = driver
                .RunGenerators(augmentedCompilation, context.CancellationToken)
                .GetRunResult();

            foreach (var diagnostic in runResult.Diagnostics.Where(includeDiagnostic))
            {
                context.ReportDiagnostic(RelocateDiagnostic(compilation, diagnostic));
            }

            foreach (var result in runResult.Results)
            {
                if (result.Exception is not null)
                {
                    context.ReportDiagnostic(
                        CreateDiagnostic(CreateNestedGeneratorFailedDiagnostic(nestedGenerator.Name, result.Exception)));
                }

                foreach (var source in result.GeneratedSources.Where(source => includeSource(source.HintName)))
                {
                    context.AddSource(nestedGenerator.Name + "." + source.HintName, source.SourceText);
                }
            }
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            context.ReportDiagnostic(CreateDiagnostic(CreateNestedGeneratorFailedDiagnostic(nestedGenerator.Name, e)));
        }
    }

    private static Diagnostic RelocateDiagnostic(Compilation compilation, Diagnostic diagnostic)
    {
        // diagnostics in syntax trees that only exist in the nested compilation can't be reported as-is
        var tree = diagnostic.Location.SourceTree;
        if (tree is null || compilation.ContainsSyntaxTree(tree))
        {
            return diagnostic;
        }

        var descriptor = new DiagnosticDescriptor(
            diagnostic.Id,
            diagnostic.Descriptor.Title,
            "{0}",
            diagnostic.Descriptor.Category,
            diagnostic.Severity,
            isEnabledByDefault: true);

        var lineSpan = diagnostic.Location.GetLineSpan();
        return Diagnostic.Create(
            descriptor,
            Location.None,
            $"{diagnostic.GetMessage()} ({lineSpan.Path}:{lineSpan.StartLinePosition.Line + 1})");
    }

    private static void ProcessResults(SourceProductionContext context, EquatableArray<GeneratedCode> results)
    {
        foreach (var result in results)
        {
            foreach (var diagnostic in result.Diagnostics)
            {
                context.ReportDiagnostic(CreateDiagnostic(diagnostic));
            }

            foreach (var source in result.Sources)
            {
                context.AddSource(source.HintName, source.Content);
                context.ReportDiagnostic(CreateDiagnostic(CreateGeneratedSuccessfullyDiagnostic(source.HintName)));
            }
        }
    }

    internal static EquatableArray<GeneratedCode> AssignUniqueHintNames(ImmutableArray<GeneratedCode> results)
    {
        // order by settings file so the same file keeps the same hint name between builds
        var usedHintNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        return results
            .OrderBy(result => result.SettingsFilePath, StringComparer.Ordinal)
            .Select(result => result with
            {
                Sources = result.Sources
                    .Select(source => source with { HintName = HintNames.MakeUnique(source.HintName, usedHintNames) })
                    .ToImmutableArray()
                    .AsEquatableArray()
            })
            .ToImmutableArray()
            .AsEquatableArray();
    }

    [SuppressMessage(
        "MicrosoftCodeAnalysisCorrectness",
        "RS1035:Do not use APIs banned for analyzers",
        Justification = "By design")]
    internal static GeneratedCode GenerateCode(
        AdditionalText file,
        int? refitMajorVersion = null,
        bool reflectionRegistration = false,
        bool refitGeneratorRuns = true,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var diagnostics = new List<GeneratedDiagnostic>
        {
            CreateFoundFileDiagnostic(file.Path)
        };

        try
        {
            var json = TryReadRefitterFile(file, diagnostics, cancellationToken);
            if (json is null)
            {
                return CreateFailedResult(file.Path, diagnostics);
            }

            diagnostics.Add(CreateFileContentsDiagnostic(file.Path));

            var settings = TryLoadSettingsFile(json, file.Path, diagnostics);
            if (settings is null)
            {
                return CreateFailedResult(file.Path, diagnostics);
            }

            foreach (var warning in RefitVersion.Apply(settings, refitMajorVersion, reflectionRegistration, refitGeneratorRuns))
            {
                diagnostics.Add(CreateRefitVersionDiagnostic(warning));
            }

            cancellationToken.ThrowIfCancellationRequested();

            var runner = new RefitterRunner();
            var result = runner.RunAsync(
                    settings,
                    writer: null,
                    validator: null,
                    settingsFilePath: file.Path,
                    cancellationToken: cancellationToken)
                .GetAwaiter()
                .GetResult();

            foreach (var warning in result.Warnings)
            {
                if (warning.Kind == WarningKind.DateFormatOverride)
                {
                    diagnostics.Add(CreateIsoDateFormatOverrideDiagnostic());
                }
            }

            foreach (var diagnostic in result.Diagnostics)
            {
                if (diagnostic.IsError)
                {
                    diagnostics.Add(CreateErrorDiagnostic(ConsoleOutputSanitizer.SanitizeLine(diagnostic.Message)));
                }
                else if (diagnostic.Kind == RunnerDiagnosticKind.OperationIdNotFound)
                {
                    diagnostics.Add(CreateOperationIdNotFoundDiagnostic(ConsoleOutputSanitizer.SanitizeLine(diagnostic.Message)));
                }
            }

            var sources = new List<GeneratedSource>();
            if (result.Exception is null)
            {
                var hintNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var plannedFile in result.GeneratedFiles)
                {
                    var hintName = HintNames.Create(file.Path, plannedFile.Path, hintNames);
                    sources.Add(new GeneratedSource(hintName, plannedFile.Content));
                }
            }

            return new GeneratedCode(
                file.Path,
                diagnostics.ToImmutableArray().AsEquatableArray(),
                sources.ToImmutableArray().AsEquatableArray());
        }
        catch (Exception e)
        {
            diagnostics.Add(CreateErrorDiagnostic(ConsoleOutputSanitizer.NeutralizeCommands($"Refitter failed to generate code: {e}")));

            return CreateFailedResult(file.Path, diagnostics);
        }
    }

    private static string? TryReadRefitterFile(
        AdditionalText file,
        List<GeneratedDiagnostic> diagnostics,
        CancellationToken cancellationToken)
    {
        try
        {
            var content = file.GetText(cancellationToken);
            if (content is null)
            {
                diagnostics.Add(CreateErrorDiagnostic($"Unable to read .refitter file: {file.Path}"));
                return null;
            }

            return content.ToString();
        }
        catch (Exception e)
        {
            diagnostics.Add(CreateErrorDiagnostic(ConsoleOutputSanitizer.NeutralizeCommands($"Unable to read .refitter file: {file.Path}{Environment.NewLine}{e}")));
            return null;
        }
    }

    private static RefitGeneratorSettings? TryLoadSettingsFile(
        string json,
        string settingsFilePath,
        List<GeneratedDiagnostic> diagnostics)
    {
        try
        {
            return RefitterSettingsLoader.LoadSettingsFile(json, settingsFilePath);
        }
        catch (Exception e)
        {
            diagnostics.Add(CreateErrorDiagnostic(ConsoleOutputSanitizer.NeutralizeCommands($"Unable to deserialize .refitter file: {e}")));

            return null;
        }
    }

    internal static GeneratedDiagnostic CreateNoRefitterFilesFoundDiagnostic() =>
        new(
            "REFITTER003",
            "No .refitter files found",
            "No .refitter files found. Add a `.refitter` file to your project. Refitter.SourceGenerator automatically includes `**/*.refitter` as Roslyn AdditionalFiles via its package props.",
            DiagnosticSeverity.Warning);

    internal static GeneratedDiagnostic CreateGeneratedSuccessfullyDiagnostic(string outputPath) =>
        new(
            "REFITTER001",
            RefitterDiagnosticTitle,
            $"{RefitterDiagnosticTitle} generated {outputPath} successfully",
            DiagnosticSeverity.Info);

    private static GeneratedDiagnostic CreateFoundFileDiagnostic(string path) =>
        new(
            "REFITTER004",
            RefitterDiagnosticTitle,
            $"Found .refitter File: {path}",
            DiagnosticSeverity.Info);

    private static GeneratedDiagnostic CreateFileContentsDiagnostic(string path) =>
        new(
            "REFITTER005",
            "Refitter Settings File",
            $"Using .refitter settings file: {path}",
            DiagnosticSeverity.Info);

    private static GeneratedDiagnostic CreateIsoDateFormatOverrideDiagnostic() =>
        new(
            "REFITTER002",
            "Warning",
            "'codeGeneratorSettings.dateFormat' will be ignored due to 'useIsoDateFormat' set to true",
            DiagnosticSeverity.Warning);

    private static bool RunsRefitGenerator(AnalyzerConfigOptionsProvider optionsProvider) =>
        optionsProvider.GlobalOptions.TryGetValue("build_property.RefitterRunsRefitGenerator", out var value) &&
        string.Equals(value, "true", StringComparison.OrdinalIgnoreCase);

    private const string GeneratedRegistrationReason =
        "With Refit 17 or newer, the generated dependency injection code registers the clients with AddRefitGeneratedClient.";

    private const string ReflectionRegistrationAlternative =
        "or reference Refit.HttpClientFactory.Reflection and leave 'dependencyInjectionSettings.useGeneratedRefitClient' false to register them with AddRefitClient";

    private static GeneratedDiagnostic CreateRefitVersionDiagnostic(RefitVersionWarning warning) =>
        warning switch
        {
            RefitVersionWarning.RefitGeneratorNotRun => new(
                "REFITTER009",
                "Refit 17 generated clients need the Refit source generator",
                $"{GeneratedRegistrationReason} Refitter doesn't run the Refit source generator over its output, so resolving the registered clients will fail at runtime. Remove DisableRefitSourceGenerator, import Refitter.SourceGenerator.targets when referencing the generator as a project, {ReflectionRegistrationAlternative}.",
                DiagnosticSeverity.Warning),
            RefitVersionWarning.MultipartFormObject => new(
                "REFITTER010",
                "Multipart form objects need the Refit reflection request builder",
                $"{GeneratedRegistrationReason} 'useMultipartFormObject' relies on [FormObject] flattening, which only Refit's reflection request builder supports. Reference Refit.HttpClientFactory.Reflection and leave 'dependencyInjectionSettings.useGeneratedRefitClient' false to register them with AddRefitClient.",
                DiagnosticSeverity.Warning),
            _ => new(
                "REFITTER011",
                "Refit 17 generated clients need a JsonSerializerContext",
                $"{GeneratedRegistrationReason} Without JSON type metadata, Refit 17 fails to serialize request and response bodies at runtime. Set 'generateJsonSerializerContext' (and 'generateContracts') to true and pass the generated context in the settings argument of the generated registration method: RefitSettings.ForJsonContext(<context>.Default) on .NET 10 or newer, or new RefitSettings {{ ContentSerializer = new SystemTextJsonContentSerializer(new JsonSerializerOptions {{ TypeInfoResolver = <context>.Default }}) }} on .NET Framework. Suppress this warning if you pass your own JsonSerializerContext, {ReflectionRegistrationAlternative}.",
                DiagnosticSeverity.Warning),
        };

    private static GeneratedDiagnostic CreateRefitGeneratorNotFoundDiagnostic() =>
        new(
            "REFITTER006",
            "Refit source generator not found",
            "Refitter could not find the Refit source generator, so no Refit implementations were generated. Add a direct PackageReference to Refit to the project.",
            DiagnosticSeverity.Warning);

    private static GeneratedDiagnostic CreateNestedGeneratorFailedDiagnostic(string generatorName, Exception exception) =>
        new(
            "REFITTER007",
            "Source generator failed",
            $"The {generatorName} source generator failed when run by Refitter: {exception}",
            DiagnosticSeverity.Error);

    private static GeneratedDiagnostic CreateJsonGeneratorNotFoundDiagnostic() =>
        new(
            "REFITTER008",
            "System.Text.Json source generator not found",
            "Refitter could not find the System.Text.Json source generator, so the generated JsonSerializerContext was not implemented. Target .NET 6 or later, or add a PackageReference to System.Text.Json.",
            DiagnosticSeverity.Warning);

    private static GeneratedDiagnostic CreateOperationIdNotFoundDiagnostic(string message) =>
        new(
            "REFITTER012",
            "Operation ID not found",
            message,
            DiagnosticSeverity.Warning);

    private static GeneratedDiagnostic CreateErrorDiagnostic(string message) =>
        new(
            "REFITTER000",
            "Error",
            message,
            DiagnosticSeverity.Error);

    private static Diagnostic CreateDiagnostic(GeneratedDiagnostic diagnostic) =>
        Diagnostic.Create(
            new DiagnosticDescriptor(
                diagnostic.Id,
                diagnostic.Title,
                diagnostic.Message,
                Category,
                diagnostic.Severity,
                diagnostic.EnabledByDefault),
            Location.None);

    private static GeneratedCode CreateFailedResult(string settingsFilePath, List<GeneratedDiagnostic> diagnostics) =>
        new(
            settingsFilePath,
            diagnostics.ToImmutableArray().AsEquatableArray(),
            ImmutableArray<GeneratedSource>.Empty.AsEquatableArray());

    internal readonly record struct GeneratedCode(
        string SettingsFilePath,
        EquatableArray<GeneratedDiagnostic> Diagnostics,
        EquatableArray<GeneratedSource> Sources);

    internal readonly record struct GeneratedSource(string HintName, string Content);

    private readonly record struct NestedGenerator(
        IIncrementalGenerator Generator,
        string Name,
        AnalyzerConfigOptionsProvider OptionsProvider);

    [SuppressMessage(
        "Major Code Smell",
        "S1206:Equals(object) and GetHashCode() should be overridden in pairs",
        Justification = "readonly record struct synthesizes the paired Equals overloads; only the hash code is customized to keep ordinal semantics explicit.")]
    internal readonly record struct GeneratedDiagnostic : IEquatable<GeneratedDiagnostic>
    {
        public GeneratedDiagnostic(
            string id,
            string title,
            string message,
            DiagnosticSeverity severity,
            bool enabledByDefault = true)
        {
            Id = id;
            Title = title;
            Message = message;
            Severity = severity;
            EnabledByDefault = enabledByDefault;
        }

        public string Id { get; }

        public string Title { get; }

        public string Message { get; }

        public DiagnosticSeverity Severity { get; }

        public bool EnabledByDefault { get; }

        public override int GetHashCode()
        {
            HashCode hashCode = default;
            hashCode.Add(Id, StringComparer.Ordinal);
            hashCode.Add(Title, StringComparer.Ordinal);
            hashCode.Add(Message, StringComparer.Ordinal);
            hashCode.Add((int)Severity);
            hashCode.Add(EnabledByDefault);
            return hashCode.ToHashCode();
        }
    }
}
