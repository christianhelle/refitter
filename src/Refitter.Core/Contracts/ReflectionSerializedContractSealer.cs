using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using NSwag;

namespace Refitter.Core;

/// <summary>
/// Refit's URL-encoded body serializer enumerates the runtime object's public properties, so a consumer
/// subtype of a generated request DTO can add undeclared form fields (GHSA-cq39-jjrc-r4h4). Sealing DTO
/// types that Refit serializes by reflection keeps the declared schema boundary.
/// </summary>
internal sealed class ReflectionSerializedContractSealer(CustomCSharpClientGenerator generator)
    : IContractsPostProcessor
{
    public string Process(OpenApiDocument document, RefitGeneratorSettings settings, string contracts)
    {
        var typeNames = GetReflectionSerializedTypeNames(document);
        if (typeNames.Count == 0)
            return contracts;

        var root = CSharpSyntaxTree.ParseText(contracts).GetCompilationUnitRoot();
        var derivedTypeNames = new HashSet<string>(
            root.DescendantNodes()
                .OfType<TypeDeclarationSyntax>()
                .Select(GetBaseTypeName)
                .Where(name => !string.IsNullOrEmpty(name))!,
            StringComparer.Ordinal);
        typeNames.ExceptWith(derivedTypeNames);
        if (typeNames.Count == 0)
            return contracts;

        var rewritten = new SealingRewriter(typeNames).Visit(root);
        return rewritten!.ToFullString();
    }

    private HashSet<string> GetReflectionSerializedTypeNames(OpenApiDocument document)
    {
        var typeNames = new HashSet<string>(StringComparer.Ordinal);
        foreach (var operation in document.Paths.Values
                     .Where(pathItem => pathItem != null)
                     .SelectMany(pathItem => pathItem.Values)
                     .Where(operation => operation != null))
        {
            var contentMap = operation.RequestBody?.Content;
            if (contentMap is null)
                continue;

            foreach (var content in contentMap)
            {
                if (!IsUrlEncoded(content.Key) || content.Value?.Schema is not { } schema)
                    continue;

                if (generator.GetTypeName(schema.ActualSchema) is { Length: > 0 } typeName)
                    typeNames.Add(typeName);
            }
        }

        return typeNames;
    }

    private static bool IsUrlEncoded(string contentType) =>
        contentType
            .Split(';')[0]
            .Trim()
            .Equals("application/x-www-form-urlencoded", StringComparison.OrdinalIgnoreCase);

    private static string? GetBaseTypeName(TypeDeclarationSyntax declaration)
    {
        if (declaration.BaseList is not { Types.Count: > 0 } baseList)
            return null;

        return baseList.Types[0].Type switch
        {
            IdentifierNameSyntax identifier => identifier.Identifier.ValueText,
            QualifiedNameSyntax qualified => qualified.Right.Identifier.ValueText,
            AliasQualifiedNameSyntax aliasQualified => aliasQualified.Name.Identifier.ValueText,
            SimpleNameSyntax simple => simple.Identifier.ValueText,
            _ => null,
        };
    }

    private sealed class SealingRewriter(HashSet<string> typeNames) : CSharpSyntaxRewriter
    {
        public override SyntaxNode? VisitClassDeclaration(ClassDeclarationSyntax node)
        {
            var visited = (ClassDeclarationSyntax)base.VisitClassDeclaration(node)!;
            return typeNames.Contains(visited.Identifier.ValueText)
                ? AddSealedModifier(visited)
                : visited;
        }

        public override SyntaxNode? VisitRecordDeclaration(RecordDeclarationSyntax node)
        {
            var visited = (RecordDeclarationSyntax)base.VisitRecordDeclaration(node)!;
            return typeNames.Contains(visited.Identifier.ValueText)
                ? AddSealedModifier(visited)
                : visited;
        }

        private static T AddSealedModifier<T>(T declaration)
            where T : TypeDeclarationSyntax
        {
            if (declaration.Modifiers.Any(SyntaxKind.SealedKeyword))
                return declaration;

            var sealedModifier = SyntaxFactory.Token(SyntaxKind.SealedKeyword)
                .WithTrailingTrivia(SyntaxFactory.Space);
            return (T)declaration.WithModifiers(declaration.Modifiers.Add(sealedModifier));
        }
    }
}
