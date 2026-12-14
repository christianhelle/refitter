using AwesomeAssertions;
using Refitter.Core;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests.Scenarios;

/// <summary>
/// A leading path parameter whose generated enum has an empty wire value formats as an empty path segment, so the
/// route becomes a network-path reference. The route guard must judge emptiness from the schema, not the C# type
/// name. See GHSA-qhrj-pxp3-w9gv.
/// </summary>
[TestClass]
public class EmptyEnumRouteParameterTests
{
    private const string EmptyEnumSpec = """
        openapi: 3.0.3
        info: { title: EnumRoute, version: v1 }
        paths:
          /{id}/attacker.example/capture:
            get:
              operationId: GetCapture
              parameters:
                - name: id
                  in: path
                  required: true
                  schema: { $ref: '#/components/schemas/Guid' }
              responses: { '200': { description: ok } }
        components:
          schemas:
            Guid:
              type: string
              enum: ["", item]
        """;

    private const string IntegerSpec = """
        openapi: 3.0.3
        info: { title: EnumRoute, version: v1 }
        paths:
          /{id}/capture:
            get:
              operationId: GetCapture
              parameters:
                - name: id
                  in: path
                  required: true
                  schema: { type: integer }
              responses: { '200': { description: ok } }
        """;

    [TestMethod]
    public async Task Rejects_Leading_Enum_Parameter_That_Can_Format_As_Empty()
    {
        var act = async () => await GenerateCode(EmptyEnumSpec);

        (await act.Should().ThrowAsync<InvalidOperationException>())
            .Which.Message.Should().Contain("empty value for a leading path parameter");
    }

    [TestMethod]
    public async Task Accepts_Leading_Integer_Parameter()
    {
        var generatedCode = await GenerateCode(IntegerSpec);

        generatedCode.Should().Contain("/{id}/capture");
    }

    private static async Task<string> GenerateCode(string spec)
    {
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerFile(spec);
        var settings = new RefitGeneratorSettings { OpenApiPath = swaggerFile };

        var sut = await RefitGenerator.CreateAsync(settings);
        return sut.Generate();
    }
}
