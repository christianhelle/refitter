using System.Text.RegularExpressions;

namespace Refitter.Core;

/// <summary>
/// Removes the user-info (user name and password) from URLs embedded in text, so credentials passed in an
/// OpenAPI document URL never reach error messages, console output or build logs.
/// </summary>
internal static class UriCredentialRedactor
{
    internal const string Placeholder = "***";

    // The authority of a URL runs from "://" to the next '/', '?', '#', whitespace or quote. The user-info
    // ends at the last '@' within it, so an unencoded '@' in a password is redacted too
    private static readonly Regex UserInfo = new(
        @"(?<scheme>\b[a-zA-Z][a-zA-Z0-9+.\-]*://)[^/?#\s""'<>]*@",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    /// <summary>
    /// Returns <paramref name="text"/> with the user-info of every URL replaced by <c>***</c>. Returns the same
    /// instance when no URL in the text carries user-info.
    /// </summary>
    /// <param name="text">The text to redact.</param>
    /// <returns>The text without URL credentials.</returns>
    public static string Redact(string text)
    {
        if (string.IsNullOrEmpty(text) || text.IndexOf("://", StringComparison.Ordinal) < 0)
            return text;

        try
        {
            return UserInfo.IsMatch(text)
                ? UserInfo.Replace(text, "${scheme}" + Placeholder + "@")
                : text;
        }
        catch (RegexMatchTimeoutException)
        {
            return "<message redacted>";
        }
    }
}
