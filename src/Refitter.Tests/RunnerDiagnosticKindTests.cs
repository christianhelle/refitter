using AwesomeAssertions;
using Refitter.Core;

namespace Refitter.Tests;

[TestClass]
public class RunnerDiagnosticKindTests
{
    private const string SinglePetSpec = """
        {
          "openapi": "3.0.0",
          "info": { "title": "Test API", "version": "1.0.0" },
          "paths": {
            "/pets": { "get": { "operationId": "GetPets", "responses": { "200": { "description": "ok" } } } }
          }
        }
        """;

    [TestMethod]
    public async Task RunAsync_Reports_All_Paths_Filtered_Kind()
    {
        var result = await RunWithSpecAsync(
            SinglePetSpec,
            settings => settings.IncludePathMatches = ["^/nothing$"]);

        result.Diagnostics.Should().ContainSingle(d => d.Kind == RunnerDiagnosticKind.AllPathsFiltered);
    }

    [TestMethod]
    public async Task RunAsync_Does_Not_Report_OperationIdNotFound_When_All_Match()
    {
        var result = await RunWithSpecAsync(
            SinglePetSpec,
            settings => settings.IncludeOperationIds = ["GetPets"]);

        result.Diagnostics.Should().NotContain(d => d.Kind == RunnerDiagnosticKind.OperationIdNotFound);
    }

    [TestMethod]
    public async Task RunAsync_Reports_OperationIdNotFound_Without_Suggestion_When_Missing()
    {
        var result = await RunWithSpecAsync(
            SinglePetSpec,
            settings => settings.IncludeOperationIds = ["NonExistent"]);

        var diagnostic = result.Diagnostics.Should()
            .ContainSingle(d => d.Kind == RunnerDiagnosticKind.OperationIdNotFound)
            .Subject;
        diagnostic.IsError.Should().BeFalse();
        diagnostic.Message.Should().Contain("NonExistent");
        diagnostic.Message.Should().NotContain("Did you mean");
    }

    [TestMethod]
    [DataRow("getpets")]
    [DataRow(" GetPets ")]
    public async Task RunAsync_Reports_OperationIdNotFound_With_Single_Suggestion(string requestedId)
    {
        var result = await RunWithSpecAsync(
            SinglePetSpec,
            settings => settings.IncludeOperationIds = [requestedId]);

        var diagnostic = result.Diagnostics.Should()
            .ContainSingle(d => d.Kind == RunnerDiagnosticKind.OperationIdNotFound)
            .Subject;
        diagnostic.IsError.Should().BeFalse();
        diagnostic.Message.Should().Contain("Did you mean 'GetPets'?");
    }

    [TestMethod]
    public async Task RunAsync_Reports_OperationIdNotFound_With_Multiple_CaseInsensitive_Suggestions()
    {
        const string spec = """
            {
              "openapi": "3.0.0",
              "info": { "title": "Test API", "version": "1.0.0" },
              "paths": {
                "/pets": { "get": { "operationId": "GetPets", "responses": { "200": { "description": "ok" } } } },
                "/pets/alt": { "get": { "operationId": "getPets", "responses": { "200": { "description": "ok" } } } }
              }
            }
            """;

        var result = await RunWithSpecAsync(
            spec,
            settings => settings.IncludeOperationIds = ["GETPETS"]);

        var diagnostic = result.Diagnostics.Should()
            .ContainSingle(d => d.Kind == RunnerDiagnosticKind.OperationIdNotFound)
            .Subject;
        diagnostic.IsError.Should().BeFalse();
        diagnostic.Message.Should().Contain("'GetPets'");
        diagnostic.Message.Should().Contain("'getPets'");
    }

    [TestMethod]
    public async Task RunAsync_Deduplicates_Duplicate_Missing_OperationIds()
    {
        var result = await RunWithSpecAsync(
            SinglePetSpec,
            settings => settings.IncludeOperationIds = ["Missing", "Missing"]);

        result.Diagnostics
            .Where(d => d.Kind == RunnerDiagnosticKind.OperationIdNotFound)
            .Should().ContainSingle(d => d.Message.Contains("Operation ID 'Missing'"));
    }

    [TestMethod]
    public async Task RunAsync_Normalizes_Empty_And_Null_OperationIds_Into_Single_Warning()
    {
        var result = await RunWithSpecAsync(
            SinglePetSpec,
            settings => settings.IncludeOperationIds = ["", null!]);

        result.Diagnostics
            .Where(d => d.Kind == RunnerDiagnosticKind.OperationIdNotFound)
            .Should().ContainSingle(d => d.Message.Contains("Operation ID ''"));
    }

    [TestMethod]
    public async Task RunAsync_Reports_Excluded_By_Tags_When_OperationId_Exists_In_Document()
    {
        const string spec = """
            {
              "openapi": "3.0.0",
              "info": { "title": "Test API", "version": "1.0.0" },
              "paths": {
                "/pets": {
                  "get": {
                    "tags": ["Pets"],
                    "operationId": "GetPets",
                    "responses": { "200": { "description": "ok" } }
                  }
                },
                "/orders": {
                  "get": {
                    "tags": ["Orders"],
                    "operationId": "GetOrders",
                    "responses": { "200": { "description": "ok" } }
                  }
                }
              }
            }
            """;

        var result = await RunWithSpecAsync(
            spec,
            settings =>
            {
                settings.IncludeTags = ["Pets"];
                settings.IncludeOperationIds = ["GetPets", "GetOrders"];
            });

        var diagnostic = result.Diagnostics.Should()
            .ContainSingle(d => d.Kind == RunnerDiagnosticKind.OperationIdNotFound)
            .Subject;
        diagnostic.Message.Should().Contain(
            "Operation ID 'GetOrders' exists in the OpenAPI document, " +
            "but was excluded by includeTags or includePathMatches.");
        diagnostic.Message.Should().NotContain("Did you mean");
    }

    [TestMethod]
    public async Task RunAsync_Does_Not_Report_AllPathsFiltered_When_OperationId_Removes_Remaining_Paths()
    {
        var result = await RunWithSpecAsync(
            SinglePetSpec,
            settings =>
            {
                settings.IncludePathMatches = ["^/pets$"];
                settings.IncludeOperationIds = ["Missing"];
            });

        result.Diagnostics.Should().ContainSingle(d => d.Kind == RunnerDiagnosticKind.OperationIdNotFound);
        result.Diagnostics.Should().NotContain(d => d.Kind == RunnerDiagnosticKind.AllPathsFiltered);
    }

    [TestMethod]
    public async Task RunAsync_Partially_Matching_OperationIds_Generates_Match_And_Warns_On_Missing()
    {
        var result = await RunWithSpecAsync(
            SinglePetSpec,
            settings => settings.IncludeOperationIds = ["GetPets", "Missing"]);

        result.GeneratedFiles.Should().ContainSingle()
            .Which.Content.Should().Contain("GetPets");
        result.Diagnostics.Should()
            .ContainSingle(d => d.Kind == RunnerDiagnosticKind.OperationIdNotFound)
            .Which.Message.Should().Contain("Operation ID 'Missing'");
    }

    private static async Task<RunResult> RunWithSpecAsync(
        string specJson,
        Action<RefitGeneratorSettings> configure)
    {
        var directory = Path.Combine(
            AppContext.BaseDirectory,
            nameof(RunnerDiagnosticKindTests),
            Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            var specPath = Path.Combine(directory, "spec.json");
            await File.WriteAllTextAsync(specPath, specJson);
            var settings = new RefitGeneratorSettings { OpenApiPath = specPath };
            configure(settings);
            return await new RefitterRunner().RunAsync(settings, writer: null, validator: null);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }
}
