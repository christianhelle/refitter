using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using NSwag;

namespace Refitter.Core;

/// <summary>
/// Rewrites the pre-System.Text.Json-10 directional property markers into a normal property plus an
/// internal shadow property. System.Text.Json 8 and 9 support <c>JsonInclude</c> and
/// <c>JsonIgnore(WhenWritingDefault)</c>, which express both directions without a property converter
/// that cannot omit a property once its name has already been written.
/// </summary>
internal sealed class ReadOnlyWriteOnlyContractRewriter : IContractsPostProcessor
{
    private const decimal DirectionalIgnoreVersion = 10.0m;

    private const string ReadOnlyMarker = ReadOnlyWriteOnlyAttributeFactory.ReadOnlyMarker;
    private const string WriteOnlyMarker = ReadOnlyWriteOnlyAttributeFactory.WriteOnlyMarker;
    private const string WriteOnlyConverter = ReadOnlyWriteOnlyAttributeFactory.WriteOnlyConverter;
    private const string WriteOnlyDateFormatConverter = ReadOnlyWriteOnlyAttributeFactory.WriteOnlyDateFormatConverter;

    private const string JsonIgnoreAttribute = "System.Text.Json.Serialization.JsonIgnore";
    private const string JsonIncludeAttribute = "System.Text.Json.Serialization.JsonInclude";
    private const string JsonPropertyNameAttribute = "System.Text.Json.Serialization.JsonPropertyName";
    private const string JsonConverterAttribute = "System.Text.Json.Serialization.JsonConverter";
    private const string JsonNumberHandlingAttribute = "System.Text.Json.Serialization.JsonNumberHandling";
    private const string WhenWritingDefault =
        "System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)";

    public string Process(OpenApiDocument document, RefitGeneratorSettings settings, string contracts)
    {
        var jsonLibraryVersion = settings.CodeGeneratorSettings?.JsonLibraryVersion ?? 8.0m;
        if (jsonLibraryVersion >= DirectionalIgnoreVersion ||
            (!contracts.Contains(ReadOnlyMarker, StringComparison.Ordinal) &&
             !contracts.Contains(WriteOnlyMarker, StringComparison.Ordinal)))
        {
            return contracts;
        }

        var root = CSharpSyntaxTree.ParseText(contracts).GetCompilationUnitRoot();
        var usedNames = new HashSet<string>(
            root.DescendantTokens()
                .Where(token => token.IsKind(SyntaxKind.IdentifierToken))
                .Select(token => token.ValueText),
            StringComparer.Ordinal);
        var newLine = contracts.Contains("\r\n", StringComparison.Ordinal) ? "\r\n" : "\n";
        var rewritten = new DirectionalPropertyRewriter(usedNames, newLine).Visit(root);
        return rewritten?.ToFullString() ?? contracts;
    }

    private sealed class DirectionalPropertyRewriter(
        HashSet<string> usedNames,
        string newLine) : CSharpSyntaxRewriter
    {
        public override SyntaxNode? VisitClassDeclaration(ClassDeclarationSyntax node) =>
            node.WithMembers(RewriteMembers(node.Members));

        public override SyntaxNode? VisitRecordDeclaration(RecordDeclarationSyntax node) =>
            node.WithMembers(RewriteMembers(node.Members));

        public override SyntaxNode? VisitStructDeclaration(StructDeclarationSyntax node) =>
            node.WithMembers(RewriteMembers(node.Members));

        private SyntaxList<MemberDeclarationSyntax> RewriteMembers(SyntaxList<MemberDeclarationSyntax> members)
        {
            var rewritten = new List<MemberDeclarationSyntax>(members.Count);
            foreach (var member in members)
            {
                if (member is PropertyDeclarationSyntax property &&
                    TryRewriteProperty(property, out var updatedProperty, out var surrogate))
                {
                    rewritten.Add(updatedProperty);
                    rewritten.Add(surrogate);
                }
                else if (member is TypeDeclarationSyntax nestedType)
                {
                    rewritten.Add((MemberDeclarationSyntax)Visit(nestedType)!);
                }
                else
                {
                    rewritten.Add(member);
                }
            }

            return SyntaxFactory.List(rewritten);
        }

        private bool TryRewriteProperty(
            PropertyDeclarationSyntax property,
            out PropertyDeclarationSyntax updatedProperty,
            out PropertyDeclarationSyntax surrogate)
        {
            var isReadOnly = HasAttribute(property, ReadOnlyMarker);
            var isWriteOnly = HasAttribute(property, WriteOnlyMarker);
            if (!isReadOnly && !isWriteOnly)
            {
                updatedProperty = property;
                surrogate = null!;
                return false;
            }

            var originalAttributes = property.AttributeLists
                .SelectMany(list => list.Attributes)
                .ToList();
            var propertyNameAttributes = FilterAttributes(originalAttributes, JsonPropertyNameAttribute);
            var converterAttributes = FilterAttributes(originalAttributes, JsonConverterAttribute);
            var numberHandlingAttributes = FilterAttributes(originalAttributes, JsonNumberHandlingAttribute);
            var indent = GetIndentation(property);
            var surrogateName = CreateSurrogateName(property);
            var propertyType = property.Type.WithoutTrivia().ToString();
            var propertyIdentifier = property.Identifier.WithoutTrivia().ToString();

            updatedProperty = RewriteMainProperty(property);

            var attributes = new List<string>();
            attributes.Add($"[{JsonIncludeAttribute}]");
            attributes.AddRange(propertyNameAttributes.Select(attribute => $"[{attribute}]"));
            attributes.AddRange(numberHandlingAttributes.Select(attribute => $"[{attribute}]"));

            if (isReadOnly)
            {
                attributes.AddRange(converterAttributes.Select(attribute => $"[{attribute}]"));
                attributes.Add($"[{WhenWritingDefault}]");
                var setterKeyword = HasInitAccessor(property) ? "init" : "set";
                surrogate = CreateSurrogateProperty(
                    indent,
                    attributes,
                    $"internal {propertyType} {surrogateName} {{ get => default!; {setterKeyword} => {propertyIdentifier} = value; }}");
            }
            else
            {
                if (converterAttributes.Any(IsDateFormatConverterAttribute))
                {
                    attributes.Add($"[{JsonConverterAttribute}(typeof({WriteOnlyDateFormatConverter}))]");
                }
                else if (converterAttributes.Count > 0)
                {
                    attributes.AddRange(converterAttributes.Select(attribute => $"[{attribute}]"));
                }
                else
                {
                    attributes.Add($"[{JsonConverterAttribute}(typeof({WriteOnlyConverter}<{propertyType}>))]");
                }

                surrogate = CreateSurrogateProperty(
                    indent,
                    attributes,
                    $"internal {propertyType} {surrogateName} {{ get => {propertyIdentifier}; set {{ }} }}");
            }

            return true;
        }

        private PropertyDeclarationSyntax RewriteMainProperty(PropertyDeclarationSyntax property)
        {
            var lists = new List<AttributeListSyntax>();
            foreach (var list in property.AttributeLists)
            {
                var attributes = new List<AttributeSyntax>();
                foreach (var attribute in list.Attributes)
                {
                    if (IsAttribute(attribute, ReadOnlyMarker) || IsAttribute(attribute, WriteOnlyMarker))
                    {
                        attributes.Add(
                            SyntaxFactory.Attribute(SyntaxFactory.ParseName(JsonIgnoreAttribute)));
                        continue;
                    }

                    if (IsAttribute(attribute, JsonConverterAttribute))
                        continue;

                    attributes.Add(attribute);
                }

                if (attributes.Count > 0)
                {
                    lists.Add(list.WithAttributes(SyntaxFactory.SeparatedList(attributes)));
                }
            }

            return property.WithAttributeLists(SyntaxFactory.List(lists));
        }

        private PropertyDeclarationSyntax CreateSurrogateProperty(
            string indent,
            IReadOnlyList<string> attributes,
            string declaration)
        {
            var attributeLines = string.Join(
                newLine,
                attributes.Select(attribute => indent + attribute));
            var text = newLine + attributeLines + newLine + indent + declaration + newLine;
            return (PropertyDeclarationSyntax)SyntaxFactory.ParseMemberDeclaration(text)!;
        }

        private string CreateSurrogateName(PropertyDeclarationSyntax property)
        {
            var baseName = property.Identifier.ValueText + "RefitterJson";
            var candidate = baseName;
            var suffix = 2;
            while (!usedNames.Add(candidate))
                candidate = baseName + suffix++;
            return candidate;
        }

        private static bool HasAttribute(PropertyDeclarationSyntax property, string name) =>
            property.AttributeLists
                .SelectMany(list => list.Attributes)
                .Any(attribute => IsAttribute(attribute, name));

        private static List<string> FilterAttributes(
            IEnumerable<AttributeSyntax> attributes,
            string name) =>
            attributes
                .Where(attribute => IsAttribute(attribute, name))
                .Select(attribute => attribute.WithoutTrivia().ToString())
                .ToList();

        private static bool IsAttribute(AttributeSyntax attribute, string name)
        {
            var attributeName = attribute.Name.WithoutTrivia().ToString();
            return attributeName == name ||
                   attributeName.EndsWith("." + name, StringComparison.Ordinal);
        }

        private static bool IsDateFormatConverterAttribute(string attribute) =>
            attribute.Contains("JsonConverter(", StringComparison.Ordinal) &&
            attribute.Contains("DateFormatConverter", StringComparison.Ordinal);

        private static bool HasInitAccessor(PropertyDeclarationSyntax property) =>
            property.AccessorList?.Accessors.Any(accessor => accessor.IsKind(SyntaxKind.InitAccessorDeclaration)) == true;

        private static string GetIndentation(SyntaxNode node)
        {
            var indentation = string.Empty;
            foreach (var trivia in node.GetLeadingTrivia())
            {
                if (trivia.IsKind(SyntaxKind.WhitespaceTrivia))
                {
                    indentation = trivia.ToString();
                }
                else if (trivia.IsKind(SyntaxKind.EndOfLineTrivia))
                {
                    indentation = string.Empty;
                }
            }

            return indentation.Length == 0 ? "        " : indentation;
        }
    }
}
