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
internal sealed class ReadOnlyWriteOnlyContractRewriter(CustomCSharpClientGenerator generator)
    : IContractsPostProcessor
{
    private const decimal DirectionalIgnoreVersion = 10.0m;

    private const string ReadOnlyMarker = ReadOnlyWriteOnlyAttributeFactory.ReadOnlyMarker;
    private const string WriteOnlyMarker = ReadOnlyWriteOnlyAttributeFactory.WriteOnlyMarker;
    private const string IgnoreMarker = ReadOnlyWriteOnlyAttributeFactory.IgnoreMarker;
    private const string WriteOnlyConverter = ReadOnlyWriteOnlyAttributeFactory.WriteOnlyConverter;
    private const string WriteOnlyDateFormatConverter = ReadOnlyWriteOnlyAttributeFactory.WriteOnlyDateFormatConverter;

    private const string JsonIgnoreAttribute = "System.Text.Json.Serialization.JsonIgnore";
    private const string JsonIncludeAttribute = "System.Text.Json.Serialization.JsonInclude";
    private const string JsonPropertyNameAttribute = "System.Text.Json.Serialization.JsonPropertyName";
    private const string JsonConverterAttribute = "System.Text.Json.Serialization.JsonConverter";
    private const string JsonNumberHandlingAttribute = "System.Text.Json.Serialization.JsonNumberHandling";
    private const string JsonConstructorAttribute = "System.Text.Json.Serialization.JsonConstructor";
    private const string WhenWritingDefault =
        "System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)";

    public string Process(OpenApiDocument document, RefitGeneratorSettings settings, string contracts)
    {
        var jsonLibraryVersion = settings.CodeGeneratorSettings?.JsonLibraryVersion ?? 8.0m;
        if (jsonLibraryVersion >= DirectionalIgnoreVersion ||
            (!contracts.Contains(ReadOnlyMarker, StringComparison.Ordinal) &&
             !contracts.Contains(WriteOnlyMarker, StringComparison.Ordinal) &&
             !contracts.Contains(IgnoreMarker, StringComparison.Ordinal)))
        {
            return contracts;
        }

        var root = CSharpSyntaxTree.ParseText(contracts).GetCompilationUnitRoot();
        var reflectionSerializedTypes =
            ReflectionSerializedContractSealer.GetReflectionSerializedTypeNames(document, generator);
        var jsonBodyTypes = ReflectionSerializedContractSealer.GetJsonBodyTypeNames(document, generator);
        var planner = new SurrogatePlanner(root, reflectionSerializedTypes, jsonBodyTypes);
        var plans = planner.CreatePlans();
        if (plans.Count == 0)
            return contracts;

        var newLine = contracts.Contains("\r\n", StringComparison.Ordinal) ? "\r\n" : "\n";
        var rewritten = new DirectionalPropertyRewriter(plans, planner.AffectedTypes, newLine).Visit(root);
        return rewritten?.ToFullString() ?? contracts;
    }

    private enum PropertyDirection
    {
        ReadOnly,
        WriteOnly,
        ReadWrite,
        Ignore,
        Public,
        PublicWriteOnly,
    }

    private sealed record SurrogatePlan(
        string Name,
        bool Hide,
        PropertyDirection Direction,
        bool EnsureWritableMain,
        bool KeepJsonPropertyName);

    private sealed class SurrogatePlanner(
        CompilationUnitSyntax root,
        HashSet<string> reflectionSerializedTypes,
        HashSet<string> jsonBodyTypes)
    {
        private readonly Dictionary<string, TypeDeclarationSyntax> types = root.DescendantNodes()
            .OfType<TypeDeclarationSyntax>()
            .Where(declaration => declaration is ClassDeclarationSyntax or RecordDeclarationSyntax or StructDeclarationSyntax)
            .GroupBy(declaration => declaration.Identifier.ValueText, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.First(), StringComparer.Ordinal);

        private readonly Dictionary<TypeDeclarationSyntax, Dictionary<string, string>> effectiveMaps = new();
        private readonly Dictionary<TypeDeclarationSyntax, HashSet<string>> allMemberNames = new();
        private readonly Dictionary<TypeDeclarationSyntax, List<TypeDeclarationSyntax>> derivedTypes = new();
        private readonly Dictionary<TypeDeclarationSyntax, HashSet<string>> descendantReservedNames = new();
        private readonly HashSet<TypeDeclarationSyntax> collectingDescendants = new();
        private readonly HashSet<TypeDeclarationSyntax> visiting = new();
        private readonly Dictionary<PropertyDeclarationSyntax, SurrogatePlan> plans = new();
        private HashSet<string> expandedReflectionSerializedTypes = new(StringComparer.Ordinal);
        private HashSet<string> expandedJsonBodyTypes = new(StringComparer.Ordinal);

        public HashSet<TypeDeclarationSyntax> AffectedTypes { get; } = new();

        public Dictionary<PropertyDeclarationSyntax, SurrogatePlan> CreatePlans()
        {
            foreach (var declaration in types.Values)
            {
                if (GetBaseTypeName(declaration) is { } baseTypeName &&
                    types.TryGetValue(baseTypeName, out var baseDeclaration) &&
                    baseDeclaration != declaration)
                {
                    if (!derivedTypes.TryGetValue(baseDeclaration, out var children))
                    {
                        children = [];
                        derivedTypes[baseDeclaration] = children;
                    }

                    children.Add(declaration);
                }
            }

            expandedReflectionSerializedTypes = ExpandToBaseTypes(reflectionSerializedTypes);
            expandedJsonBodyTypes = ExpandJsonBodyTypes(jsonBodyTypes);

            foreach (var declaration in types.Values)
                BuildType(declaration);

            foreach (var plan in plans)
            {
                if (plan.Value.Direction is PropertyDirection.Public or PropertyDirection.PublicWriteOnly)
                    continue;

                if (plan.Key.Parent is TypeDeclarationSyntax type)
                    AddTypeHierarchy(type, AffectedTypes);
            }

            return plans;
        }

        private HashSet<string> ExpandToBaseTypes(HashSet<string> typeNames)
        {
            var expanded = new HashSet<string>(typeNames, StringComparer.Ordinal);
            foreach (var declaration in types.Values)
            {
                if (!expanded.Contains(declaration.Identifier.ValueText))
                    continue;

                var current = declaration;
                var visited = new HashSet<TypeDeclarationSyntax>();
                while (visited.Add(current) &&
                       GetBaseTypeName(current) is { } baseTypeName &&
                       types.TryGetValue(baseTypeName, out var baseDeclaration))
                {
                    expanded.Add(baseTypeName);
                    current = baseDeclaration;
                }
            }

            return expanded;
        }

        private HashSet<string> ExpandJsonBodyTypes(HashSet<string> typeNames)
        {
            var expanded = ExpandToBaseTypes(typeNames);
            var pending = new Queue<TypeDeclarationSyntax>(
                types.Values.Where(declaration => expanded.Contains(declaration.Identifier.ValueText)));
            while (pending.Count > 0)
            {
                var current = pending.Dequeue();
                if (!derivedTypes.TryGetValue(current, out var children))
                    continue;

                foreach (var child in children)
                {
                    if (expanded.Add(child.Identifier.ValueText))
                        pending.Enqueue(child);
                }
            }

            return expanded;
        }

        private void AddTypeHierarchy(
            TypeDeclarationSyntax root,
            HashSet<TypeDeclarationSyntax> affected)
        {
            var pending = new Stack<TypeDeclarationSyntax>();
            pending.Push(root);
            while (pending.Count > 0)
            {
                var current = pending.Pop();
                if (!affected.Add(current))
                    continue;

                if (GetBaseTypeName(current) is { } baseTypeName &&
                    types.TryGetValue(baseTypeName, out var baseDeclaration))
                {
                    pending.Push(baseDeclaration);
                }

                if (derivedTypes.TryGetValue(current, out var children))
                {
                    foreach (var child in children)
                        pending.Push(child);
                }
            }
        }

        private HashSet<string> GetDescendantReservedNames(TypeDeclarationSyntax declaration)
        {
            if (descendantReservedNames.TryGetValue(declaration, out var cached))
                return cached;

            var names = new HashSet<string>(StringComparer.Ordinal);
            if (!collectingDescendants.Add(declaration))
                return names;

            if (derivedTypes.TryGetValue(declaration, out var children))
            {
                foreach (var child in children)
                {
                    names.Add(child.Identifier.ValueText);
                    names.UnionWith(GetDeclaredMemberNames(child));
                    names.UnionWith(GetDescendantReservedNames(child));
                }
            }

            collectingDescendants.Remove(declaration);
            descendantReservedNames[declaration] = names;
            return names;
        }

        private sealed record PropertyState(
            string? JsonName,
            bool HasIgnore,
            bool HasReadOnly,
            bool HasWriteOnly,
            string? InheritedSurrogate)
        {
            public bool HasDirectionalMarker => HasIgnore || HasReadOnly || HasWriteOnly;
        }

        private sealed record TypePlanContext(
            bool IsReflectionSerialized,
            bool IsJsonBody,
            bool IsReflectionOnly,
            bool KeepJsonPropertyName,
            Dictionary<string, string> BaseMap,
            HashSet<string> CombinedMemberNames);

        private Dictionary<string, string> BuildType(TypeDeclarationSyntax declaration)
        {
            if (effectiveMaps.TryGetValue(declaration, out var cachedMap))
                return cachedMap;

            if (!visiting.Add(declaration))
                return new Dictionary<string, string>(StringComparer.Ordinal);

            var baseInfo = GetBaseTypeInfo(declaration);
            var declaredMemberNames = GetDeclaredMemberNames(declaration);
            var combinedMemberNames = CreateCombinedMemberNames(
                declaration,
                baseInfo.InheritedMemberNames,
                declaredMemberNames);
            var context = CreateTypePlanContext(declaration, baseInfo.BaseMap, combinedMemberNames);
            var effectiveMap = new Dictionary<string, string>(baseInfo.BaseMap, StringComparer.Ordinal);
            var generatedNames = new HashSet<string>(StringComparer.Ordinal);
            foreach (var property in declaration.Members.OfType<PropertyDeclarationSyntax>())
            {
                AddPlanForProperty(property, context, effectiveMap, generatedNames);
            }

            StoreTypeResult(
                declaration,
                baseInfo.InheritedMemberNames,
                declaredMemberNames,
                generatedNames,
                effectiveMap);
            visiting.Remove(declaration);
            return effectiveMap;
        }

        private (Dictionary<string, string> BaseMap, HashSet<string> InheritedMemberNames) GetBaseTypeInfo(
            TypeDeclarationSyntax declaration)
        {
            if (GetBaseTypeName(declaration) is not { } baseTypeName ||
                !types.TryGetValue(baseTypeName, out var baseDeclaration) ||
                baseDeclaration == declaration)
            {
                return (
                    new Dictionary<string, string>(StringComparer.Ordinal),
                    new HashSet<string>(StringComparer.Ordinal));
            }

            return (
                new Dictionary<string, string>(BuildType(baseDeclaration), StringComparer.Ordinal),
                new HashSet<string>(allMemberNames[baseDeclaration], StringComparer.Ordinal));
        }

        private HashSet<string> CreateCombinedMemberNames(
            TypeDeclarationSyntax declaration,
            HashSet<string> inheritedMemberNames,
            HashSet<string> declaredMemberNames)
        {
            var combinedMemberNames = new HashSet<string>(inheritedMemberNames, StringComparer.Ordinal);
            combinedMemberNames.UnionWith(declaredMemberNames);
            combinedMemberNames.Add(declaration.Identifier.ValueText);
            combinedMemberNames.UnionWith(GetDescendantReservedNames(declaration));
            return combinedMemberNames;
        }

        private TypePlanContext CreateTypePlanContext(
            TypeDeclarationSyntax declaration,
            Dictionary<string, string> baseMap,
            HashSet<string> combinedMemberNames)
        {
            var typeName = declaration.Identifier.ValueText;
            var isReflectionSerialized = expandedReflectionSerializedTypes.Contains(typeName);
            var isJsonBody = expandedJsonBodyTypes.Contains(typeName);
            return new TypePlanContext(
                isReflectionSerialized,
                isJsonBody,
                isReflectionSerialized && !isJsonBody,
                isReflectionSerialized && isJsonBody && declaration is not RecordDeclarationSyntax,
                baseMap,
                combinedMemberNames);
        }

        private void AddPlanForProperty(
            PropertyDeclarationSyntax property,
            TypePlanContext context,
            Dictionary<string, string> effectiveMap,
            HashSet<string> generatedNames)
        {
            var state = GetPropertyState(property, context.BaseMap);
            if (context.IsReflectionOnly)
            {
                AddReflectionOnlyPlan(property, state);
                return;
            }

            if (!state.HasDirectionalMarker && state.InheritedSurrogate is null)
                return;

            var direction = GetPropertyDirection(state);
            if (TryAddPublicWriteOnlyPlan(property, direction, context) ||
                TryAddIgnorePlan(property, state, direction, context))
            {
                return;
            }

            AddShadowPlan(property, state, direction, context, effectiveMap, generatedNames);
        }

        private void AddReflectionOnlyPlan(PropertyDeclarationSyntax property, PropertyState state)
        {
            if (state.HasDirectionalMarker)
            {
                plans[property] = new SurrogatePlan(
                    string.Empty,
                    false,
                    PropertyDirection.Public,
                    false,
                    false);
            }
        }

        private static PropertyState GetPropertyState(
            PropertyDeclarationSyntax property,
            Dictionary<string, string> baseMap)
        {
            var jsonName = GetJsonPropertyName(property);
            var hasIgnore = HasAttribute(property, IgnoreMarker);
            var hasReadOnly = !hasIgnore && HasAttribute(property, ReadOnlyMarker);
            var hasWriteOnly = !hasIgnore && HasAttribute(property, WriteOnlyMarker);
            var inheritedSurrogate = jsonName is not null && baseMap.TryGetValue(jsonName, out var baseSurrogate)
                ? baseSurrogate
                : null;
            return new PropertyState(
                jsonName,
                hasIgnore,
                hasReadOnly,
                hasWriteOnly,
                inheritedSurrogate);
        }

        private static PropertyDirection GetPropertyDirection(PropertyState state)
        {
            if (state.HasIgnore)
                return PropertyDirection.Ignore;
            if (state.HasReadOnly)
                return PropertyDirection.ReadOnly;
            if (state.HasWriteOnly)
                return PropertyDirection.WriteOnly;
            return PropertyDirection.ReadWrite;
        }

        private bool TryAddPublicWriteOnlyPlan(
            PropertyDeclarationSyntax property,
            PropertyDirection direction,
            TypePlanContext context)
        {
            if (!context.IsReflectionSerialized || !context.IsJsonBody || direction != PropertyDirection.WriteOnly)
                return false;

            plans[property] = new SurrogatePlan(
                string.Empty,
                false,
                PropertyDirection.PublicWriteOnly,
                false,
                false);
            return true;
        }

        private bool TryAddIgnorePlan(
            PropertyDeclarationSyntax property,
            PropertyState state,
            PropertyDirection direction,
            TypePlanContext context)
        {
            if (direction != PropertyDirection.Ignore || state.InheritedSurrogate is not null)
                return false;

            plans[property] = new SurrogatePlan(
                string.Empty,
                false,
                direction,
                false,
                context.KeepJsonPropertyName);
            return true;
        }

        private void AddShadowPlan(
            PropertyDeclarationSyntax property,
            PropertyState state,
            PropertyDirection direction,
            TypePlanContext context,
            Dictionary<string, string> effectiveMap,
            HashSet<string> generatedNames)
        {
            var (surrogateName, hide) = ResolveSurrogateName(
                property,
                state.InheritedSurrogate,
                context.CombinedMemberNames);
            generatedNames.Add(surrogateName);
            if (state.JsonName is not null)
                effectiveMap[state.JsonName] = surrogateName;

            plans[property] = new SurrogatePlan(
                surrogateName,
                hide,
                direction,
                NeedsWritableMain(direction, property),
                context.KeepJsonPropertyName);
        }

        private static (string SurrogateName, bool Hide) ResolveSurrogateName(
            PropertyDeclarationSyntax property,
            string? inheritedSurrogate,
            HashSet<string> combinedMemberNames)
        {
            if (inheritedSurrogate is not null)
                return (inheritedSurrogate, true);

            var surrogateName = CreateUniqueSurrogateName(property, combinedMemberNames);
            combinedMemberNames.Add(surrogateName);
            return (surrogateName, false);
        }

        private static bool NeedsWritableMain(
            PropertyDirection direction,
            PropertyDeclarationSyntax property) =>
            direction is PropertyDirection.ReadOnly or PropertyDirection.ReadWrite &&
            !HasWritableAccessor(property);

        private void StoreTypeResult(
            TypeDeclarationSyntax declaration,
            HashSet<string> inheritedMemberNames,
            HashSet<string> declaredMemberNames,
            HashSet<string> generatedNames,
            Dictionary<string, string> effectiveMap)
        {
            var memberNames = new HashSet<string>(inheritedMemberNames, StringComparer.Ordinal);
            memberNames.UnionWith(declaredMemberNames);
            memberNames.UnionWith(generatedNames);
            memberNames.Add(declaration.Identifier.ValueText);
            allMemberNames[declaration] = memberNames;
            effectiveMaps[declaration] = effectiveMap;
        }

        private static string CreateUniqueSurrogateName(
            PropertyDeclarationSyntax property,
            HashSet<string> usedNames)
        {
            var baseName = property.Identifier.ValueText + "RefitterJson";
            var candidate = baseName;
            var suffix = 2;
            while (usedNames.Contains(candidate))
                candidate = baseName + suffix++;
            return candidate;
        }

        private static HashSet<string> GetDeclaredMemberNames(TypeDeclarationSyntax declaration)
        {
            var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (var member in declaration.Members)
            {
                switch (member)
                {
                    case PropertyDeclarationSyntax property:
                        names.Add(property.Identifier.ValueText);
                        break;
                    case MethodDeclarationSyntax method:
                        names.Add(method.Identifier.ValueText);
                        break;
                    case EventDeclarationSyntax @event:
                        names.Add(@event.Identifier.ValueText);
                        break;
                    case BaseFieldDeclarationSyntax field:
                        foreach (var variable in field.Declaration.Variables)
                            names.Add(variable.Identifier.ValueText);
                        break;
                    case BaseTypeDeclarationSyntax nestedType:
                        names.Add(nestedType.Identifier.ValueText);
                        break;
                    case DelegateDeclarationSyntax @delegate:
                        names.Add(@delegate.Identifier.ValueText);
                        break;
                }
            }

            return names;
        }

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

        private static string? GetJsonPropertyName(PropertyDeclarationSyntax property)
        {
            var attribute = property.AttributeLists
                .SelectMany(list => list.Attributes)
                .FirstOrDefault(item => IsAttribute(item, JsonPropertyNameAttribute));
            return attribute?.ArgumentList?.Arguments.FirstOrDefault()?.Expression is LiteralExpressionSyntax literal &&
                   literal.IsKind(SyntaxKind.StringLiteralExpression)
                ? literal.Token.ValueText
                : null;
        }
    }

    private sealed class DirectionalPropertyRewriter(
        IReadOnlyDictionary<PropertyDeclarationSyntax, SurrogatePlan> plans,
        HashSet<TypeDeclarationSyntax> affectedTypes,
        string newLine) : CSharpSyntaxRewriter
    {
        public override SyntaxNode? VisitClassDeclaration(ClassDeclarationSyntax node) =>
            node.WithMembers(RewriteMembers(node.Members));

        public override SyntaxNode? VisitRecordDeclaration(RecordDeclarationSyntax node)
        {
            var members = RewriteMembers(node.Members);
            return node.WithMembers(
                affectedTypes.Contains(node) ? RewriteRecordConstructors(node, members) : members);
        }

        public override SyntaxNode? VisitStructDeclaration(StructDeclarationSyntax node) =>
            node.WithMembers(RewriteMembers(node.Members));

        private SyntaxList<MemberDeclarationSyntax> RewriteRecordConstructors(
            RecordDeclarationSyntax record,
            SyntaxList<MemberDeclarationSyntax> members)
        {
            var constructors = members.OfType<ConstructorDeclarationSyntax>().ToList();
            var parameterizedConstructor = constructors.FirstOrDefault(
                constructor => HasAttribute(constructor, JsonConstructorAttribute) &&
                               constructor.ParameterList.Parameters.Count > 0);
            if (parameterizedConstructor is null ||
                constructors.Any(
                    constructor => HasAttribute(constructor, JsonConstructorAttribute) &&
                                   constructor.ParameterList.Parameters.Count == 0))
            {
                return members;
            }

            var rewritten = new List<MemberDeclarationSyntax>(members.Count + 1);
            var addedParameterless = false;
            foreach (var member in members)
            {
                if (member is ConstructorDeclarationSyntax constructor &&
                    HasAttribute(constructor, JsonConstructorAttribute) &&
                    constructor.ParameterList.Parameters.Count > 0)
                {
                    if (!addedParameterless)
                    {
                        rewritten.Add(CreateParameterlessRecordConstructor(record, constructor));
                        addedParameterless = true;
                    }

                    rewritten.Add(RemoveJsonConstructorAttribute(constructor));
                }
                else
                {
                    rewritten.Add(member);
                }
            }

            return SyntaxFactory.List(rewritten);
        }

        private ConstructorDeclarationSyntax CreateParameterlessRecordConstructor(
            RecordDeclarationSyntax record,
            ConstructorDeclarationSyntax parameterizedConstructor)
        {
            var indent = GetIndentation(parameterizedConstructor);
            var arguments = string.Join(
                ", ",
                parameterizedConstructor.ParameterList.Parameters.Select(
                    parameter => $"default({parameter.Type!.WithoutTrivia()})!"));
            var text =
                $"{newLine}{indent}[{JsonConstructorAttribute}]{newLine}" +
                $"{indent}internal {record.Identifier.ValueText}(){newLine}" +
                $"{indent}    : this({arguments}){newLine}" +
                $"{indent}{{{newLine}{indent}}}{newLine}";
            return (ConstructorDeclarationSyntax)SyntaxFactory.ParseMemberDeclaration(text)!;
        }

        private static ConstructorDeclarationSyntax RemoveJsonConstructorAttribute(
            ConstructorDeclarationSyntax constructor)
        {
            var lists = new List<AttributeListSyntax>();
            foreach (var list in constructor.AttributeLists)
            {
                var attributes = list.Attributes
                    .Where(attribute => !IsAttribute(attribute, JsonConstructorAttribute))
                    .ToList();
                if (attributes.Count > 0)
                    lists.Add(list.WithAttributes(SyntaxFactory.SeparatedList(attributes)));
            }

            return constructor.WithAttributeLists(SyntaxFactory.List(lists));
        }

        private SyntaxList<MemberDeclarationSyntax> RewriteMembers(SyntaxList<MemberDeclarationSyntax> members)
        {
            var rewritten = new List<MemberDeclarationSyntax>(members.Count);
            foreach (var member in members)
            {
                if (member is PropertyDeclarationSyntax property && plans.TryGetValue(property, out var plan))
                {
                    rewritten.Add(RewriteMainProperty(property, plan));
                    if (plan.Direction is not (PropertyDirection.Public or PropertyDirection.PublicWriteOnly) &&
                        (plan.Direction != PropertyDirection.Ignore || plan.Hide))
                    {
                        rewritten.Add(CreateSurrogateProperty(property, plan));
                    }
                }
                else if (member is TypeDeclarationSyntax nestedType &&
                         Visit(nestedType) is MemberDeclarationSyntax rewrittenNested)
                {
                    rewritten.Add(rewrittenNested);
                }
                else
                {
                    rewritten.Add(member);
                }
            }

            return SyntaxFactory.List(rewritten);
        }

        private PropertyDeclarationSyntax RewriteMainProperty(
            PropertyDeclarationSyntax property,
            SurrogatePlan plan) =>
            plan.Direction switch
            {
                PropertyDirection.Public => RemoveAttributes(property, IsMarkerAttribute),
                PropertyDirection.PublicWriteOnly => RewritePublicWriteOnlyProperty(property),
                _ => RewriteShadowMainProperty(property, plan),
            };

        private static bool IsMarkerAttribute(AttributeSyntax attribute) =>
            IsAttribute(attribute, ReadOnlyMarker) ||
            IsAttribute(attribute, WriteOnlyMarker) ||
            IsAttribute(attribute, IgnoreMarker);

        private PropertyDeclarationSyntax RewriteShadowMainProperty(
            PropertyDeclarationSyntax property,
            SurrogatePlan plan)
        {
            var hadMarker = HasAnyMarkerAttribute(property);
            var lists = CreateShadowMainAttributeLists(property, plan);
            if (!hadMarker)
                AddJsonIgnoreAttributeList(property, lists);

            var updated = property.WithAttributeLists(SyntaxFactory.List(lists));
            return plan.EnsureWritableMain
                ? EnsureWritableAccessor(updated, property)
                : updated;
        }

        private List<AttributeListSyntax> CreateShadowMainAttributeLists(
            PropertyDeclarationSyntax property,
            SurrogatePlan plan)
        {
            var lists = new List<AttributeListSyntax>();
            foreach (var list in property.AttributeLists)
            {
                var attributes = new List<AttributeSyntax>();
                foreach (var attribute in list.Attributes)
                {
                    if (IsMarkerAttribute(attribute))
                    {
                        attributes.Add(CreateJsonIgnoreAttribute());
                        continue;
                    }

                    if (ShouldRemoveMainAttribute(attribute, plan))
                        continue;

                    attributes.Add(attribute);
                }

                if (attributes.Count > 0)
                    lists.Add(list.WithAttributes(SyntaxFactory.SeparatedList(attributes)));
            }

            return lists;
        }

        private static bool ShouldRemoveMainAttribute(AttributeSyntax attribute, SurrogatePlan plan) =>
            IsAttribute(attribute, JsonConverterAttribute) ||
            (!plan.KeepJsonPropertyName && IsAttribute(attribute, JsonPropertyNameAttribute));

        private static AttributeSyntax CreateJsonIgnoreAttribute() =>
            SyntaxFactory.Attribute(SyntaxFactory.ParseName(JsonIgnoreAttribute));

        private void AddJsonIgnoreAttributeList(
            PropertyDeclarationSyntax property,
            List<AttributeListSyntax> lists)
        {
            var ignoreList = SyntaxFactory.AttributeList(
                SyntaxFactory.SingletonSeparatedList(CreateJsonIgnoreAttribute()));
            var leading = lists.Count == 0
                ? property.GetLeadingTrivia()
                : SyntaxFactory.TriviaList(SyntaxFactory.Whitespace(GetIndentation(property)));
            lists.Add(
                ignoreList
                    .WithLeadingTrivia(leading)
                    .WithTrailingTrivia(SyntaxFactory.EndOfLine(newLine)));
        }

        private static PropertyDeclarationSyntax EnsureWritableAccessor(
            PropertyDeclarationSyntax updated,
            PropertyDeclarationSyntax original)
        {
            if (updated.AccessorList is not { } accessorList || HasWritableAccessor(original))
                return updated;

            var setter = SyntaxFactory.AccessorDeclaration(SyntaxKind.SetAccessorDeclaration)
                .WithModifiers(
                    SyntaxFactory.TokenList(
                        SyntaxFactory.Token(SyntaxKind.PrivateKeyword)
                            .WithTrailingTrivia(SyntaxFactory.Space)))
                .WithSemicolonToken(SyntaxFactory.Token(SyntaxKind.SemicolonToken))
                .WithTrailingTrivia(SyntaxFactory.Space);
            return updated.WithAccessorList(accessorList.AddAccessors(setter));
        }

        private PropertyDeclarationSyntax RewritePublicWriteOnlyProperty(PropertyDeclarationSyntax property)
        {
            var converterLists = CreatePublicWriteOnlyConverterLists(property);
            var updated = RemoveAttributes(
                property,
                attribute => IsMarkerAttribute(attribute) ||
                             IsAttribute(attribute, JsonConverterAttribute));
            return AddAttributeLists(
                updated,
                property,
                converterLists);
        }

        private List<AttributeListSyntax> CreatePublicWriteOnlyConverterLists(PropertyDeclarationSyntax property)
        {
            var converterAttributes = property.AttributeLists
                .SelectMany(list => list.Attributes)
                .Where(attribute => IsAttribute(attribute, JsonConverterAttribute))
                .ToList();
            var converterLists = new List<AttributeListSyntax>();
            if (converterAttributes.Any(
                    attribute => IsDateFormatConverterAttribute(attribute.WithoutTrivia().ToString())))
            {
                converterLists.Add(CreateJsonConverterAttributeList(WriteOnlyDateFormatConverter));
            }
            else if (converterAttributes.Count > 0)
            {
                converterLists.AddRange(
                    converterAttributes.Select(
                        attribute => SyntaxFactory.AttributeList(
                            SyntaxFactory.SingletonSeparatedList(attribute.WithoutTrivia()))));
            }
            else
            {
                var propertyType = property.Type.WithoutTrivia().ToString();
                converterLists.Add(CreateJsonConverterAttributeList($"{WriteOnlyConverter}<{propertyType}>"));
            }

            return converterLists;
        }

        private PropertyDeclarationSyntax AddAttributeLists(
            PropertyDeclarationSyntax updated,
            PropertyDeclarationSyntax original,
            IReadOnlyList<AttributeListSyntax> addedLists)
        {
            if (addedLists.Count == 0)
                return updated;

            var lists = updated.AttributeLists.ToList();
            var indent = GetIndentation(original);
            foreach (var list in addedLists)
            {
                var leading = lists.Count == 0
                    ? original.GetLeadingTrivia()
                    : SyntaxFactory.TriviaList(SyntaxFactory.Whitespace(indent));
                lists.Add(
                    list.WithLeadingTrivia(leading)
                        .WithTrailingTrivia(SyntaxFactory.EndOfLine(newLine)));
            }

            return updated.WithAttributeLists(SyntaxFactory.List(lists));
        }

        private static PropertyDeclarationSyntax RemoveAttributes(
            PropertyDeclarationSyntax property,
            Func<AttributeSyntax, bool> shouldRemove)
        {
            var lists = new List<AttributeListSyntax>();
            foreach (var list in property.AttributeLists)
            {
                var attributes = list.Attributes
                    .Where(attribute => !shouldRemove(attribute))
                    .ToList();
                if (attributes.Count > 0)
                    lists.Add(list.WithAttributes(SyntaxFactory.SeparatedList(attributes)));
            }

            return property.WithAttributeLists(SyntaxFactory.List(lists));
        }

        private static AttributeListSyntax CreateJsonConverterAttributeList(string converterType)
        {
            var attribute = SyntaxFactory.Attribute(
                SyntaxFactory.ParseName(JsonConverterAttribute),
                SyntaxFactory.AttributeArgumentList(
                    SyntaxFactory.SingletonSeparatedList(
                        SyntaxFactory.AttributeArgument(
                            SyntaxFactory.TypeOfExpression(
                                SyntaxFactory.ParseTypeName(converterType))))));
            return SyntaxFactory.AttributeList(
                SyntaxFactory.SingletonSeparatedList(attribute));
        }

        private PropertyDeclarationSyntax CreateSurrogateProperty(
            PropertyDeclarationSyntax property,
            SurrogatePlan plan)
        {
            var originalAttributes = property.AttributeLists
                .SelectMany(list => list.Attributes)
                .ToList();
            var propertyNameAttributes = FilterAttributes(originalAttributes, JsonPropertyNameAttribute);
            var converterAttributes = FilterAttributes(originalAttributes, JsonConverterAttribute);
            var numberHandlingAttributes = FilterAttributes(originalAttributes, JsonNumberHandlingAttribute);
            var indent = GetIndentation(property);
            var propertyType = property.Type.WithoutTrivia().ToString();
            var propertyIdentifier = property.Identifier.WithoutTrivia().ToString();

            var attributes = new List<string>();
            attributes.Add($"[{JsonIncludeAttribute}]");
            attributes.AddRange(propertyNameAttributes.Select(attribute => $"[{attribute}]"));
            attributes.AddRange(numberHandlingAttributes.Select(attribute => $"[{attribute}]"));

            string declaration;
            if (plan.Direction == PropertyDirection.ReadOnly)
            {
                attributes.AddRange(converterAttributes.Select(attribute => $"[{attribute}]"));
                attributes.Add($"[{WhenWritingDefault}]");
                var setterKeyword = HasInitAccessor(property) ? "init" : "set";
                declaration =
                    $"internal {GetHideModifier(plan)}{propertyType} {plan.Name} {{ get => default!; {setterKeyword} => this.{propertyIdentifier} = value; }}";
            }
            else if (plan.Direction == PropertyDirection.WriteOnly)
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

                declaration =
                    $"internal {GetHideModifier(plan)}{propertyType} {plan.Name} {{ get => this.{propertyIdentifier}; set {{ }} }}";
            }
            else if (plan.Direction == PropertyDirection.Ignore)
            {
                attributes.Add($"[{JsonConverterAttribute}(typeof({WriteOnlyConverter}<{propertyType}>))]");
                attributes.Add($"[{WhenWritingDefault}]");
                declaration =
                    $"internal {GetHideModifier(plan)}{propertyType} {plan.Name} {{ get => default!; set {{ }} }}";
            }
            else
            {
                attributes.AddRange(converterAttributes.Select(attribute => $"[{attribute}]"));
                var setterKeyword = HasInitAccessor(property) ? "init" : "set";
                declaration =
                    $"internal {GetHideModifier(plan)}{propertyType} {plan.Name} {{ get => this.{propertyIdentifier}; {setterKeyword} => this.{propertyIdentifier} = value; }}";
            }

            return CreateSurrogateProperty(indent, attributes, declaration);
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

        private static string GetHideModifier(SurrogatePlan plan) =>
            plan.Hide ? "new " : string.Empty;

        private static bool HasAnyMarkerAttribute(PropertyDeclarationSyntax property) =>
            property.AttributeLists
                .SelectMany(list => list.Attributes)
                .Any(IsMarkerAttribute);

        private static bool HasAttribute(ConstructorDeclarationSyntax constructor, string name) =>
            constructor.AttributeLists
                .SelectMany(list => list.Attributes)
                .Any(attribute => IsAttribute(attribute, name));

        private static List<string> FilterAttributes(
            IEnumerable<AttributeSyntax> attributes,
            string name) =>
            attributes
                .Where(attribute => IsAttribute(attribute, name))
                .Select(attribute => attribute.WithoutTrivia().ToString())
                .ToList();

        private static bool IsDateFormatConverterAttribute(string attribute) =>
            attribute.Contains("JsonConverter(", StringComparison.Ordinal) &&
            attribute.Contains("DateFormatConverter", StringComparison.Ordinal);

        private static bool HasInitAccessor(PropertyDeclarationSyntax property) =>
            property.AccessorList?.Accessors.Any(
                accessor => accessor.IsKind(SyntaxKind.InitAccessorDeclaration)) == true;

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

    private static bool HasAttribute(PropertyDeclarationSyntax property, string name) =>
        property.AttributeLists
            .SelectMany(list => list.Attributes)
            .Any(attribute => IsAttribute(attribute, name));

    private static bool IsAttribute(AttributeSyntax attribute, string name)
    {
        var attributeName = attribute.Name.WithoutTrivia().ToString();
        return attributeName == name ||
               attributeName.EndsWith("." + name, StringComparison.Ordinal);
    }

    private static bool HasWritableAccessor(PropertyDeclarationSyntax property) =>
        property.AccessorList?.Accessors.Any(
            accessor => accessor.IsKind(SyntaxKind.SetAccessorDeclaration) ||
                        accessor.IsKind(SyntaxKind.InitAccessorDeclaration)) == true;
}
