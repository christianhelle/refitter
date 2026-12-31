using System.Text.RegularExpressions;

namespace Refitter.Core;

/// <summary>
/// Removes credentials from URLs embedded in text, so credentials passed in an OpenAPI document URL never
/// reach error messages, console output or build logs. Both the user-info of a URL and the values of
/// credential-bearing query parameters (such as a signed URL's signature or an API key) are removed.
/// </summary>
internal static class UriCredentialRedactor
{
    internal const string Placeholder = "***";

    internal const string Pattern = @"(?<scheme>[a-zA-Z][a-zA-Z0-9+.\-]*:(?:\\?/){2})[^/?#\r\n""<>]*@";

    internal const string TimedOutMessage = "<message redacted>";

    // The authority of a URL runs from "://" to the next '/', '?', '#', newline, double quote or angle
    // bracket. Whitespace is allowed because Uri accepts raw spaces and tabs in user-info. JSON may escape
    // each slash as "\/", so ":\/\/" starts an authority too. Apostrophes are valid in user-info, so they do
    // not end it. The user-info ends at the last '@' within the authority, so an unencoded '@' in a password
    // is redacted too
    private static readonly Regex UserInfo = new(Pattern, RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

    // A query parameter name and value, introduced by the '?' that starts a query or the '&' that starts the
    // next parameter. The value ends at the next parameter, a fragment, whitespace, or a delimiter of the text
    // the URL is embedded in
    internal const string QueryPattern =
        @"(?<separator>[?&])(?<name>[A-Za-z0-9_.\-\[\]~%]+)=(?<value>[^&#\s""<>]*)";

    private static readonly Regex QueryCredentials =
        new(QueryPattern, RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

    // Query parameter names that carry a credential. A name is split into its words so that "X-Amz-Signature",
    // "access_token" and "apiKey" all match while "monkey" and "api-version" do not
    private static readonly HashSet<string> CredentialWords = new(StringComparer.OrdinalIgnoreCase)
    {
        "sig",
        "signature",
        "token",
        "secret",
        "password",
        "passwd",
        "pwd",
        "key",
        "apikey",
        "credential",
        "credentials",
        "auth",
        "authorization",
        "bearer",
        "code",
    };

    private static readonly char[] NameSeparators = ['_', '-', '.', '[', ']'];

    /// <summary>
    /// Returns <paramref name="text"/> with the user-info and credential-bearing query values of every URL
    /// replaced by <c>***</c>. Returns the same instance when no URL in the text carries a credential.
    /// </summary>
    /// <param name="text">The text to redact.</param>
    /// <returns>The text without URL credentials.</returns>
    public static string Redact(string text) => Redact(text, UserInfo);

    // The whole text is withheld when matching times out, since it may still contain credentials
    internal static string Redact(string text, Regex userInfo)
    {
        if (string.IsNullOrEmpty(text) ||
            (text.IndexOf("://", StringComparison.Ordinal) < 0 && text.IndexOf(@":\/\/", StringComparison.Ordinal) < 0))
        {
            return text;
        }

        try
        {
            var redacted = userInfo.IsMatch(text)
                ? userInfo.Replace(text, "${scheme}" + Placeholder + "@")
                : text;

            if (!QueryCredentials.IsMatch(redacted))
                return redacted;

            var withoutQueryCredentials = QueryCredentials.Replace(
                redacted,
                match => IsWithinUrl(redacted, match.Index) ? RedactQueryValue(match) : match.Value);
            return string.Equals(withoutQueryCredentials, redacted, StringComparison.Ordinal)
                ? redacted
                : withoutQueryCredentials;
        }
        catch (RegexMatchTimeoutException)
        {
            return TimedOutMessage;
        }
    }

    // A query parameter is only redacted when the text before it is a URL, so prose such as
    // "Example ?code=200" is left alone
    private static bool IsWithinUrl(string text, int index)
    {
        var start = index;
        while (start > 0 &&
               !char.IsWhiteSpace(text[start - 1]) &&
               text[start - 1] is not '"' and not '<' and not '>' and not '\'' and not '(' and not '[')
        {
            start--;
        }

        var candidate = text.Substring(start, index - start);
        return candidate.IndexOf("://", StringComparison.Ordinal) >= 0 ||
               candidate.IndexOf(@":\/\/", StringComparison.Ordinal) >= 0;
    }

    private static string RedactQueryValue(Match match)
    {
        var name = match.Groups["name"].Value;
        return IsCredentialName(Decode(name))
            ? match.Groups["separator"].Value + name + "=" + Placeholder
            : match.Value;
    }

    // "%74oken" and "token" name the same parameter, so the name is decoded for classification only and the
    // original spelling is kept in the output
    private static string Decode(string name)
    {
        try
        {
            return Uri.UnescapeDataString(name);
        }
        catch (UriFormatException)
        {
            return name;
        }
    }

    internal static bool IsCredentialName(string name)
    {
        if (string.IsNullOrEmpty(name))
            return false;

        if (CredentialWords.Contains(name))
            return true;

        return name
            .Split(NameSeparators, StringSplitOptions.RemoveEmptyEntries)
            .Any(CredentialWords.Contains);
    }
}
