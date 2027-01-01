using AwesomeAssertions;
using Newtonsoft.Json.Linq;
using Refitter.Core;

namespace Refitter.Tests.OpenApi;

[TestClass]
public class ItemSchemaSanitizerTests
{
    [TestMethod]
    [DataRow("#/info/title/x")]
    [DataRow("#/components/schemas/Payload/allOf/first")]
    [DataRow("#/components/schemas/Payload/allOf/-1")]
    public void Leaves_ItemSchema_With_Unresolvable_Pointer_Untouched(string reference)
    {
        var json = $$"""
            {
              "info": { "title": "Events" },
              "paths": {
                "/": {
                  "get": {
                    "responses": {
                      "200": {
                        "content": {
                          "text/event-stream": {
                            "itemSchema": { "properties": { "data": { "$ref": "{{reference}}" } } }
                          }
                        }
                      }
                    }
                  }
                }
              },
              "components": { "schemas": { "Payload": { "allOf": [ { "type": "string" } ] } } }
            }
            """;

        OpenApiJsonNormalizer.NormalizeDocument(json).Should().Be(json);
    }

    [TestMethod]
    [DataRow("""{ "x-samples": [ { "itemSchema": { "type": "string" } } ] }""")]
    [DataRow("""{ "components": { "schemas": { "Event": { "itemSchema": { "type": "string" } } } } }""")]
    [DataRow("""{ "text/event-stream": { "itemSchema": { "type": "string" } } }""")]
    public void Leaves_ItemSchema_Outside_A_Content_Map_Untouched(string json)
    {
        OpenApiJsonNormalizer.NormalizeDocument(json).Should().Be(json);
    }

    // Example values, defaults and extensions are literal JSON that can look like a content map
    [TestMethod]
    [DataRow("example")]
    [DataRow("default")]
    [DataRow("const")]
    [DataRow("x-sample")]
    public void Leaves_Content_Map_Inside_A_Literal_Value_Untouched(string keyword)
    {
        var json = $$"""
            {
              "content": {
                "application/json": {
                  "{{keyword}}": { "content": { "text/event-stream": { "itemSchema": { "type": "string" } } } }
                }
              }
            }
            """;

        OpenApiJsonNormalizer.NormalizeDocument(json).Should().Be(json);
    }

    // "default" is also a response code, an entry of the responses map rather than a literal value
    [TestMethod]
    public void Converts_ItemSchema_Of_Default_Response()
    {
        var json = """
            {
              "responses": {
                "default": {
                  "content": { "text/event-stream": { "itemSchema": { "type": "object" } } }
                }
              }
            }
            """;

        var result = JObject.Parse(OpenApiJsonNormalizer.NormalizeDocument(json));

        var mediaType = result["responses"]!["default"]!["content"]!["text/event-stream"]!;
        mediaType["itemSchema"].Should().BeNull();
        mediaType["schema"]!["type"]!.Value<string>().Should().Be("array");
    }

    // A link's requestBody and parameters are literal values, so nothing under a links map is a media type
    [TestMethod]
    [DataRow("requestBody")]
    [DataRow("parameters")]
    public void Leaves_Content_Map_Inside_A_Link_Untouched(string field)
    {
        var json = $$"""
            {
              "responses": {
                "200": {
                  "links": {
                    "next": {
                      "operationId": "getEvents",
                      "{{field}}": { "content": { "text/event-stream": { "itemSchema": { "type": "string" } } } }
                    }
                  }
                }
              }
            }
            """;

        OpenApiJsonNormalizer.NormalizeDocument(json).Should().Be(json);
    }

    [TestMethod]
    public void Converts_ItemSchema_Of_Request_Body()
    {
        var json = """
            {
              "requestBody": {
                "content": { "text/event-stream": { "itemSchema": { "type": "object" } } }
              }
            }
            """;

        var result = JObject.Parse(OpenApiJsonNormalizer.NormalizeDocument(json));

        result["requestBody"]!["content"]!["text/event-stream"]!["schema"]!["type"]!.Value<string>()
            .Should().Be("array");
    }

    [TestMethod]
    public void Converts_False_Boolean_ItemSchema_To_Closed_Array_Item()
    {
        const string json = """
            {
              "requestBody": {
                "content": { "application/json-seq": { "itemSchema": false } }
              }
            }
            """;

        var result = JObject.Parse(OpenApiJsonNormalizer.NormalizeDocument(json));
        var mediaType = result["requestBody"]!["content"]!["application/json-seq"]!;
        mediaType["itemSchema"].Should().BeNull();
        mediaType["schema"]!["type"]!.Value<string>().Should().Be("array");
        mediaType["schema"]!["items"]!["type"]!.Value<string>().Should().Be("object");
        mediaType["schema"]!["items"]!["additionalProperties"]!.Value<bool>().Should().BeFalse();
    }

    [TestMethod]
    [DataRow("false")]
    [DataRow("False")]
    [DataRow("FALSE")]
    public void Converts_False_Boolean_ItemSchema_From_Yaml_Conversion(string value)
    {
        var yaml = OpenApiDocumentReader.ConvertYamlToJson(
            $"requestBody:\n  content:\n    application/json-seq:\n      itemSchema: {value}\n");

        var result = JObject.Parse(OpenApiJsonNormalizer.NormalizeDocument(yaml));
        var mediaType = result["requestBody"]!["content"]!["application/json-seq"]!;
        mediaType["itemSchema"].Should().BeNull();
        mediaType["schema"]!["type"]!.Value<string>().Should().Be("array");
        mediaType["schema"]!["items"]!["additionalProperties"]!.Value<bool>().Should().BeFalse();
    }

    [TestMethod]
    public void Converts_True_Boolean_ItemSchema_To_Unconstrained_Array_Item()
    {
        var json = """
            {
              "requestBody": {
                "content": { "application/json-seq": { "itemSchema": true } }
              }
            }
            """;

        var result = JObject.Parse(OpenApiJsonNormalizer.NormalizeDocument(json));
        var mediaType = result["requestBody"]!["content"]!["application/json-seq"]!;

        mediaType["itemSchema"].Should().BeNull();
        mediaType["schema"]!["type"]!.Value<string>().Should().Be("array");
        mediaType["schema"]!["items"].Should().NotBeNull();
    }

    [TestMethod]
    public void Leaves_Content_Map_Inside_A_Named_Example_Value_Untouched()
    {
        var json = """
            {
              "content": {
                "application/json": {
                  "examples": {
                    "stream": {
                      "value": { "content": { "text/event-stream": { "itemSchema": { "type": "string" } } } }
                    }
                  }
                }
              }
            }
            """;

        OpenApiJsonNormalizer.NormalizeDocument(json).Should().Be(json);
    }
}
