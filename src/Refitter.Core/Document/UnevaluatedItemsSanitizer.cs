using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;

namespace Refitter.Core;

/// <summary>
/// JSON Schema 2020-12, used by OpenAPI 3.1, can close an array with <c>unevaluatedItems: false</c>.
/// NJsonSchema does not read the keyword, so an array without <c>items</c> would generate an unconstrained
/// item type. When nothing has evaluated the items, closing it is equivalent to forbidding every item; this
/// rewrites the array to an <c>items</c> schema for a closed empty object so the item type is generated as a
/// DTO instead of widening to <c>object</c>.
/// </summary>
internal static class UnevaluatedItemsSanitizer
{
    // Finds candidate objects. A \u escape could spell a property name the scan cannot see,
    // so documents with one are always parsed. The boolean is matched in any case because the YAML conversion
    // writes the YAML 1.2 spellings True and FALSE as they appear.
    private static readonly Regex CandidateRegex = new(
        @"""unevaluatedItems""\s*:\s*""?(?i:false)|\\u",
        RegexOptions.Compiled,
        TimeSpan.FromSeconds(5));

    public static bool IsCandidate(string json) => CandidateRegex.IsMatch(json);

    public static bool Rewrite(JContainer document) => SanitizerJson.RewriteProperties(document, TryConvert);

    private static bool TryConvert(JProperty property)
    {
        if (property.Name != "unevaluatedItems" ||
            property.Parent is not JObject schema ||
            !IsFalse(property.Value) ||
            NamedMapEntries.IsEntry(property) ||
            NamedMapEntries.IsInsideLiteralValue(property) ||
            schema.ContainsKey("items") ||
            schema.ContainsKey("prefixItems") ||
            !IsArrayType(schema["type"]))
            return false;

        property.Remove();
        schema["items"] = new JObject
        {
            ["type"] = "object",
            ["additionalProperties"] = false,
        };
        return true;
    }

    private static bool IsFalse(JToken token) =>
        token.Type == JTokenType.Boolean
            ? !(bool)token!
            : token.Type == JTokenType.String &&
              ((string)token!).Equals("false", StringComparison.OrdinalIgnoreCase);

    private static bool IsArrayType(JToken? type) => type switch
    {
        JValue { Value: "array" } => true,
        JArray types => types.Any(t => t is JValue { Value: "array" }),
        _ => false,
    };
}
