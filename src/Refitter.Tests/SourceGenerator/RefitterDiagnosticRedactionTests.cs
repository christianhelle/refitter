using System.Collections.Immutable;
using System.Reflection;
using AwesomeAssertions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;

namespace Refitter.Tests.SourceGenerator;

/// <summary>
/// Regression coverage for GHSA-f923-x5xc-x64x: the informational diagnostic for a .refitter file must not
/// echo its contents, which can include a credential-bearing OpenApiPath.
/// </summary>
[TestClass]
public class RefitterDiagnosticRedactionTests
{
    private const string Canary = "DiagnosticCredentialCanary";

    [TestMethod]
    public void File_Contents_Diagnostic_Does_Not_Contain_The_Settings()
    {
        var diagnostics = RunGenerator(Canary);

        var diagnostic = diagnostics.Should().ContainSingle(d => d.Id == "REFITTER005").Subject;
        diagnostic.GetMessage().Should().NotContain(Canary);
        diagnostic.GetMessage().Should().NotContain("openApiPath");
        diagnostic.GetMessage().Should().Contain(".refitter");
    }

    [TestMethod]
    public void File_Contents_Diagnostic_Does_Not_Contain_A_Queryless_Settings_Url()
    {
        var diagnostics = RunGenerator(signature: null);

        var diagnostic = diagnostics.Should().ContainSingle(d => d.Id == "REFITTER005").Subject;
        diagnostic.GetMessage().Should().NotContain("openApiPath");
    }

    private static ImmutableArray<Diagnostic> RunGenerator(string? signature)
    {
        var folder = Path.Combine(Path.GetTempPath(), "refitter-diagnostic-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);

        var specPath = Path.Combine(folder, "openapi.json");
        File.WriteAllText(
            specPath,
            "{\"openapi\":\"3.0.0\",\"info\":{\"title\":\"t\",\"version\":\"1\"},\"paths\":{}}");

        var query = signature is null ? "" : "?X-Amz-Signature=" + signature;
        var settingsPath = Path.Combine(folder, "probe.refitter");
        var settings =
            $"{{\"openApiPath\":\"{new Uri(specPath).AbsoluteUri}{query}\",\"namespace\":\"Probe.Generated\"}}";
        File.WriteAllText(settingsPath, settings);

        var generator = LoadGenerator();
        GeneratorDriver driver = CSharpGeneratorDriver.Create(
            new[] { generator.AsSourceGenerator() },
            additionalTexts: new[] { new FileAdditionalText(settingsPath, settings) });

        var compilation = CSharpCompilation.Create(
            "Probe",
            references: new[] { MetadataReference.CreateFromFile(typeof(object).Assembly.Location) });

        driver = driver.RunGenerators(compilation);
        return driver.GetRunResult().Diagnostics;
    }

    private static IIncrementalGenerator LoadGenerator()
    {
        var path = typeof(RefitterDiagnosticRedactionTests).Assembly
            .GetCustomAttributes<AssemblyMetadataAttribute>()
            .Single(attribute => attribute.Key == "RefitterSourceGeneratorAssembly")
            .Value!;

        var type = Assembly.LoadFrom(path)
            .GetTypes()
            .Single(candidate =>
                !candidate.IsAbstract &&
                candidate.Name.EndsWith("RefitterSourceGenerator", StringComparison.Ordinal) &&
                typeof(IIncrementalGenerator).IsAssignableFrom(candidate));

        return (IIncrementalGenerator)Activator.CreateInstance(type)!;
    }

    private sealed class FileAdditionalText(string path, string content) : AdditionalText
    {
        public override string Path { get; } = path;

        public override SourceText GetText(CancellationToken cancellationToken = default) =>
            SourceText.From(content);
    }
}
