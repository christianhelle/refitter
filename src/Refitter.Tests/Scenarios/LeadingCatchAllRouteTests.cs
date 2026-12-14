using AwesomeAssertions;
using Refitter.Core;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests.Scenarios;

/// <summary>
/// A catch-all parameter in the first path segment keeps the slashes of its value, so a value such as
/// <c>/127.0.0.1/capture</c> turns the route into a network-path reference and the request, with its
/// Authorization header, goes to another host. See GHSA-cm5p-864m-x4vp.
/// </summary>
[TestClass]
public class LeadingCatchAllRouteTests
{
    private const string LeadingCatchAllSpec = """
        openapi: 3.0.3
        info: { title: CatchAll, version: v1 }
        paths:
          /{**id}:
            get:
              operationId: GetCatchAll
              parameters:
                - name: id
                  in: path
                  required: true
                  schema: { type: string }
              responses: { '200': { description: ok } }
        """;

    private const string NestedCatchAllSpec = """
        openapi: 3.0.3
        info: { title: CatchAll, version: v1 }
        paths:
          /api/{**rest}:
            get:
              operationId: GetNested
              parameters:
                - name: rest
                  in: path
                  required: true
                  schema: { type: string }
              responses: { '200': { description: ok } }
        """;

    [TestMethod]
    public async Task Rejects_Catch_All_In_The_First_Segment()
    {
        var act = async () => await GenerateCode(LeadingCatchAllSpec);

        (await act.Should().ThrowAsync<InvalidOperationException>())
            .Which.Message.Should().Contain("catch-all");
    }

    [TestMethod]
    public async Task Allows_Catch_All_After_A_Literal_Segment()
    {
        var generatedCode = await GenerateCode(NestedCatchAllSpec);

        generatedCode.Should().Contain("/api/{**rest}");
    }

    private static async Task<string> GenerateCode(string spec)
    {
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerFile(spec);
        var settings = new RefitGeneratorSettings { OpenApiPath = swaggerFile };

        var sut = await RefitGenerator.CreateAsync(settings);
        return sut.Generate();
    }
}
