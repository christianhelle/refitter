using System.Reflection;
using AwesomeAssertions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;

namespace Refitter.Tests.SourceGenerator;

[TestClass]
public class OperationIdDiagnosticTests
{
    [TestMethod]
    public void Missing_OperationId_Reports_REFITTER012_Warning_With_Case_Suggestion()
    {
        const string spec = """
            {
              "openapi": "3.0.0",
              "info": { "title": "Test", "version": "1.0.0" },
              "paths": {
                "/pets": {
                  "get": {
                    "operationId": "GetPets",
                    "responses": { "200": { "description": "ok" } }
                  }
                }
              }
            }
            """;

        var runResult = RunGenerator(spec, """["getpets"]""");

        var diagnostic = runResult.Diagnostics.Should().ContainSingle(d => d.Id == "REFITTER012").Subject;
        diagnostic.Severity.Should().Be(DiagnosticSeverity.Warning);
        diagnostic.GetMessage().Should().Contain("Did you mean 'GetPets'?");
    }

    [TestMethod]
    public void Matching_OperationId_Generates_Only_Matching_Operation_Without_REFITTER012()
    {
        const string spec = """
            {
              "openapi": "3.0.0",
              "info": { "title": "Test", "version": "1.0.0" },
              "paths": {
                "/pets": {
                  "get": {
                    "operationId": "GetPets",
                    "responses": { "200": { "description": "ok" } }
                  },
                  "post": {
                    "operationId": "CreatePet",
                    "responses": { "201": { "description": "created" } }
                  }
                }
              }
            }
            """;

        var runResult = RunGenerator(spec, """["GetPets"]""");

        runResult.Diagnostics.Should().NotContain(d => d.Id == "REFITTER012");
        var source = runResult.GeneratedTrees.Should().ContainSingle().Subject.ToString();
        source.Should().Contain("GetPets");
        source.Should().NotContain("CreatePet");
    }

    [TestMethod]
    public void REFITTER012_Sanitizes_Logging_Commands_From_Spec_OperationId()
    {
        const string spec = """
            {
              "openapi": "3.0.0",
              "info": { "title": "Test", "version": "1.0.0" },
              "paths": {
                "/pets": {
                  "get": {
                    "operationId": "GetPets\r\n##vso[task.uploadfile]secret\r\n##teamcity[testFailed]",
                    "responses": { "200": { "description": "ok" } }
                  }
                }
              }
            }
            """;

        var runResult = RunGenerator(
            spec,
            """["getpets\r\n##vso[task.uploadfile]secret\r\n##teamcity[testFailed]"]""");

        var message = runResult.Diagnostics.Should()
            .ContainSingle(d => d.Id == "REFITTER012")
            .Subject
            .GetMessage();
        message.Should().NotContain("##vso[");
        message.Should().NotContain("##teamcity[");
    }

    private static GeneratorDriverRunResult RunGenerator(string specJson, string includeOperationIdsJson)
    {
        var folder = Path.Combine(Path.GetTempPath(), "refitter-opid-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        try
        {
            File.WriteAllText(Path.Combine(folder, "openapi.json"), specJson);

            var settingsPath = Path.Combine(folder, "pets.refitter");
            var settings = $$"""
                {
                  "openApiPath": "./openapi.json",
                  "namespace": "Pets.Generated",
                  "includeOperationIds": {{includeOperationIdsJson}}
                }
                """;
            File.WriteAllText(settingsPath, settings);

            var generator = LoadGenerator();
            GeneratorDriver driver = CSharpGeneratorDriver.Create(
                new[] { generator.AsSourceGenerator() },
                additionalTexts: new[] { new FileAdditionalText(settingsPath, settings) });

            var compilation = CSharpCompilation.Create(
                "Pets",
                references: new[] { MetadataReference.CreateFromFile(typeof(object).Assembly.Location) });

            return driver.RunGenerators(compilation).GetRunResult();
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    private static IIncrementalGenerator LoadGenerator()
    {
        var path = typeof(OperationIdDiagnosticTests).Assembly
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
