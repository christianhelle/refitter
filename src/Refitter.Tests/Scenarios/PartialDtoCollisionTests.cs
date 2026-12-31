using AwesomeAssertions;
using Refitter.Core;
using Refitter.Tests.Build;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests.Scenarios;

[TestClass]
public class PartialDtoCollisionTests
{
    private const string OpenApiSpec = """
        {
          "openapi": "3.0.3",
          "info": { "title": "PartialDtoProbe", "version": "1.0.0" },
          "paths": {
            "/submit": {
              "post": {
                "operationId": "submit",
                "requestBody": {
                  "required": true,
                  "content": {
                    "application/json": {
                      "schema": { "$ref": "#/components/schemas/PatientEnvelope" }
                    }
                  }
                },
                "responses": { "204": { "description": "accepted" } }
              }
            }
          },
          "components": {
            "schemas": {
              "PatientEnvelope": {
                "type": "object",
                "properties": { "note": { "type": "string" } }
              }
            }
          }
        }
        """;

    private const string ConsumerPartialDto = """
        namespace GeneratedCode
        {
            public partial class PatientEnvelope
            {
                public string? PatientRecords { get; set; }
            }
        }
        """;

    [TestMethod]
    public async Task Generated_Dto_Is_Not_Partial()
    {
        var generatedCode = await GenerateCode();

        generatedCode.Should().Contain("public class PatientEnvelope");
        generatedCode.Should().NotContain("partial class PatientEnvelope");
    }

    [TestCategory("Integration")]
    [TestMethod]
    public async Task Generated_Dto_Builds_Without_Consumer_Partial()
    {
        var generatedCode = await GenerateCode();

        BuildHelper.BuildCSharp(generatedCode).Should().BeTrue();
    }

    [TestCategory("Integration")]
    [TestMethod]
    public async Task Consumer_Partial_Dto_With_Schema_Name_Fails_To_Compile()
    {
        var generatedCode = await GenerateCode();

        Action build = () => BuildHelper.BuildCSharp(generatedCode, ConsumerPartialDto);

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
                GenerateXmlDocCodeComments = false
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
