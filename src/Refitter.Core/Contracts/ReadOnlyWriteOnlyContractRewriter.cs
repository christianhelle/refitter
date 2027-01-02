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
            expandedJsonBodyTypes = ExpandToBaseTypes(jsonBodyTypes);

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

        private Dictionary<string, string> BuildType(TypeDeclarationSyntax declaration)
        {
            if (effectiveMaps.TryGetValue(declaration, out var cachedMap))
                return cachedMap;

            if (!visiting.Add(declaration))
                return new Dictionary<string, string>(StringComparer.Ordinal);

            var baseMap = new Dictionary<string, string>(StringComparer.Ordinal);
            var inheritedMemberNames = new HashSet<string>(StringComparer.Ordinal);
            if (GetBaseTypeName(declaration) is { } baseTypeName &&
                types.TryGetValue(baseTypeName, out var baseDeclaration) &&
                baseDeclaration != declaration)
            {
                baseMap = new Dictionary<string, string>(BuildType(baseDeclaration), StringComparer.Ordinal);
                inheritedMemberNames = new HashSet<string>(allMemberNames[baseDeclaration], StringComparer.Ordinal);
            }

            var declaredMemberNames = GetDeclaredMemberNames(declaration);
            var combinedMemberNames = new HashSet<string>(inheritedMemberNames, StringComparer.Ordinal);
            combinedMemberNames.UnionWith(declaredMemberNames);
            combinedMemberNames.Add(declaration.Identifier.ValueText);
            combinedMemberNames.UnionWith(GetDescendantReservedNames(declaration));

            var typeName = declaration.Identifier.ValueText;
            var isReflectionSerialized = expandedReflectionSerializedTypes.Contains(typeName);
            var isJsonBody = expandedJsonBodyTypes.Contains(typeName);
            var isReflectionOnly = isReflectionSerialized && !isJsonBody;
            var keepJsonPropertyName = isReflectionSerialized &&
                                       isJsonBody &&
                                       declaration is not RecordDeclarationSyntax;

            var effectiveMap = new Dictionary<string, string>(baseMap, StringComparer.Ordinal);
            var generatedNames = new HashSet<string>(StringComparer.Ordinal);
            foreach (var property in declaration.Members.OfType<PropertyDeclarationSyntax>())
            {
                var jsonName = GetJsonPropertyName(property);
                var hasIgnore = HasAttribute(property, IgnoreMarker);
                var hasReadOnly = !hasIgnore && HasAttribute(property, ReadOnlyMarker);
                var hasWriteOnly = !hasIgnore && HasAttribute(property, WriteOnlyMarker);
                var inheritedSurrogate = jsonName is not null && baseMap.TryGetValue(jsonName, out var baseSurrogate)
                    ? baseSurrogate
                    : null;
                if (isReflectionOnly)
                {
                    if (hasIgnore || hasReadOnly || hasWriteOnly)
                    {
                        plans[property] = new SurrogatePlan(
                            string.Empty,
                            false,
                            PropertyDirection.Public,
                            false,
                            false);
                    }

                    continue;
                }

                if (!hasIgnore && !hasReadOnly && !hasWriteOnly && inheritedSurrogate is null)
                    continue;

                var direction = hasIgnore
                    ? PropertyDirection.Ignore
                    : hasReadOnly
                        ? PropertyDirection.ReadOnly
                        : hasWriteOnly
                            ? PropertyDirection.WriteOnly
                            : PropertyDirection.ReadWrite;
                if (isReflectionSerialized && isJsonBody && direction == PropertyDirection.WriteOnly)
                {
                    plans[property] = new SurrogatePlan(
                        string.Empty,
                        false,
                        PropertyDirection.PublicWriteOnly,
                        false,
                        false);
                    continue;
                }

                if (direction == PropertyDirection.Ignore && inheritedSurrogate is null)
                {
                    plans[property] = new SurrogatePlan(
                        string.Empty,
                        false,
                        direction,
                        false,
                        keepJsonPropertyName);
                    continue;
                }

                string surrogateName;
                bool hide;
                if (inheritedSurrogate is not null)
                {
                    surrogateName = inheritedSurrogate;
                    hide = true;
                }
                else
                {
                    surrogateName = CreateUniqueSurrogateName(property, combinedMemberNames);
                    combinedMemberNames.Add(surrogateName);
                    hide = false;
                }

                generatedNames.Add(surrogateName);
                if (jsonName is not null)
                    effectiveMap[jsonName] = surrogateName;

                plans[property] = new SurrogatePlan(
                    surrogateName,
                    hide,
                    direction,
                    direction is PropertyDirection.ReadOnly or PropertyDirection.ReadWrite &&
                    !HasWritableAccessor(property),
                    keepJsonPropertyName);
            }

            var memberNames = new HashSet<string>(inheritedMemberNames, StringComparer.Ordinal);
            memberNames.UnionWith(declaredMemberNames);
            memberNames.UnionWith(generatedNames);
            memberNames.Add(declaration.Identifier.ValueText);
            allMemberNames[declaration] = memberNames;
            effectiveMaps[declaration] = effectiveMap;
            visiting.Remove(declaration);
            return effectiveMap;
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

        private PropertyDeclarationSyntax RewriteMainProperty(
            PropertyDeclarationSyntax property,
            SurrogatePlan plan)
        {
            if (plan.Direction == PropertyDirection.Public)
            {
                return RemoveAttributes(
                    property,
                    attribute => IsAttribute(attribute, ReadOnlyMarker) ||
                                 IsAttribute(attribute, WriteOnlyMarker) ||
                                 IsAttribute(attribute, IgnoreMarker));
            }

            if (plan.Direction == PropertyDirection.PublicWriteOnly)
                return RewritePublicWriteOnlyProperty(property);

            var hadMarker = HasAttribute(property, ReadOnlyMarker) ||
                            HasAttribute(property, WriteOnlyMarker) ||
                            HasAttribute(property, IgnoreMarker);
            var lists = new List<AttributeListSyntax>();
            foreach (var list in property.AttributeLists)
            {
                var attributes = new List<AttributeSyntax>();
                foreach (var attribute in list.Attributes)
                {
                    if (IsAttribute(attribute, ReadOnlyMarker) ||
                        IsAttribute(attribute, WriteOnlyMarker) ||
                        IsAttribute(attribute, IgnoreMarker))
                    {
                        attributes.Add(
                            SyntaxFactory.Attribute(SyntaxFactory.ParseName(JsonIgnoreAttribute)));
                        continue;
                    }

                    if (IsAttribute(attribute, JsonConverterAttribute) ||
                        (!plan.KeepJsonPropertyName && IsAttribute(attribute, JsonPropertyNameAttribute)))
                    {
                        continue;
                    }

                    attributes.Add(attribute);
                }

                if (attributes.Count > 0)
                {
                    lists.Add(list.WithAttributes(SyntaxFactory.SeparatedList(attributes)));
                }
            }

            if (!hadMarker)
            {
                var ignoreList = SyntaxFactory.AttributeList(
                    SyntaxFactory.SingletonSeparatedList(
                        SyntaxFactory.Attribute(SyntaxFactory.ParseName(JsonIgnoreAttribute))));
                ignoreList = ignoreList
                    .WithLeadingTrivia(
                        lists.Count == 0
                            ? property.GetLeadingTrivia()
                            : SyntaxFactory.TriviaList(SyntaxFactory.Whitespace(GetIndentation(property))))
                    .WithTrailingTrivia(SyntaxFactory.EndOfLine(newLine));
                lists.Add(ignoreList);
            }

            var updated = property.WithAttributeLists(SyntaxFactory.List(lists));
            if (plan.EnsureWritableMain &&
                updated.AccessorList is { } accessorList &&
                !HasWritableAccessor(property))
            {
                var setter = SyntaxFactory.AccessorDeclaration(SyntaxKind.SetAccessorDeclaration)
                    .WithModifiers(
                        SyntaxFactory.TokenList(
                            SyntaxFactory.Token(SyntaxKind.PrivateKeyword)
                                .WithTrailingTrivia(SyntaxFactory.Space)))
                    .WithSemicolonToken(SyntaxFactory.Token(SyntaxKind.SemicolonToken))
                    .WithTrailingTrivia(SyntaxFactory.Space);
                updated = updated.WithAccessorList(accessorList.AddAccessors(setter));
            }

            return updated;
        }

        private PropertyDeclarationSyntax RewritePublicWriteOnlyProperty(PropertyDeclarationSyntax property)
        {
            var originalAttributes = property.AttributeLists
                .SelectMany(list => list.Attributes)
                .ToList();
            var converterAttributes = originalAttributes
                .Where(attribute => IsAttribute(attribute, JsonConverterAttribute))
                .ToList();
            var updated = RemoveAttributes(
                property,
                attribute => IsAttribute(attribute, ReadOnlyMarker) ||
                             IsAttribute(attribute, WriteOnlyMarker) ||
                             IsAttribute(attribute, IgnoreMarker) ||
                             IsAttribute(attribute, JsonConverterAttribute));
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

            var lists = updated.AttributeLists.ToList();
            var indent = GetIndentation(property);
            foreach (var converterList in converterLists)
            {
                var leading = lists.Count == 0
                    ? property.GetLeadingTrivia()
                    : SyntaxFactory.TriviaList(SyntaxFactory.Whitespace(indent));
                lists.Add(
                    converterList
                        .WithLeadingTrivia(leading)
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

        private static string GetHideModifier(SurrogatePlan plan) =>
            plan.Hide ? "new " : string.Empty;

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
    }

    private static bool HasAttribute(PropertyDeclarationSyntax property, string name) =>
        property.AttributeLists
            .SelectMany(list => list.Attributes)
            .Any(attribute => IsAttribute(attribute, name));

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

    private static bool HasWritableAccessor(PropertyDeclarationSyntax property) =>
        property.AccessorList?.Accessors.Any(
            accessor => accessor.IsKind(SyntaxKind.SetAccessorDeclaration) ||
                        accessor.IsKind(SyntaxKind.InitAccessorDeclaration)) == true;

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
