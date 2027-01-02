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
                CollectOperationJsonBodyTypes(
                    operation,
                    pathParameters,
                    generator,
                    typeNames,
                    visited);
            }
        }

        return typeNames;
    }

    private static void CollectOperationJsonBodyTypes(
        OpenApiOperation operation,
        IEnumerable<OpenApiParameter> pathParameters,
        CustomCSharpClientGenerator generator,
        HashSet<string> typeNames,
        HashSet<NJsonSchema.JsonSchema> visited)
    {
        if (operation.ActualRequestBody?.Content is { } requestContent)
            CollectRequestBodyJsonTypes(requestContent, generator, typeNames, visited);

        CollectResponseJsonTypes(operation, generator, typeNames, visited);

        if (operation.ActualRequestBody is null)
        {
            CollectBodyParameterJsonTypes(
                pathParameters.Concat(operation.ActualParameters),
                generator,
                typeNames,
                visited);
        }
    }

    private static void CollectRequestBodyJsonTypes(
        IEnumerable<KeyValuePair<string, OpenApiMediaType>> requestContent,
        CustomCSharpClientGenerator generator,
        HashSet<string> typeNames,
        HashSet<NJsonSchema.JsonSchema> visited)
    {
        foreach (var content in requestContent.Where(content => !IsUrlEncoded(content.Key)))
        {
            if (IsMultipart(content.Key))
                CollectMultipartComplexPartTypes(content.Value?.Schema, generator, typeNames, visited);
            else
                CollectJsonSchemaTypeNames(content.Value?.Schema, generator, typeNames, visited);
        }
    }

    private static void CollectResponseJsonTypes(
        OpenApiOperation operation,
        CustomCSharpClientGenerator generator,
        HashSet<string> typeNames,
        HashSet<NJsonSchema.JsonSchema> visited)
    {
        foreach (var schema in operation.ActualResponses.Values
                     .SelectMany(response => response.Content.Values)
                     .Select(content => content.Schema))
        {
            CollectJsonSchemaTypeNames(schema, generator, typeNames, visited);
        }
    }

    private static void CollectBodyParameterJsonTypes(
        IEnumerable<OpenApiParameter> parameters,
        CustomCSharpClientGenerator generator,
        HashSet<string> typeNames,
        HashSet<NJsonSchema.JsonSchema> visited)
    {
        foreach (var parameter in parameters.Where(parameter => parameter.Kind == OpenApiParameterKind.Body))
            CollectJsonSchemaTypeNames(parameter.ActualSchema, generator, typeNames, visited);
    }

    private static void CollectMultipartComplexPartTypes(
        NJsonSchema.JsonSchema? schema,
        CustomCSharpClientGenerator generator,
        HashSet<string> typeNames,
        HashSet<NJsonSchema.JsonSchema> visited)
    {
        if (schema is null)
            return;

        foreach (var property in EnumerateMultipartProperties(
                         schema,
                         new HashSet<NJsonSchema.JsonSchema>(JsonSchemaReferenceComparer.Instance))
                     .Where(IsComplexSchema))
        {
            CollectJsonSchemaTypeNames(property, generator, typeNames, visited);
        }
    }

    private static IEnumerable<NJsonSchema.JsonSchemaProperty> EnumerateMultipartProperties(
        NJsonSchema.JsonSchema schema,
        HashSet<NJsonSchema.JsonSchema> visited)
    {
        var actual = schema.ActualSchema;
        if (!visited.Add(actual))
            yield break;

        foreach (var allOfSchema in actual.AllOf)
        {
            foreach (var property in EnumerateMultipartProperties(allOfSchema, visited))
                yield return property;
        }

        foreach (var property in actual.Properties.Values)
            yield return property;
    }

    private static bool IsComplexSchema(NJsonSchema.JsonSchema schema)
    {
        var actual = schema.ActualSchema;
        if (actual.Type.HasFlag(NJsonSchema.JsonObjectType.Array))
            return actual.Item is { } item && IsComplexSchema(item);

        return actual.IsObject && !actual.IsEnumeration;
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

        CollectJsonSchemaTypeNames(
            new[]
            {
                actual.AdditionalItemsSchema,
                actual.AdditionalPropertiesSchema,
                actual.Item,
                actual.Not,
            },
            generator,
            typeNames,
            visited);
        CollectJsonSchemaTypeNames(actual.Items, generator, typeNames, visited);
        CollectJsonSchemaTypeNames(actual.Properties.Values, generator, typeNames, visited);
        CollectJsonSchemaTypeNames(actual.PatternProperties.Values, generator, typeNames, visited);
        CollectJsonSchemaTypeNames(actual.AllOf, generator, typeNames, visited);
        CollectJsonSchemaTypeNames(actual.OneOf, generator, typeNames, visited);
        CollectJsonSchemaTypeNames(actual.AnyOf, generator, typeNames, visited);
        CollectJsonSchemaTypeNames(actual.Definitions.Values, generator, typeNames, visited);

        if (actual.DiscriminatorObject is { } discriminator)
        {
            CollectJsonSchemaTypeNames(
                discriminator.Mapping.Values,
                generator,
                typeNames,
                visited);
        }
    }

    private static void CollectJsonSchemaTypeNames(
        IEnumerable<NJsonSchema.JsonSchema?> schemas,
        CustomCSharpClientGenerator generator,
        HashSet<string> typeNames,
        HashSet<NJsonSchema.JsonSchema> visited)
    {
        foreach (var schema in schemas)
            CollectJsonSchemaTypeNames(schema, generator, typeNames, visited);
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

    private static bool IsUrlEncoded(string contentType) =>
        MediaType(contentType).Equals("application/x-www-form-urlencoded", StringComparison.OrdinalIgnoreCase);

    private static bool IsMultipart(string contentType) =>
        MediaType(contentType).StartsWith("multipart/", StringComparison.OrdinalIgnoreCase);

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
