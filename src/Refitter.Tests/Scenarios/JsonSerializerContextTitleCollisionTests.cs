using AwesomeAssertions;
using Refitter.Core;
using Refitter.Tests.Build;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests.Scenarios;

[TestClass]
public class JsonSerializerContextTitleCollisionTests
{
    private const string OpenApiSpec = """
        {
          "openapi": "3.0.3",
          "info": { "title": "Leak", "version": "1.0.0" },
          "paths": {
            "/submit": {
              "post": {
                "operationId": "Submit",
                "requestBody": {
                  "required": true,
                  "content": {
                    "application/json": {
                      "schema": { "$ref": "#/components/schemas/Envelope" }
                    }
                  }
                },
                "responses": { "204": { "description": "No content" } }
              }
            }
          },
          "components": {
            "schemas": {
              "Envelope": {
                "type": "object",
                "properties": { "data": { "type": "object" } }
              }
            }
          }
        }
        """;

    private const string ConsumerPartialContext = """
        using System.Text.Json.Serialization;

        namespace GeneratedCode
        {
            [JsonSerializable(typeof(ConsumerSecret))]
            internal partial class LeakSerializerContext : JsonSerializerContext { }

            internal sealed class ConsumerSecret
            {
                public string ApiKey { get; set; } = string.Empty;
            }
        }
        """;

    [TestMethod]
    public async Task Generated_Context_Does_Not_Declare_Title_Named_Partial_Context()
    {
        var generatedCode = await GenerateCode();

        generatedCode.Should().Contain("internal static class LeakSerializerContext");
        generatedCode.Should().Contain("internal partial class RefitterGeneratedJsonSerializerContext_");
        generatedCode.Should().NotContain("internal partial class LeakSerializerContext");
    }

    [TestCategory("Integration")]
    [TestMethod]
    public async Task Consumer_Partial_Context_With_Title_Name_Fails_To_Compile()
    {
        var generatedCode = await GenerateCode();

        Action build = () => BuildHelper.BuildCSharp(generatedCode, ConsumerPartialContext);

        build.Should().Throw<BuildFailedException>();
    }

    private static async Task<string> GenerateCode()
    {
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerJsonFile(OpenApiSpec);
        try
        {
            var settings = new RefitGeneratorSettings
            {
                OpenApiPath = swaggerFile,
                Namespace = "GeneratedCode",
                ContractsNamespace = "GeneratedCode",
                GenerateContracts = true,
                GenerateJsonSerializerContext = true,
                Naming = new NamingSettings
                {
                    UseOpenApiTitle = true
                }
            };

            var generator = await RefitGenerator.CreateAsync(settings);
            return generator.Generate();
        }
        finally
        {
            if (File.Exists(swaggerFile))
            {
                File.Delete(swaggerFile);
            }

            var directory = Path.GetDirectoryName(swaggerFile);
            if (directory != null && Directory.Exists(directory))
            {
                Directory.Delete(directory, true);
            }
        }
    }
}
