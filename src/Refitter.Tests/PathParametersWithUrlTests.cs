using AwesomeAssertions;
using Refitter.Core;
using Refitter.Tests.Build;
using Refitter.Tests.Resources;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests;


[TestClass]
public class PathParametersWithUrlTests
{
    [TestMethod]
    [DataRow(SampleOpenSpecifications.SwaggerPetstoreJsonV3, "application/json")]
#if !DEBUG
    [DataRow(SampleOpenSpecifications.SwaggerPetstoreYamlV3, "application/yaml")]
    [DataRow(SampleOpenSpecifications.SwaggerPetstoreJsonV2, "application/json")]
    [DataRow(SampleOpenSpecifications.SwaggerPetstoreYamlV2, "application/yaml")]
#endif
    public async Task Can_Generate_Code(SampleOpenSpecifications version, string contentType)
    {
        await using var server = new LocalHttpServer(
            EmbeddedResources.GetSwaggerPetstore(version),
            contentType);
        var generatedCode = await GenerateCode(server.Url);
        generatedCode.Should().NotBeNullOrWhiteSpace();
    }

    [TestMethod]
    [DataRow(SampleOpenSpecifications.SwaggerPetstoreJsonV3, "application/json")]
#if !DEBUG
    [DataRow(SampleOpenSpecifications.SwaggerPetstoreYamlV3, "application/yaml")]
    [DataRow(SampleOpenSpecifications.SwaggerPetstoreJsonV2, "application/json")]
    [DataRow(SampleOpenSpecifications.SwaggerPetstoreYamlV2, "application/yaml")]
#endif
    public async Task Can_Build_Generated_Code(SampleOpenSpecifications version, string contentType)
    {
        await using var server = new LocalHttpServer(
            EmbeddedResources.GetSwaggerPetstore(version),
            contentType);
        var generatedCode = await GenerateCode(server.Url);
        BuildHelper
            .BuildCSharp(generatedCode)
            .Should()
            .BeTrue();
    }

    private static async Task<string> GenerateCode(string url)
    {
        var settings = new RefitGeneratorSettings { OpenApiPath = url };
        var sut = await RefitGenerator.CreateAsync(settings);
        var generatedCode = sut.Generate();
        return generatedCode;
    }
}
