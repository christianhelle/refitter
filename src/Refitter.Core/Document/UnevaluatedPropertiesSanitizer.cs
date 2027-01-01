using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;

namespace Refitter.Core;

/// <summary>
/// JSON Schema 2020-12, used by OpenAPI 3.1, closes an object with <c>unevaluatedProperties: false</c>.
/// NJsonSchema reads only <c>additionalProperties</c>, so a document closed with the newer keyword would
/// otherwise generate a DTO with JsonExtensionData that serializes undeclared fields. For a plain schema
/// object the closure translates directly to <c>additionalProperties: false</c>.
/// </summary>
internal static class UnevaluatedPropertiesSanitizer
{
    // Finds candidate objects. A \u escape could spell a property name the scan cannot see,
    // so documents with one are always parsed. The boolean is matched in any case because the YAML conversion
    // writes the YAML 1.2 spellings True and FALSE as they appear.
    private static readonly Regex CandidateRegex = new(
        @"""unevaluatedProperties""\s*:\s*""?(?i:false)|\\u",
        RegexOptions.Compiled,
        TimeSpan.FromSeconds(5));

    public static bool IsCandidate(string json) => CandidateRegex.IsMatch(json);

    public static bool Rewrite(JContainer document) => SanitizerJson.RewriteProperties(document, TryConvert);

    private static bool TryConvert(JProperty property)
    {
        if (property.Name != "unevaluatedProperties" ||
            property.Parent is not JObject schema ||
            !IsFalse(property.Value) ||
            NamedMapEntries.IsEntry(property) ||
            NamedMapEntries.IsInsideLiteralValue(property) ||
            schema.ContainsKey("additionalProperties"))
            return false;

        schema["additionalProperties"] = false;
        property.Remove();
        return true;
    }

    private static bool IsFalse(object? value) =>
        value is bool boolean
            ? !boolean
            : value is string text && text.Equals("false", StringComparison.OrdinalIgnoreCase) ||
              value is JValue { Type: JTokenType.Boolean } booleanValue && !(bool)booleanValue.Value! ||
              value is JValue { Type: JTokenType.String } stringValue &&
              ((string)stringValue.Value!).Equals("false", StringComparison.OrdinalIgnoreCase);
}
