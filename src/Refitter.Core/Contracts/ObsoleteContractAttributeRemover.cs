using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace Refitter.Core;

/// <summary>
/// Removes <c>[System.Obsolete]</c> from deprecated contract types that the generated Refit interfaces use.
/// The contracts suppress CS0612, but the interfaces and the stubs Refit's source generator emits for them
/// cannot, so builds with TreatWarningsAsErrors would fail (#1278).
/// </summary>
internal static class ObsoleteContractAttributeRemover
{
    public static string Remove(string contracts, IEnumerable<string> interfaceCode)
    {
        // Names in syntax only, so route templates, header values and comments don't count as usages
        var referencedIdentifiers = new HashSet<string>(
            interfaceCode
                .SelectMany(code => CSharpSyntaxTree.ParseText(code).GetRoot().DescendantNodes())
                .OfType<SimpleNameSyntax>()
                .Select(name => name.Identifier.ValueText),
            StringComparer.Ordinal);

        if (referencedIdentifiers.Count == 0)
            return contracts;

        var tree = CSharpSyntaxTree.ParseText(contracts);
        var text = tree.GetText();
        var removalSpans = FindObsoleteAttributeRemovalSpans(tree.GetRoot(), 0, text, referencedIdentifiers)
            .OrderBy(span => span.Start)
            .ToArray();

        if (removalSpans.Length == 0)
            return contracts;

        var result = new StringBuilder(contracts.Length);
        var position = 0;
        foreach (var span in removalSpans)
        {
            if (span.Start < position)
                continue;

            result.Append(text.ToString(TextSpan.FromBounds(position, span.Start)));
            position = span.End;
        }

        result.Append(text.ToString(TextSpan.FromBounds(position, text.Length)));
        return result.ToString();
    }

    private static bool IsSystemObsoleteAttributeList(AttributeListSyntax attributeList) =>
        attributeList.Target is null &&
        attributeList.Attributes.Count == 1 &&
        attributeList.Attributes[0].Name.ToString() == "System.Obsolete";

    private static IEnumerable<TextSpan> FindObsoleteAttributeRemovalSpans(
        SyntaxNode root,
        int offset,
        SourceText text,
        HashSet<string> referencedIdentifiers)
    {
        foreach (var declaration in root.DescendantNodes().OfType<BaseTypeDeclarationSyntax>())
        {
            if (!referencedIdentifiers.Contains(declaration.Identifier.ValueText))
                continue;

            foreach (var attributeList in declaration.AttributeLists.Where(IsSystemObsoleteAttributeList))
            {
                var span = TryGetLineRemovalSpan(text, attributeList.Span, offset);
                if (span.HasValue)
                    yield return span.Value;
            }
        }

        foreach (var trivia in root.DescendantTrivia())
        {
            if (!trivia.IsKind(SyntaxKind.DisabledTextTrivia))
                continue;

            var disabledRoot = CSharpSyntaxTree.ParseText(trivia.ToString()).GetRoot();
            foreach (var span in FindObsoleteAttributeRemovalSpans(
                disabledRoot,
                offset + trivia.SpanStart,
                text,
                referencedIdentifiers))
            {
                yield return span;
            }
        }
    }

    private static TextSpan? TryGetLineRemovalSpan(SourceText text, TextSpan attributeSpan, int offset)
    {
        var startPosition = offset + attributeSpan.Start;
        var endPosition = offset + attributeSpan.End;
        var startLine = text.Lines.GetLineFromPosition(startPosition);
        if (!IsWhitespace(text, startLine.Start, startPosition))
        {
            return null;
        }

        var endLine = text.Lines.GetLineFromPosition(endPosition - 1);
        if (!IsWhitespace(text, endPosition, endLine.End))
        {
            return null;
        }

        return TextSpan.FromBounds(startLine.Start, endLine.EndIncludingLineBreak);
    }

    private static bool IsWhitespace(SourceText text, int start, int end)
    {
        for (var i = start; i < end; i++)
        {
            var c = text[i];
            if (c != ' ' && c != '\t')
                return false;
        }

        return true;
    }
}
