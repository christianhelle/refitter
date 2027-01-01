using Newtonsoft.Json.Linq;

namespace Refitter.Core;

/// <summary>
/// Shared helpers for sanitizers that translate boolean JSON Schema keywords into the form NJsonSchema reads.
/// </summary>
internal static class SchemaKeywordSanitizer
{
    public static bool Rewrite(JContainer document, Func<JProperty, bool> tryConvert) =>
        SanitizerJson.RewriteProperties(document, tryConvert);

    public static bool TryGetBoolean(JToken token, out bool value)
    {
        if (token is JValue { Value: bool boolean })
        {
            value = boolean;
            return true;
        }

        if (token is JValue { Value: string text })
        {
            if (text.Equals("true", StringComparison.OrdinalIgnoreCase))
            {
                value = true;
                return true;
            }

            if (text.Equals("false", StringComparison.OrdinalIgnoreCase))
            {
                value = false;
                return true;
            }
        }

        value = false;
        return false;
    }
}
