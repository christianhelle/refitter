using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using NSwag;

namespace Refitter.Core;

/// <summary>
/// Refit's URL-encoded body and deepObject query serializers enumerate the runtime object's public
/// properties, so a consumer subtype of a generated DTO can add undeclared fields (GHSA-cq39-jjrc-r4h4,
/// GHSA-hh49-wg4v-47vv). Sealing DTO types that Refit serializes by reflection keeps the declared schema boundary.
/// </summary>
internal sealed class ReflectionSerializedContractSealer(CustomCSharpClientGenerator generator)
    : IContractsPostProcessor
{
    public string Process(OpenApiDocument document, RefitGeneratorSettings settings, string contracts)
    {
        var typeNames = GetReflectionSerializedTypeNames(document, generator);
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

    internal static HashSet<string> GetReflectionSerializedTypeNames(
        OpenApiDocument document,
        CustomCSharpClientGenerator generator)
    {
        var typeNames = new HashSet<string>(StringComparer.Ordinal);
        foreach (var pathItem in document.Paths.Values.Where(pathItem => pathItem != null))
        {
            var pathParameters = pathItem.Parameters ?? [];
            foreach (var operation in pathItem.Values.Where(operation => operation != null))
            {
                if (GetUrlEncodedSchema(operation) is { } schema)
                    AddTypeName(typeNames, schema, generator);

                foreach (var parameter in pathParameters.Concat(operation.ActualParameters))
                {
                    if (parameter.Kind == OpenApiParameterKind.Query &&
                        parameter.Style == OpenApiParameterStyle.DeepObject)
                        AddTypeName(typeNames, parameter.ActualSchema, generator);
                }
            }
        }

        return typeNames;
    }

    internal static HashSet<string> GetJsonBodyTypeNames(
        OpenApiDocument document,
        CustomCSharpClientGenerator generator)
    {
        var typeNames = new HashSet<string>(StringComparer.Ordinal);
        var visited = new HashSet<NJsonSchema.JsonSchema>(JsonSchemaReferenceComparer.Instance);
        foreach (var pathItem in document.Paths.Values.Where(pathItem => pathItem != null))
        {
            var pathParameters = pathItem.Parameters ?? [];
            foreach (var operation in pathItem.Values.Where(operation => operation != null))
            {
                if (operation.ActualRequestBody?.Content is { } requestContent)
                {
                    foreach (var content in requestContent)
                    {
                        if (IsJsonMediaType(content.Key))
                            CollectJsonSchemaTypeNames(content.Value?.Schema, generator, typeNames, visited);
                    }
                }

                foreach (var response in operation.ActualResponses.Values)
                {
                    foreach (var content in response.Content)
                    {
                        if (IsJsonMediaType(content.Key))
                            CollectJsonSchemaTypeNames(content.Value?.Schema, generator, typeNames, visited);
                    }
                }

                if (operation.ActualRequestBody is null)
                {
                    foreach (var parameter in pathParameters.Concat(operation.ActualParameters))
                    {
                        if (parameter.Kind == OpenApiParameterKind.Body)
                            CollectJsonSchemaTypeNames(parameter.ActualSchema, generator, typeNames, visited);
                    }
                }
            }
        }

        return typeNames;
    }

    private static void CollectJsonSchemaTypeNames(
        NJsonSchema.JsonSchema? schema,
        CustomCSharpClientGenerator generator,
        HashSet<string> typeNames,
        HashSet<NJsonSchema.JsonSchema> visited)
    {
        if (schema is null)
            return;

        var actual = schema.ActualSchema;
        if (actual is null || !visited.Add(actual))
            return;

        if (generator.GetTypeName(actual) is { Length: > 0 } typeName)
            typeNames.Add(typeName);

        CollectJsonSchemaTypeNames(actual.AdditionalItemsSchema, generator, typeNames, visited);
        CollectJsonSchemaTypeNames(actual.AdditionalPropertiesSchema, generator, typeNames, visited);
        CollectJsonSchemaTypeNames(actual.Item, generator, typeNames, visited);
        CollectJsonSchemaTypeNames(actual.Not, generator, typeNames, visited);
        foreach (var item in actual.Items)
            CollectJsonSchemaTypeNames(item, generator, typeNames, visited);
        foreach (var property in actual.Properties.Values)
            CollectJsonSchemaTypeNames(property, generator, typeNames, visited);
        foreach (var property in actual.PatternProperties.Values)
            CollectJsonSchemaTypeNames(property, generator, typeNames, visited);
        foreach (var subSchema in actual.AllOf)
            CollectJsonSchemaTypeNames(subSchema, generator, typeNames, visited);
        foreach (var subSchema in actual.OneOf)
            CollectJsonSchemaTypeNames(subSchema, generator, typeNames, visited);
        foreach (var subSchema in actual.AnyOf)
            CollectJsonSchemaTypeNames(subSchema, generator, typeNames, visited);
        foreach (var definition in actual.Definitions.Values)
            CollectJsonSchemaTypeNames(definition, generator, typeNames, visited);
    }

    private static NJsonSchema.JsonSchema? GetUrlEncodedSchema(OpenApiOperation operation)
    {
        var content = operation.RequestBody?.Content;
        if (content is not { Count: > 0 })
            return null;

        // Match NSwag's selection: JSON wins when offered, otherwise the first media type is used.
        var selected = content.Keys.FirstOrDefault(IsJson) ?? content.Keys.First();
        return IsUrlEncoded(selected) ? content[selected]?.Schema : null;
    }

    private static void AddTypeName(
        HashSet<string> typeNames,
        NJsonSchema.JsonSchema schema,
        CustomCSharpClientGenerator generator)
    {
        if (generator.GetTypeName(schema.ActualSchema) is { Length: > 0 } typeName)
            typeNames.Add(typeName);
    }

    private static bool IsJson(string contentType) =>
        MediaType(contentType).Equals("application/json", StringComparison.OrdinalIgnoreCase);

    private static bool IsJsonMediaType(string contentType)
    {
        var mediaType = MediaType(contentType);
        return mediaType.Equals("application/json", StringComparison.OrdinalIgnoreCase) ||
               mediaType.EndsWith("+json", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsUrlEncoded(string contentType) =>
        MediaType(contentType).Equals("application/x-www-form-urlencoded", StringComparison.OrdinalIgnoreCase);

    private static string MediaType(string contentType) =>
        contentType.Split(';')[0].Trim();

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
