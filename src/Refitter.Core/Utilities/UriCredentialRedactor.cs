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
    // bracket. Whitespace is allowed because Uri accepts raw spaces and tabs in user-info, but a diagnostic
    // can contain a URL followed by prose and an email address ("http://localhost:5000 contact
    // admin@example.com"), so candidates are checked by RedactUserInfo before they are treated as credentials.
    // JSON may escape each slash as "\/", so ":\/\/" starts an authority too. Apostrophes are valid in
    // user-info, so they do not end it. The user-info ends at the last '@' within the authority, so an
    // unencoded '@' in a password is redacted too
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
            var changed = false;
            var redacted = text;
            if (userInfo.IsMatch(text))
            {
                redacted = userInfo.Replace(text, match =>
                {
                    if (!TryRedactUserInfo(match, out var replacement))
                        return replacement;

                    changed = true;
                    return replacement;
                });
                if (!changed)
                    redacted = text;
            }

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

    private static bool TryRedactUserInfo(Match match, out string replacement)
    {
        var scheme = match.Groups["scheme"].Value;
        var authority = match.Value.Substring(scheme.Length, match.Value.Length - scheme.Length - 1);
        if (LooksLikeUrlFollowedByProse(authority))
        {
            replacement = match.Value;
            return false;
        }

        replacement = scheme + Placeholder + "@";
        return true;
    }

    // Whitespace is accepted in user-info, so only treat it as credentials when the text before it does not
    // look like a complete host:port that is already followed by more prose before an email address
    private static bool LooksLikeUrlFollowedByProse(string authority)
    {
        var firstWhitespace = IndexOfWhitespace(authority, 0);
        if (firstWhitespace < 0 || IndexOfWhitespace(authority, firstWhitespace + 1) < 0)
            return false;

        var prefix = authority.Substring(0, firstWhitespace);
        if (string.Equals(prefix, "localhost", StringComparison.OrdinalIgnoreCase))
            return true;

        var colon = prefix.IndexOf(':');
        if (colon > 0 && colon < prefix.Length - 1 && prefix.IndexOf(':', colon + 1) < 0)
        {
            var port = prefix.Substring(colon + 1);
            var allDigits = true;
            foreach (var character in port)
            {
                if (character < '0' || character > '9')
                {
                    allDigits = false;
                    break;
                }
            }

            if (allDigits)
                return true;
        }

        return prefix.IndexOf('.') > 0;
    }

    private static int IndexOfWhitespace(string value, int startIndex)
    {
        for (var i = startIndex; i < value.Length; i++)
        {
            if (char.IsWhiteSpace(value[i]))
                return i;
        }

        return -1;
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
