using AwesomeAssertions;
using Refitter.Core;
using Refitter.Tests.Build;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests.Scenarios;

/// <summary>
/// GHSA-5x38-g8m3-vjjc: separate OpenAPI security requirement objects are alternatives and must not
/// be flattened into one generated method that forces every alternative's credential into a request.
/// </summary>
[TestClass]
public class SecurityRequirementAlternativesTests
{
    private const string AlternativeSchemesSpec = """
        openapi: 3.0.3
        info: { title: Alternatives, version: 1.0.0 }
        paths:
          /probe:
            get:
              operationId: GetProbe
              security:
                - PartnerKey: []
                - CustomerKey: []
              responses:
                '200': { description: ok }
        components:
          securitySchemes:
            PartnerKey: { type: apiKey, in: header, name: X-Partner-Key }
            CustomerKey: { type: apiKey, in: header, name: X-Customer-Key }
        """;

    private const string JointSchemesSpec = """
        openapi: 3.0.3
        info: { title: Joint, version: 1.0.0 }
        paths:
          /probe:
            get:
              operationId: GetProbe
              security:
                - PartnerKey: []
                  SigningKey: []
                - CustomerKey: []
              responses:
                '200': { description: ok }
        components:
          securitySchemes:
            PartnerKey: { type: apiKey, in: header, name: X-Partner-Key }
            SigningKey: { type: apiKey, in: header, name: X-Signing-Key }
            CustomerKey: { type: apiKey, in: header, name: X-Customer-Key }
        """;

    private const string MixedRequirementsSpec = """
        openapi: 3.0.3
        info: { title: Mixed, version: 1.0.0 }
        paths:
          /probe:
            get:
              operationId: GetProbe
              security:
                - HeaderKey: []
                  QueryKey: []
                - Bearer: []
              responses:
                '200': { description: ok }
        components:
          securitySchemes:
            HeaderKey: { type: apiKey, in: header, name: X-Header-Key }
            QueryKey: { type: apiKey, in: query, name: query_key }
            Bearer: { type: http, scheme: bearer }
        """;

    [TestCategory("Integration")]
    [TestMethod]
    public async Task Alternative_Security_Requirements_Only_Generate_One_Requirement()
    {
        string generatedCode = await GenerateCode(AlternativeSchemesSpec);

        generatedCode.Should().Contain("Task GetProbe([Header(\"X-Partner-Key\")] string X_Partner_Key);");
        generatedCode.Should().NotContain("X-Customer-Key");
        BuildHelper.BuildCSharp(generatedCode).Should().BeTrue();
    }

    [TestCategory("Integration")]
    [TestMethod]
    public async Task Joint_Security_Schemes_In_One_Requirement_Are_All_Generated()
    {
        string generatedCode = await GenerateCode(JointSchemesSpec);

        generatedCode.Should().Contain("[Header(\"X-Partner-Key\")] string X_Partner_Key");
        generatedCode.Should().Contain("[Header(\"X-Signing-Key\")] string X_Signing_Key");
        generatedCode.Should().NotContain("X-Customer-Key");
        BuildHelper.BuildCSharp(generatedCode).Should().BeTrue();
    }

    [TestCategory("Integration")]
    [TestMethod]
    public async Task Security_Scheme_Filter_Selects_Matching_Alternative()
    {
        string generatedCode = await GenerateCode(
            AlternativeSchemesSpec,
            settings => settings.SecurityScheme = "CustomerKey");

        generatedCode.Should().Contain("Task GetProbe([Header(\"X-Customer-Key\")] string X_Customer_Key);");
        generatedCode.Should().NotContain("X-Partner-Key");
        BuildHelper.BuildCSharp(generatedCode).Should().BeTrue();
    }

    [TestCategory("Integration")]
    [TestMethod]
    public async Task Complete_Security_Requirement_Is_Preferred_Over_Partial_Alternative()
    {
        string generatedCode = await GenerateCode(MixedRequirementsSpec);

        generatedCode.Should().Contain("bearerToken");
        generatedCode.Should().Contain("\"Authorization: Bearer\"");
        generatedCode.Should().NotContain("X-Header-Key");
        BuildHelper.BuildCSharp(generatedCode).Should().BeTrue();
    }

    [TestMethod]
    public async Task Security_Scheme_Filter_Selects_Partial_Matching_Requirement()
    {
        string generatedCode = await GenerateCode(
            MixedRequirementsSpec,
            settings => settings.SecurityScheme = "HeaderKey");

        generatedCode.Should().Contain("[Header(\"X-Header-Key\")] string X_Header_Key");
        generatedCode.Should().NotContain("bearerToken");
    }

    private static async Task<string> GenerateCode(
        string spec,
        Action<RefitGeneratorSettings>? configure = null)
    {
        string swaggerFile = await SwaggerFileHelper.CreateSwaggerFile(spec);
        var settings = new RefitGeneratorSettings
        {
            OpenApiPath = swaggerFile,
            AuthenticationHeaderStyle = AuthenticationHeaderStyle.Parameter
        };
        configure?.Invoke(settings);

        var generator = await RefitGenerator.CreateAsync(settings);
        return generator.Generate();
    }
}
