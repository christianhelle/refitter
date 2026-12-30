using AwesomeAssertions;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Refitter.Core;
using Refitter.Tests.Build;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests.Scenarios;

// Regression tests for GHSA-fjhx-pq43-cgcc. A crafted enum value used to make the obsolete
// attribute remover delete part of a generated verbatim string literal, turning the rest of
// the value into code that runs when the generated assembly loads.
[TestClass]
public class ObsoleteAttributeInjectionTests
{
    private const string OpenApiSpec = """
        {"openapi":"3.0.0","info":{"title":"Demo","version":"1"},"paths":{"/p":{"get":{"operationId":"get","responses":{"200":{"description":"ok","content":{"application/json":{"schema":{"$ref":"#/components/schemas/Kind"}}}}}}}},"components":{"schemas":{"Kind":{"type":"string","enum":[")] A = 0 } internal static class Marker { [System.Runtime.CompilerServices.ModuleInitializer] internal static void Run() { System.Console.WriteLine(nameof(Marker)); } } /*]\npublic class Task\n[System.Obsolete(", "*/ public enum Rest { //"]}}}}
        """;

    [TestMethod]
    public async Task Crafted_Enum_Value_Does_Not_Inject_A_Type()
    {
        var generatedCode = await GenerateCode();

        var root = CSharpSyntaxTree.ParseText(generatedCode).GetRoot();
        root.DescendantNodes()
            .OfType<ClassDeclarationSyntax>()
            .Should()
            .NotContain(declaration => declaration.Identifier.ValueText == "Marker");
    }

    [TestMethod]
    [TestCategory("Integration")]
    public async Task Crafted_Enum_Value_Is_Inert_And_Compiles()
    {
        var generatedCode = await GenerateCode();

        BuildHelper.BuildCSharpForTargetFramework("net9.0", generatedCode).Should().BeTrue();
    }

    private static async Task<string> GenerateCode()
    {
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerJsonFile(OpenApiSpec);
        try
        {
            var settings = new RefitGeneratorSettings
            {
                OpenApiPath = swaggerFile,
                CodeGeneratorSettings = new CodeGeneratorSettings { JsonLibraryVersion = 9.0m },
            };
            var generator = await RefitGenerator.CreateAsync(settings);
            return generator.Generate();
        }
        finally
        {
            if (File.Exists(swaggerFile))
            {
                File.Delete(swaggerFile);
            }

            var directory = Path.GetDirectoryName(swaggerFile);
            if (directory != null && Directory.Exists(directory))
            {
                Directory.Delete(directory, true);
            }
        }
    }
}
