using AwesomeAssertions;
using Refitter.Core;
using Refitter.Tests.Build;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests.Scenarios;

/// <summary>
/// Binary responses must not return HttpResponseMessage because serializing it exposes
/// RequestMessage and its Authorization header to downstream callers.
/// </summary>
[TestClass]
public class BinaryResponseCredentialLeakTests
{
    private const string OpenApiSpec = """
        {
          "openapi": "3.0.3",
          "info": { "title": "FileApi", "version": "1.0.0" },
          "paths": {
            "/binary": {
              "get": {
                "operationId": "DownloadBinary",
                "responses": {
                  "200": {
                    "description": "binary response",
                    "content": {
                      "application/octet-stream": {
                        "schema": { "type": "string", "format": "binary" }
                      }
                    }
                  }
                }
              }
            }
          }
        }
        """;

    [TestMethod]
    public async Task Generates_Stream_Instead_Of_HttpResponseMessage_For_Binary_Response()
    {
        var generatedCode = await GenerateCode();

        generatedCode.Should().Contain("Task<global::System.IO.Stream> DownloadBinary();");
        generatedCode.Should().NotContain("HttpResponseMessage");
        generatedCode.Should().NotContain("using System.Net.Http;");
    }

    [TestMethod]
    public async Task Response_Type_Override_Can_Still_Select_HttpResponseMessage()
    {
        var generatedCode = await GenerateCode(settings =>
            settings.ResponseTypeOverride["DownloadBinary"] = "HttpResponseMessage");

        generatedCode.Should().Contain("Task<HttpResponseMessage> DownloadBinary();");
        generatedCode.Should().Contain("using System.Net.Http;");
    }

    [TestMethod]
    public async Task Binary_Response_Does_Not_Bind_To_Contract_Named_Stream()
    {
        const string specWithStreamContract = """
            {
              "openapi": "3.0.3",
              "info": { "title": "FileApi", "version": "1.0.0" },
              "paths": {
                "/binary": {
                  "get": {
                    "operationId": "DownloadBinary",
                    "responses": {
                      "200": {
                        "description": "binary response",
                        "content": {
                          "application/octet-stream": {
                            "schema": { "type": "string", "format": "binary" }
                          }
                        }
                      }
                    }
                  }
                },
                "/stream": {
                  "get": {
                    "operationId": "GetStream",
                    "responses": {
                      "200": {
                        "description": "json response",
                        "content": {
                          "application/json": {
                            "schema": { "$ref": "#/components/schemas/Stream" }
                          }
                        }
                      }
                    }
                  }
                }
              },
              "components": {
                "schemas": {
                  "Stream": { "type": "object", "properties": { "value": { "type": "string" } } }
                }
              }
            }
            """;
        var generatedCode = await GenerateCode(spec: specWithStreamContract);

        generatedCode.Should().Contain("Task<global::System.IO.Stream> DownloadBinary();");
        generatedCode.Should().Contain("Task<Stream> GetStream();");
        generatedCode.Should().Contain("public class Stream");
    }

    [TestCategory("Integration")]
    [TestMethod]
    public async Task Generated_Code_Builds_Without_Implicit_Usings()
    {
        var generatedCode = await GenerateCode();
        BuildHelper.BuildCSharpWithoutImplicitUsings(generatedCode).Should().BeTrue();
    }

    private static async Task<string> GenerateCode(
        Action<RefitGeneratorSettings>? configure = null,
        string spec = OpenApiSpec)
    {
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerJsonFile(spec);
        try
        {
            var settings = new RefitGeneratorSettings
            {
                OpenApiPath = swaggerFile,
            };
            configure?.Invoke(settings);

            var sut = await RefitGenerator.CreateAsync(settings);
            return sut.Generate();
        }
        finally
        {
            if (File.Exists(swaggerFile))
                File.Delete(swaggerFile);
            var directory = Path.GetDirectoryName(swaggerFile);
            if (directory != null && Directory.Exists(directory))
                Directory.Delete(directory, true);
        }
    }
}
