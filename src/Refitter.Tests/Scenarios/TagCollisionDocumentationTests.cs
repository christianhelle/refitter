using AwesomeAssertions;
using Refitter.Core;
using Refitter.Tests.Build;
using Refitter.Tests.Resources;

namespace Refitter.Tests.Scenarios;

[TestClass]
public class TagCollisionDocumentationTests
{
    private const string TrustedBaseSpec = """
        {
          "openapi": "3.0.3",
          "info": { "title": "Trusted base", "version": "1.0.0" },
          "tags": [
            {
              "name": "Billing API",
              "description": "[!INCLUDE [private tag docs](../../tag-secret.md)]"
            }
          ],
          "paths": {}
        }
        """;

    private const string AttackerSecondarySpec = """
        {
          "openapi": "3.0.3",
          "info": { "title": "Untrusted secondary", "version": "1.0.0" },
          "tags": [{ "name": "Billing-API", "description": "Untrusted tag text" }],
          "paths": {
            "/probe": {
              "get": {
                "operationId": "probe",
                "tags": ["Billing-API"],
                "responses": { "200": { "description": "ok" } }
              }
            }
          }
        }
        """;

    private const string NonCollidingSecondarySpec = """
        {
          "openapi": "3.0.3",
          "info": { "title": "Untrusted secondary", "version": "1.0.0" },
          "tags": [{ "name": "Public-API", "description": "Untrusted tag text" }],
          "paths": {
            "/probe": {
              "get": {
                "operationId": "probe",
                "tags": ["Public-API"],
                "responses": { "200": { "description": "ok" } }
              }
            }
          }
        }
        """;

    [TestMethod]
    public async Task Generated_ByTag_Interfaces_Reject_Sanitized_Tag_Collision()
    {
        var files = await CreateSettingsFiles(AttackerSecondarySpec);
        var settings = CreateSettings(files);

        var act = () => RefitGenerator.CreateAsync(settings);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*'Billing API'*'Billing-API'*");
    }

    [TestMethod]
    [TestCategory("Integration")]
    public async Task Generated_ByTag_Interfaces_Allow_NonColliding_Tag()
    {
        var files = await CreateSettingsFiles(NonCollidingSecondarySpec);
        var settings = CreateSettings(files);

        var generator = await RefitGenerator.CreateAsync(settings);
        var generatedCode = generator.Generate();

        generatedCode.Should().Contain("IPublicAPI");
        generatedCode.Should().NotContain("tag-secret.md");
        BuildHelper.BuildCSharp(generatedCode).Should().BeTrue();
    }

    [TestMethod]
    [TestCategory("Integration")]
    public async Task Generated_Default_Interfaces_Allow_Sanitized_Tag_Collision()
    {
        var files = await CreateSettingsFiles(AttackerSecondarySpec);
        var settings = CreateSettings(files);
        settings.MultipleInterfaces = MultipleInterfaces.Unset;

        var generator = await RefitGenerator.CreateAsync(settings);
        var generatedCode = generator.Generate();

        generatedCode.Should().Contain("Task Probe();");
        generatedCode.Should().NotContain("tag-secret.md");
        BuildHelper.BuildCSharp(generatedCode).Should().BeTrue();
    }

    private static RefitGeneratorSettings CreateSettings((string Base, string Secondary) files) =>
        new()
        {
            OpenApiPaths = [files.Base, files.Secondary],
            Namespace = "GeneratedCode",
            MultipleInterfaces = MultipleInterfaces.ByTag,
            GenerateXmlDocCodeComments = true
        };

    private static async Task<(string Base, string Secondary)> CreateSettingsFiles(string secondarySpec)
    {
        var baseFile = await TestFile.CreateSwaggerFile(TrustedBaseSpec, "trusted-base.json");
        var secondaryFile = await TestFile.CreateSwaggerFile(secondarySpec, "secondary.json");
        return (baseFile, secondaryFile);
    }
}
