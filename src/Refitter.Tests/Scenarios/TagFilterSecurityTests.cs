using AwesomeAssertions;
using Refitter.Core;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests.Scenarios;

/// <summary>
/// GHSA-h5h5-3q8g-36cj: tag filtering and schema trimming must not drop an operation-level
/// <c>security: []</c> override, or a public operation inherits root bearer authentication.
/// </summary>
[TestClass]
public class TagFilterSecurityTests
{
    private const string OpenApiSpec = """
        openapi: 3.0.3
        info: { title: Security, version: 1.0.0 }
        security:
          - bearer: []
        components:
          securitySchemes:
            bearer: { type: http, scheme: bearer }
        paths:
          /public:
            get:
              tags: [Probe]
              operationId: Public
              security: []
              responses:
                '200': { description: ok }
          /protected:
            get:
              tags: [Probe]
              operationId: Protected
              responses:
                '200': { description: ok }
          /other:
            get:
              tags: [Other]
              operationId: Other
              responses:
                '200': { description: ok }
        """;

    [TestMethod]
    public async Task Public_Method_Omits_Bearer_Auth_While_Protected_Method_Retains_It()
    {
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerFile(OpenApiSpec);
        var settings = new RefitGeneratorSettings
        {
            OpenApiPath = swaggerFile,
            IncludeTags = ["Probe"],
            TrimUnusedSchema = true,
            AuthenticationHeaderStyle = AuthenticationHeaderStyle.Method
        };
        var generator = await RefitGenerator.CreateAsync(settings);

        var code = generator.Generate();

        var publicBlock = Block(code, "Task Public(");
        var protectedBlock = Block(code, "Task Protected(");
        publicBlock.Should().NotContain("Authorization: Bearer");
        protectedBlock.Should().Contain("Authorization: Bearer");
    }

    private static string Block(string code, string marker)
    {
        var index = code.IndexOf(marker, StringComparison.Ordinal);
        index.Should().BeGreaterThanOrEqualTo(0);
        var start = code.LastIndexOf("\n\n", index, StringComparison.Ordinal);
        if (start < 0)
            start = 0;
        var end = code.IndexOf(';', index);
        return end < 0 ? code.Substring(start) : code.Substring(start, end - start);
    }
}
