using AwesomeAssertions;
using Refitter.Core;
using Refitter.Tests.Build;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests.Scenarios;

/// <summary>
/// GHSA-r6w8-jm39-89r6: an inline constrained object request body must map to a generated DTO instead
/// of <c>object</c>, so a runtime subtype cannot serialize properties the schema forbids.
/// </summary>
[TestClass]
public class RequestBodyTypeWideningTests
{
    private const string ConstrainedInlineBodySpec = """
        openapi: 3.0.3
        info: { title: Probe, version: 1.0.0 }
        paths:
          /submit:
            post:
              operationId: Submit
              requestBody:
                required: true
                content:
                  application/json:
                    schema:
                      type: object
                      additionalProperties: false
              responses:
                '204': { description: ok }
        """;

    private const string MultipleConstrainedInlineBodiesSpec = """
        openapi: 3.0.3
        info: { title: Probe, version: 1.0.0 }
        paths:
          /first:
            post:
              operationId: SubmitFirst
              requestBody:
                content:
                  application/json:
                    schema:
                      type: object
                      additionalProperties: false
              responses:
                '204': { description: ok }
          /second:
            post:
              operationId: SubmitSecond
              requestBody:
                content:
                  application/json:
                    schema:
                      type: object
                      additionalProperties: false
              responses:
                '204': { description: ok }
        """;

    [TestCategory("Integration")]
    [TestMethod]
    public async Task Constrained_Inline_Object_Body_Uses_A_Generated_Type()
    {
        string generatedCode = await GenerateCode(ConstrainedInlineBodySpec);

        generatedCode.Should().Contain("Task Submit([Body] Body body);");
        generatedCode.Should().NotContain("object body");
        generatedCode.Should().Contain("public partial class Body");
        BuildHelper.BuildCSharp(generatedCode).Should().BeTrue();
    }

    [TestCategory("Integration")]
    [TestMethod]
    public async Task Multiple_Constrained_Inline_Object_Bodies_Get_Unique_Types()
    {
        string generatedCode = await GenerateCode(MultipleConstrainedInlineBodiesSpec);

        generatedCode.Should().Contain("Task SubmitFirst([Body] Body body);");
        generatedCode.Should().Contain("Task SubmitSecond([Body] Body2 body);");
        generatedCode.Should().NotContain("object body");
        BuildHelper.BuildCSharp(generatedCode).Should().BeTrue();
    }

    private static async Task<string> GenerateCode(string spec)
    {
        string swaggerFile = await SwaggerFileHelper.CreateSwaggerFile(spec);
        var generator = await RefitGenerator.CreateAsync(
            new RefitGeneratorSettings { OpenApiPath = swaggerFile });

        return generator.Generate();
    }
}
