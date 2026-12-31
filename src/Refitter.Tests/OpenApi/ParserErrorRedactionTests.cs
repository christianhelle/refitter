using AwesomeAssertions;
using Refitter.Core;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests.OpenApi;

/// <summary>
/// GHSA-m76c-7x44-j336: parser exceptions include values read from referenced local schema files, so
/// they must not be forwarded verbatim to CLI diagnostics or telemetry.
/// </summary>
[TestClass]
public class ParserErrorRedactionTests
{
    private const string SecretValue = "REFITTER_LOCAL_SCHEMA_CANARY_7f3b";

    private static async Task<(string Root, string Schema)> CreateSpecAsync(string minimum)
    {
        var folder = TestDirectory.CreateFolder();
        var root = Path.Combine(folder, "root.json");
        var schema = Path.Combine(folder, "schema.json");
        await File.WriteAllTextAsync(
            root,
            """
            {
              "openapi": "3.0.3",
              "info": { "title": "ParserError", "version": "1.0.0" },
              "paths": {
                "/probe": {
                  "get": {
                    "operationId": "Probe",
                    "responses": {
                      "200": {
                        "description": "ok",
                        "content": {
                          "application/json": {
                            "schema": { "$ref": "./schema.json#/components/schemas/Payload" }
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
            """);
        await File.WriteAllTextAsync(
            schema,
            $$"""
            {
              "components": {
                "schemas": {
                  "Payload": {
                    "type": "object",
                    "properties": {
                      "age": { "type": "integer", "minimum": {{minimum}} }
                    }
                  }
                }
              }
            }
            """);
        return (root, schema);
    }

    [TestMethod]
    public async Task Parser_Exception_Does_Not_Contain_Referenced_Schema_Value()
    {
        var (root, _) = await CreateSpecAsync($"\"{SecretValue}\"");

        Func<Task> act = () => RefitGenerator.CreateAsync(new RefitGeneratorSettings { OpenApiPath = root });

        var exception = (await act.Should().ThrowAsync<InvalidOperationException>()).Which;
        exception.ToString().Should().NotContain(SecretValue);
        Analytics.RedactForTelemetry(exception).ToString().Should().NotContain(SecretValue);
    }

    [TestMethod]
    public async Task Numeric_Minimum_Control_Still_Loads()
    {
        var (root, _) = await CreateSpecAsync("0");

        var generator = await RefitGenerator.CreateAsync(new RefitGeneratorSettings { OpenApiPath = root });

        generator.Generate().Should().Contain("Probe");
    }

    [TestMethod]
    [DoNotParallelize]
    public async Task Simple_Reporter_Does_Not_Contain_Referenced_Schema_Value()
    {
        var (root, _) = await CreateSpecAsync($"\"{SecretValue}\"");
        var workspace = TestDirectory.CreateFolder();

        var originalOut = Console.Out;
        var capture = new StringWriter();
        try
        {
            var settings = new RefitGeneratorSettings { OpenApiPath = root, Namespace = "TestNamespace" };
            var cliSettings = new Settings
            {
                OpenApiPath = root,
                OutputPath = Path.Combine(workspace, "Output.cs"),
                NoLogging = true,
                NoBanner = true,
                SimpleOutput = true,
            };

            Console.SetOut(capture);
            var exitCode = await GenerationOrchestrator.RunAsync(
                settings,
                cliSettings,
                new SimpleGenerationReporter(),
                default);
            Console.SetOut(originalOut);

            exitCode.Should().NotBe(0);
            capture.ToString().Should().Contain("Failed to load OpenAPI document");
            capture.ToString().Should().NotContain(SecretValue);
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }
}
