using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;

namespace Refitter.Core;

/// <summary>
/// JSON Schema 2020-12, and so OpenAPI 3.1, allows <c>items</c> to be a boolean schema. NJsonSchema reads
/// <c>items</c> as a schema object or an array of them, so a boolean fails the whole document load. A true
/// schema leaves an array of unconstrained items, so it is dropped before parsing. A false schema forbids
/// every item, so it is replaced by a closed empty object schema; NSwag then maps it to a generated DTO instead
/// of widening the item type to <c>object</c> and serializing undeclared runtime properties. Next to
/// <c>prefixItems</c> the boolean is still dropped because NSwag does not generate tuple item types.
/// </summary>
internal static class BooleanItemsSanitizer
{
    // Finds candidate objects. A \u escape could spell a property name the scan cannot see,
    // so documents with one are always parsed. The boolean is matched in any case because the YAML conversion
    // writes the YAML 1.2 spellings True and FALSE as they appear.
    private static readonly Regex CandidateRegex = new(
        @"""items""\s*:\s*""?(?i:true|false)|\\u",
        RegexOptions.Compiled,
        TimeSpan.FromSeconds(5));

    public static bool IsCandidate(string json) => CandidateRegex.IsMatch(json);

    public static bool Rewrite(JContainer document) => SanitizerJson.RewriteProperties(document, TryConvert);

    private static bool TryConvert(JProperty property)
    {
        // A YAML document is converted to JSON without types, so its booleans are written as strings, in whichever
        // YAML 1.2 spelling the document used ("true", "True", "TRUE"). None of them is a schema
        if (property.Name != "items" ||
            property.Value is not JValue value ||
            !TryGetBoolean(value.Value, out var isTrue) ||
            property.Parent is not JObject schema)
            return false;

        // A schema property called "items" is an entry of "properties", and its boolean is the property's schema
        if (NamedMapEntries.IsEntry(property))
            return false;

        // Literal data, like a default or an example, can hold an object that only looks like an array schema
        if (NamedMapEntries.IsInsideLiteralValue(property))
            return false;

        // Only an array schema has items. Anything else is literal data, like an example.
        if (!schema.ContainsKey("prefixItems") && !IsArrayType(schema["type"]))
            return false;

        if (!isTrue && !schema.ContainsKey("prefixItems"))
        {
            property.Value = ClosedEmptyObjectSchema;
            return true;
        }

        property.Remove();
        return true;
    }

    private static JObject ClosedEmptyObjectSchema => new()
    {
        ["type"] = "object",
        ["additionalProperties"] = false,
    };

    private static bool TryGetBoolean(object? value, out bool result)
    {
        if (value is bool boolean)
        {
            result = boolean;
            return true;
        }

        if (value is string text && text.Equals("true", StringComparison.OrdinalIgnoreCase))
        {
            result = true;
            return true;
        }

        if (value is string falseText && falseText.Equals("false", StringComparison.OrdinalIgnoreCase))
        {
            result = false;
            return true;
        }

        result = false;
        return false;
    }

    // OpenAPI 3.1 allows a list of types, so a nullable array is written as ["array", "null"]
    private static bool IsArrayType(JToken? type) => type switch
    {
        JValue { Value: "array" } => true,
        JArray types => types.Any(t => t is JValue { Value: "array" }),
        _ => false,
    };
}
