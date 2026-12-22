using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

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

            if (character == '\r' && (i + 1 >= source.Length || source[i + 1] != '\n'))
            {
                escaped ??= new StringBuilder(source.Length + 8).Append(source, 0, i);
                escaped.Append('\n');
                backslashes = 0;
                continue;
            }

            if (escaped != null)
                escaped.Append(character);
            backslashes = 0;
        }

        return escaped?.ToString() ?? text;
    }

    /// <summary>
    /// Re-sanitizes generated XML documentation lines after any post-generation rewriting, such as removing
    /// redundant namespace prefixes, which can otherwise join an escaped opener with a preceding backslash.
    /// </summary>
    public static string EscapeGeneratedXmlDocumentation(string code)
    {
        var trivia = CSharpSyntaxTree.ParseText(code)
            .GetRoot()
            .DescendantTrivia()
            .Where(item => item.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia))
            .Select(item => (item.Span.Start, item.Span.Length))
            .OrderByDescending(item => item.Start)
            .ToList();
        if (trivia.Count == 0)
            return code;

        var builder = new StringBuilder(code);
        foreach (var (start, length) in trivia)
        {
            var block = builder.ToString(start, length);
            var escaped = EscapeDocumentationBlock(block);
            builder.Remove(start, length).Insert(start, escaped);
        }

        return builder.ToString();
    }

    private static string EscapeDocumentationBlock(string block)
    {
        var lines = block.Split('\n');
        for (var i = 0; i < lines.Length; i++)
        {
            var line = lines[i];
            var carriageReturn = line.EndsWith('\r') ? "\r" : string.Empty;
            var content = carriageReturn.Length > 0 ? line.Substring(0, line.Length - 1) : line;
            lines[i] = (Escape(content) ?? content) + carriageReturn;
        }

        return string.Join("\n", lines);
    }
}
