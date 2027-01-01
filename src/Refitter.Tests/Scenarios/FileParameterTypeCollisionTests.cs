using AwesomeAssertions;
using Refitter.Core;
using Refitter.Tests.Build;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests.Scenarios;

/// <summary>
/// GHSA-m495-fj48-j6m2: an ordinary multipart object schema named FileParameter must stay an object,
/// while genuine binary file parameters still map to StreamPart.
/// </summary>
[TestClass]
public class FileParameterTypeCollisionTests
{
    private const string CollidingObjectSpec = """
        {
          "openapi": "3.0.3",
          "info": { "title": "FileParameterProbe", "version": "1.0.0" },
          "paths": {
            "/upload": {
              "post": {
                "operationId": "Upload",
                "requestBody": {
                  "required": true,
                  "content": {
                    "multipart/form-data": {
                      "schema": {
                        "type": "object",
                        "properties": {
                          "attachment": { "$ref": "#/components/schemas/FileParameter" }
                        }
                      }
                    }
                  }
                },
                "responses": { "204": { "description": "ok" } }
              }
            }
          },
          "components": {
            "schemas": {
              "FileParameter": {
                "type": "object",
                "properties": { "Value": { "type": "string" } }
              }
            }
          }
        }
        """;

    private const string BinaryFileSpec = """
        {
          "openapi": "3.0.3",
          "info": { "title": "BinaryFileProbe", "version": "1.0.0" },
          "paths": {
            "/upload": {
              "post": {
                "operationId": "Upload",
                "requestBody": {
                  "required": true,
                  "content": {
                    "multipart/form-data": {
                      "schema": {
                        "type": "object",
                        "properties": {
                          "attachment": { "type": "string", "format": "binary" },
                          "attachments": {
                            "type": "array",
                            "items": { "type": "string", "format": "binary" }
                          }
                        }
                      }
                    }
                  }
                },
                "responses": { "204": { "description": "ok" } }
              }
            }
          }
        }
        """;

    [TestMethod]
    public async Task Object_Schema_Named_FileParameter_Stays_An_Object()
    {
        string generatedCode = await GenerateCode(CollidingObjectSpec);

        generatedCode.Should().Contain("Task Upload(FileParameter attachment);");
        generatedCode.Should().NotContain("StreamPart attachment");
        generatedCode.Should().Contain("public class FileParameter");
    }

    [TestMethod]
    public async Task Genuine_Binary_File_Parameters_Map_To_StreamPart()
    {
        string generatedCode = await GenerateCode(BinaryFileSpec);

        generatedCode.Should().Contain("Task Upload(StreamPart attachment, IEnumerable<StreamPart> attachments);");
    }

    [TestCategory("Integration")]
    [TestMethod]
    [DataRow(CollidingObjectSpec)]
    [DataRow(BinaryFileSpec)]
    public async Task Generated_Code_Compiles(string spec)
    {
        string generatedCode = await GenerateCode(spec);

        BuildHelper.BuildCSharp(generatedCode).Should().BeTrue();
    }

    private static async Task<string> GenerateCode(string spec)
    {
        string swaggerFile = await SwaggerFileHelper.CreateSwaggerJsonFile(spec);
        var generator = await RefitGenerator.CreateAsync(new RefitGeneratorSettings { OpenApiPath = swaggerFile });
        return generator.Generate();
    }
}
