using AwesomeAssertions;
using Refitter.Core;
using Refitter.Tests.Build;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests.Scenarios;

/// <summary>
/// GHSA-gxv3-886m-5j54: a JSON response schema named HttpResponseMessage must not bind to the
/// framework raw response type when contracts are omitted.
/// </summary>
[TestClass]
public class ResponseSchemaTransportTypeCollisionTests
{
    private const string CollidingResponseSpec = """
        openapi: 3.0.3
        info: { title: ResponseComponentProbe, version: 1.0.0 }
        paths:
          /probe:
            get:
              operationId: Probe
              responses:
                '200':
                  description: JSON response
                  content:
                    application/json:
                      schema: { $ref: '#/components/schemas/HttpResponseMessage' }
        components:
          schemas:
            HttpResponseMessage:
              type: object
              properties: { Value: { type: string } }
        """;

    private const string ConsumerResponseModel = """
        namespace GeneratedCode
        {
            public partial class HttpResponseMessage
            {
                public string Value { get; set; }
            }
        }
        """;

    [TestMethod]
    public async Task Schema_Named_HttpResponseMessage_Does_Not_Bind_To_Framework_Type_Without_Contracts()
    {
        string generatedCode = await GenerateCode(settings => settings.GenerateContracts = false);

        generatedCode.Should().Contain("Task<global::GeneratedCode.HttpResponseMessage> Probe();");
        generatedCode.Should().NotContain("Task<HttpResponseMessage> Probe();");
        generatedCode.Should().NotContain("using System.Net.Http;");
    }

    [TestMethod]
    public async Task Non_Colliding_Response_Schema_Remains_Unqualified_Without_Contracts()
    {
        string generatedCode = await GenerateCode(
            settings => settings.GenerateContracts = false,
            CollidingResponseSpec.Replace("HttpResponseMessage", "Payload"));

        generatedCode.Should().Contain("Task<Payload> Probe();");
    }

    [TestCategory("Integration")]
    [TestMethod]
    public async Task Qualified_Response_Schema_Compiles_With_Consumer_Model()
    {
        string generatedCode = await GenerateCode(settings => settings.GenerateContracts = false);

        BuildHelper.BuildCSharp(generatedCode, ConsumerResponseModel).Should().BeTrue();
    }

    [TestCategory("Integration")]
    [TestMethod]
    public async Task Colliding_Response_Schema_Compiles_With_Generated_Contracts()
    {
        string generatedCode = await GenerateCode();

        BuildHelper.BuildCSharp(generatedCode).Should().BeTrue();
    }

    private static async Task<string> GenerateCode(
        Action<RefitGeneratorSettings>? configure = null,
        string? spec = null)
    {
        string swaggerFile = await SwaggerFileHelper.CreateSwaggerFile(spec ?? CollidingResponseSpec);
        var settings = new RefitGeneratorSettings { OpenApiPath = swaggerFile };
        configure?.Invoke(settings);

        var generator = await RefitGenerator.CreateAsync(settings);
        return generator.Generate();
    }
}
