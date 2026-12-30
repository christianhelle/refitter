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
        var directives = tree.GetRoot()
            .DescendantTrivia()
            .Select(trivia => trivia.GetStructure())
            .OfType<DirectiveTriviaSyntax>()
            .ToArray();
        // Rewriting files with conditional compilation is unsafe because only one branch is
        // tokenized, and directives inside text can shift branch boundaries between builds.
        if (directives.Any(IsConditionalDirective))
            return contracts;

        var text = tree.GetText();
        var removalSpans = tree.GetRoot()
            .DescendantNodes()
            .OfType<BaseTypeDeclarationSyntax>()
            .Where(declaration => referencedIdentifiers.Contains(declaration.Identifier.ValueText))
            .SelectMany(declaration => declaration.AttributeLists)
            .Where(IsSystemObsoleteAttributeList)
            .Select(attributeList => TryGetLineRemovalSpan(text, attributeList.Span))
            .Where(span => span.HasValue && !directives.Any(directive => directive.Span.IntersectsWith(span.Value)))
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

    private static bool IsConditionalDirective(DirectiveTriviaSyntax directive)
    {
        switch (directive)
        {
            case IfDirectiveTriviaSyntax:
            case ElifDirectiveTriviaSyntax:
            case ElseDirectiveTriviaSyntax:
            case EndIfDirectiveTriviaSyntax:
            case DefineDirectiveTriviaSyntax:
            case UndefDirectiveTriviaSyntax:
                return true;
            default:
                return false;
        }
    }

    private static TextSpan? TryGetLineRemovalSpan(SourceText text, TextSpan attributeSpan)
    {
        var startLine = text.Lines.GetLineFromPosition(attributeSpan.Start);
        if (!IsWhitespace(text, startLine.Start, attributeSpan.Start))
        {
            return null;
        }

        var endLine = text.Lines.GetLineFromPosition(attributeSpan.End - 1);
        if (!IsWhitespace(text, attributeSpan.End, endLine.End))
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
