using AwesomeAssertions;
using Newtonsoft.Json.Linq;
using Refitter.Core;

namespace Refitter.Tests.OpenApi;

[TestClass]
public class UnevaluatedItemsSanitizerTests
{
    [TestMethod]
    public void Converts_False_Unevaluated_Items_To_Closed_Item_Schema()
    {
        var json = """{ "type": "array", "unevaluatedItems": false }""";

        var result = JObject.Parse(OpenApiJsonNormalizer.NormalizeDocument(json));

        result.ContainsKey("unevaluatedItems").Should().BeFalse();
        result["items"]!["type"]!.Value<string>().Should().Be("object");
        result["items"]!["additionalProperties"]!.Value<bool>().Should().BeFalse();
    }

    [TestMethod]
    [DataRow("false")]
    [DataRow("False")]
    [DataRow("FALSE")]
    public void Converts_False_Unevaluated_Items_From_Yaml_Conversion(string value)
    {
        var json = OpenApiDocumentReader.ConvertYamlToJson($"type: array\nunevaluatedItems: {value}\n");

        var result = JObject.Parse(OpenApiJsonNormalizer.NormalizeDocument(json));

        result.ContainsKey("unevaluatedItems").Should().BeFalse();
        result["items"]!["type"]!.Value<string>().Should().Be("object");
    }

    [TestMethod]
    [DataRow("""["array", "null"]""")]
    [DataRow("""["null", "array"]""")]
    public void Converts_False_Unevaluated_Items_On_Nullable_Array(string type)
    {
        var json = $$"""{ "type": {{type}}, "unevaluatedItems": false }""";

        var result = JObject.Parse(OpenApiJsonNormalizer.NormalizeDocument(json));

        result.ContainsKey("unevaluatedItems").Should().BeFalse();
        result["items"]!["type"]!.Value<string>().Should().Be("object");
    }

    [TestMethod]
    public void Keeps_True_Unevaluated_Items()
    {
        var json = """{ "type": "array", "unevaluatedItems": true }""";

        OpenApiJsonNormalizer.NormalizeDocument(json).Should().BeSameAs(json);
    }

    [TestMethod]
    public void Keeps_Schemas_That_Already_Declare_Items()
    {
        var json = """{ "type": "array", "items": { "type": "string" }, "unevaluatedItems": false }""";

        OpenApiJsonNormalizer.NormalizeDocument(json).Should().BeSameAs(json);
    }

    [TestMethod]
    public void Keeps_Schemas_That_Use_PrefixItems()
    {
        var json = """{ "type": "array", "prefixItems": [ { "type": "string" } ], "unevaluatedItems": false }""";

        OpenApiJsonNormalizer.NormalizeDocument(json).Should().BeSameAs(json);
    }

    [TestMethod]
    public void Keeps_Property_Named_UnevaluatedItems()
    {
        var json = """{ "properties": { "unevaluatedItems": false } }""";

        OpenApiJsonNormalizer.NormalizeDocument(json).Should().BeSameAs(json);
    }

    [TestMethod]
    [DataRow("default")]
    [DataRow("example")]
    [DataRow("const")]
    [DataRow("x-sample")]
    public void Keeps_Unevaluated_Items_Inside_Literal_Value(string keyword)
    {
        var json = "{ \"components\": { \"schemas\": { \"A\": { \"" + keyword +
            "\": { \"type\": \"array\", \"unevaluatedItems\": false } } } } }";

        OpenApiJsonNormalizer.NormalizeDocument(json).Should().BeSameAs(json);
    }
}
