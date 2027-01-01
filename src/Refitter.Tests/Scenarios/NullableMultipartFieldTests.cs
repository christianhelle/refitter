using AwesomeAssertions;
using Refitter.Core;
using Refitter.Tests.Build;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests.Scenarios;

/// <summary>
/// GHSA-29v3-7vq8-fx9p: an inherited nullable scalar multipart field must keep its scalar type instead
/// of falling back to <c>object</c>, which would let Refit serialize a runtime object's extra properties.
/// </summary>
[TestClass]
public class NullableMultipartFieldTests
{
    private const string NullableIntegerSpec = """
        {
          "openapi": "3.1.0",
          "info": { "title": "Inherited Nullable Multipart Case", "version": "1" },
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
                        "allOf": [
                          {
                            "type": "object",
                            "properties": {
                              "quantity": { "type": ["null", "integer"], "format": "int64" }
                            }
                          }
                        ]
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

    private const string IntegerSpec = """
        {
          "openapi": "3.1.0",
          "info": { "title": "Inherited Integer Multipart Case", "version": "1" },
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
                        "allOf": [
                          {
                            "type": "object",
                            "properties": {
                              "quantity": { "type": "integer", "format": "int64" }
                            }
                          }
                        ]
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
    public async Task Inherited_Nullable_Integer_Multipart_Field_Is_Scalar()
    {
        string generatedCode = await GenerateCode(NullableIntegerSpec);

        generatedCode.Should().Contain("Task Upload(StreamPart body, long quantity);");
        generatedCode.Should().NotContain("object quantity");
    }

    [TestMethod]
    public async Task Inherited_Integer_Multipart_Field_Is_Scalar()
    {
        string generatedCode = await GenerateCode(IntegerSpec);

        generatedCode.Should().Contain("Task Upload(StreamPart body, long quantity);");
    }

    [TestCategory("Integration")]
    [TestMethod]
    [DataRow(NullableIntegerSpec)]
    [DataRow(IntegerSpec)]
    public async Task Generated_Multipart_Code_Compiles(string spec)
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
