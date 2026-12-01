using System.Text.RegularExpressions;

namespace Refitter.Core;

/// <summary>
/// Removes the user-info (user name and password) from URLs embedded in text, so credentials passed in an
/// OpenAPI document URL never reach error messages, console output or build logs.
/// </summary>
internal static class UriCredentialRedactor
{
    internal const string Placeholder = "***";

    internal const string Pattern = @"(?<scheme>[a-zA-Z][a-zA-Z0-9+.\-]*:(?:\\?/){2})[^/?#\s""<>]*@";

    internal const string TimedOutMessage = "<message redacted>";

    // The authority of a URL runs from "://" to the next '/', '?', '#', whitespace, double quote or angle
    // bracket. JSON may escape each slash as "\/", so ":\/\/" starts an authority too. Apostrophes are valid
    // in user-info, so they do not end it. The user-info ends at the last '@' within the authority, so an
    // unencoded '@' in a password is redacted too
    private static readonly Regex UserInfo = new(Pattern, RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

    /// <summary>
    /// Returns <paramref name="text"/> with the user-info of every URL replaced by <c>***</c>. Returns the same
    /// instance when no URL in the text carries user-info.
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
            return userInfo.IsMatch(text)
                ? userInfo.Replace(text, "${scheme}" + Placeholder + "@")
                : text;
        }
        catch (RegexMatchTimeoutException)
        {
            return TimedOutMessage;
        }
    }
}
