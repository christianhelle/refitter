using AwesomeAssertions;
using Newtonsoft.Json.Linq;
using Refitter.Core;

namespace Refitter.Tests.OpenApi;

[TestClass]
public class UnevaluatedPropertiesSanitizerTests
{
    [TestMethod]
    public void Converts_False_Unevaluated_Properties_To_Closed_Schema()
    {
        var json = """{ "type": "object", "properties": { "value": { "type": "string" } }, "unevaluatedProperties": false }""";

        var result = JObject.Parse(OpenApiJsonNormalizer.NormalizeDocument(json));

        result["additionalProperties"]!.Value<bool>().Should().BeFalse();
        result.ContainsKey("unevaluatedProperties").Should().BeFalse();
    }

    [TestMethod]
    [DataRow("false")]
    [DataRow("False")]
    [DataRow("FALSE")]
    public void Converts_False_Unevaluated_Properties_From_Yaml_Conversion(string value)
    {
        var json = OpenApiDocumentReader.ConvertYamlToJson(
            $"type: object\nproperties:\n  value: {{ type: string }}\nunevaluatedProperties: {value}\n");

        var result = JObject.Parse(OpenApiJsonNormalizer.NormalizeDocument(json));

        result["additionalProperties"]!.Value<bool>().Should().BeFalse();
        result.ContainsKey("unevaluatedProperties").Should().BeFalse();
    }

    [TestMethod]
    public void Keeps_Existing_Additional_Properties()
    {
        var json = """
            {
              "type": "object",
              "additionalProperties": true,
              "unevaluatedProperties": false
            }
            """;

        OpenApiJsonNormalizer.NormalizeDocument(json).Should().BeSameAs(json);
    }

    [TestMethod]
    public void Keeps_True_Unevaluated_Properties()
    {
        var json = """{ "type": "object", "unevaluatedProperties": true }""";

        OpenApiJsonNormalizer.NormalizeDocument(json).Should().BeSameAs(json);
    }

    [TestMethod]
    public void Keeps_Property_Named_UnevaluatedProperties()
    {
        var json = """{ "properties": { "unevaluatedProperties": false } }""";

        OpenApiJsonNormalizer.NormalizeDocument(json).Should().BeSameAs(json);
    }

    [TestMethod]
    [DataRow("default")]
    [DataRow("example")]
    [DataRow("const")]
    [DataRow("x-sample")]
    public void Keeps_Unevaluated_Properties_Inside_Literal_Value(string keyword)
    {
        var json = "{ \"components\": { \"schemas\": { \"A\": { \"" + keyword +
            "\": { \"type\": \"object\", \"unevaluatedProperties\": false } } } } }";

        OpenApiJsonNormalizer.NormalizeDocument(json).Should().BeSameAs(json);
    }
}
