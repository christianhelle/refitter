using AwesomeAssertions;
using Refitter.Core;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests.Scenarios;

/// <summary>
/// Refit 18 rejects path navigation in route parameter values instead of letting them change the request path.
/// </summary>
[TestClass]
public class Refit18RouteParameterTests
{
    private const string OpenApiSpec = """
        {
          "openapi": "3.0.0",
          "info": { "title": "Repro", "version": "1.0" },
          "paths": {
            "/users/{id}/profile": {
              "get": {
                "operationId": "GetProfile",
                "parameters": [
                  { "name": "id", "in": "path", "required": true, "schema": { "type": "string" } }
                ],
                "responses": { "200": { "description": "OK" } }
              }
            }
          }
        }
        """;

    [TestMethod]
    [DataRow(RefitClient.Generated, ".")]
    [DataRow(RefitClient.Generated, "..")]
    [DataRow(RefitClient.Reflection, ".")]
    [DataRow(RefitClient.Reflection, "..")]
    public async Task Rejects_Dot_Segment_Route_Parameters(RefitClient client, string value)
    {
        string generatedCode = await GenerateCode();

        Func<Task> act = async () =>
            await RefitRequestCapture.SendAsync(client, generatedCode, "IRepro", "GetProfile", value);

        await act.Should().ThrowAsync<ArgumentException>();
    }

    private static async Task<string> GenerateCode()
    {
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerJsonFile(OpenApiSpec);
        try
        {
            var settings = new RefitGeneratorSettings { OpenApiPath = swaggerFile };
            var sut = await RefitGenerator.CreateAsync(settings);
            return sut.Generate();
        }
        finally
        {
            if (File.Exists(swaggerFile))
            {
                File.Delete(swaggerFile);
            }
        }
    }
}
