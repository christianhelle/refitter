using System.Text;

namespace Refitter.Core;

/// <summary>
/// Makes OpenAPI documentation text inert as Markdown. DocFX parses generated XML documentation as
/// Markdown, so an unescaped <c>[</c> can turn attacker-supplied text into a DocFX <c>[!INCLUDE]</c>
/// directive that reads a local file, or into a link with an active <c>javascript:</c> destination.
/// Escaping the opener keeps the text readable while removing the Markdown construct. The transform is
/// idempotent so the stored OpenAPI text can still be reused across generation passes.
/// </summary>
internal static class MarkdownDocumentationSanitizer
{
    public static string? Escape(string? text)
    {
        if (string.IsNullOrEmpty(text))
            return text;

        var source = text!;
        StringBuilder? escaped = null;
        var backslashes = 0;
        for (var i = 0; i < source.Length; i++)
        {
            var character = source[i];
            if (character == '\\')
            {
                backslashes++;
                if (escaped != null)
                    escaped.Append(character);
                continue;
            }

            if (character == '[' && backslashes % 2 == 0)
            {
                escaped ??= new StringBuilder(source.Length + 8).Append(source, 0, i);
                escaped.Append('\\');
            }

            if (escaped != null)
                escaped.Append(character);
            backslashes = 0;
        }

        return escaped?.ToString() ?? text;
    }
}
