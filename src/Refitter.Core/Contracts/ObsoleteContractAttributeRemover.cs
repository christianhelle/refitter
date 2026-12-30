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
        var removalSpans = tree.GetRoot()
            .DescendantNodes()
            .OfType<BaseTypeDeclarationSyntax>()
            .Where(declaration => referencedIdentifiers.Contains(declaration.Identifier.ValueText))
            .SelectMany(declaration => declaration.AttributeLists)
            .Where(IsSystemObsoleteAttributeList)
            .Select(attributeList => TryGetLineRemovalSpan(text, attributeList))
            .Where(span => span.HasValue)
            .Select(span => span!.Value)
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

    private static TextSpan? TryGetLineRemovalSpan(SourceText text, AttributeListSyntax attributeList)
    {
        var startLine = text.Lines.GetLineFromPosition(attributeList.SpanStart);
        var endPosition = attributeList.Span.End;
        if (!IsWhitespace(text, startLine.Start, attributeList.SpanStart))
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
