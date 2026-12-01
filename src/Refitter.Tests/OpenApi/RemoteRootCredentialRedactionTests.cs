using AwesomeAssertions;
using Refitter.Core;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests.OpenApi;

/// <summary>
/// Regression tests for GHSA-jv35-h3j3-x255: a blocked nested reference must not echo the
/// credentials of the root document URL.
/// </summary>
[TestClass]
[DoNotParallelize]
public class RemoteRootCredentialRedactionTests
{
    private const string User = "probe-user";
    private const string Password = "RefitterRootCredentialCanary";

    private const string Spec =
        """
        {
          "openapi": "3.0.3",
          "info": { "title": "CredentialDisclosureProbe", "version": "1.0" },
          "paths": {
            "/probe": {
              "get": {
                "responses": {
                  "200": {
                    "description": "ok",
                    "content": {
                      "application/json": {
                        "schema": { "$ref": "http://blocked-user:BlockedRefCanary@127.0.0.1:1/blocked.json#/components/schemas/Payload" }
                      }
                    }
                  }
                }
              }
            }
          }
        }
        """;

    private static string WithCredentials(string url) =>
        url.Replace("http://", $"http://{User}:{Password}@", StringComparison.Ordinal);

    [TestMethod]
    public async Task Blocked_Reference_Error_Does_Not_Contain_Root_Credentials()
    {
        await using var server = new LocalHttpServer(Spec);

        Func<Task> act = () => OpenApiDocumentFactory.CreateAsync(WithCredentials(server.Url), allowRemoteReferences: false);

        var exception = (await act.Should().ThrowAsync<ReferenceResolutionException>()).Which;
        exception.Message.Should().Contain("was blocked");
        exception.ToString().Should().NotContain(Password).And.NotContain(User);
        exception.ToString().Should().NotContain("BlockedRefCanary").And.NotContain("blocked-user");
    }

    [TestMethod]
    public async Task Simple_Cli_Output_Does_Not_Contain_Root_Credentials()
    {
        await using var server = new LocalHttpServer(Spec);
        var url = WithCredentials(server.Url);
        var workspace = Path.Combine(AppContext.BaseDirectory, nameof(RemoteRootCredentialRedactionTests), Guid.NewGuid().ToString("N"));

        var originalOut = Console.Out;
        var capture = new StringWriter();
        try
        {
            Directory.CreateDirectory(workspace);
            var settings = new RefitGeneratorSettings { OpenApiPath = url, Namespace = "TestNamespace" };
            var cliSettings = new Settings
            {
                OpenApiPath = url,
                OutputPath = Path.Combine(workspace, "Output.cs"),
                NoLogging = true,
                NoBanner = true,
                SimpleOutput = true,
            };

            Console.SetOut(capture);
            var exitCode = await GenerationOrchestrator.RunAsync(settings, cliSettings, new SimpleGenerationReporter(), default);
            Console.SetOut(originalOut);

            var output = capture.ToString();
            exitCode.Should().NotBe(0);
            output.Should().Contain("was blocked");
            output.Should().NotContain(Password).And.NotContain(User);
        }
        finally
        {
            Console.SetOut(originalOut);
            if (Directory.Exists(workspace))
                Directory.Delete(workspace, recursive: true);
        }
    }

    [TestMethod]
    public async Task Failed_Download_Error_Does_Not_Contain_Root_Credentials()
    {
        await using var server = new LocalHttpServer("not found", "text/plain", 404, "Not Found");

        Func<Task> act = () => OpenApiDocumentFactory.CreateAsync(WithCredentials(server.Url), allowRemoteReferences: false);

        var exception = (await act.Should().ThrowAsync<InvalidOperationException>()).Which;
        exception.Message.Should().Contain("Failed to download");
        exception.Message.Should().NotContain(Password).And.NotContain(User);
    }

    [TestMethod]
    public void Telemetry_Settings_Do_Not_Contain_Root_Credentials()
    {
        var json = Analytics.SerializeSettings(new Settings { OpenApiPath = WithCredentials("http://127.0.0.1/openapi") });

        json.Should().Contain("127.0.0.1/openapi");
        json.Should().NotContain(Password).And.NotContain(User);
    }

    [TestMethod]
    public void Telemetry_Exception_Does_Not_Contain_Inner_Credentials()
    {
        var inner = new HttpRequestException("Request to " + WithCredentials("http://127.0.0.1/openapi") + " failed");
        var exception = new InvalidOperationException("Failed to download", inner);

        var reported = Analytics.RedactForTelemetry(exception);

        reported.ToString().Should().Contain("127.0.0.1/openapi").And.Contain("Failed to download");
        reported.ToString().Should().NotContain(Password).And.NotContain(User);
    }

    [TestMethod]
    public void Telemetry_Exception_Without_Credentials_Is_Reported_Unchanged()
    {
        var exception = new InvalidOperationException("Failed to download http://127.0.0.1/openapi");

        Analytics.RedactForTelemetry(exception).Should().BeSameAs(exception);
    }

    [TestMethod]
    public void Telemetry_Settings_Withheld_After_Redaction_Timeout_Are_Reported_As_Placeholder()
    {
        var properties = Analytics.SettingsProperties(UriCredentialRedactor.TimedOutMessage);

        properties.Should().ContainKey("settings").WhoseValue.Should().Be(UriCredentialRedactor.TimedOutMessage);
    }

    [TestMethod]
    public void Telemetry_Settings_Are_Reported_As_Properties()
    {
        var properties = Analytics.SettingsProperties(Analytics.SerializeSettings(new Settings { OpenApiPath = "openapi.json" }));

        properties.Should().ContainKey("openApiPath");
    }
}
