using System.Text;
using NSwag;
using NSwag.CodeGeneration.CSharp.Models;
using Refitter.Core.Validation;

namespace Refitter.Core;

internal class InterfaceGenerator
{
    private const string Separator = "    ";

    private readonly RefitGeneratorSettings settings;
    private readonly OpenApiDocument document;
    private readonly CustomCSharpClientGenerator generator;
    private readonly XmlDocumentationGenerator docGenerator;
    private readonly ReturnTypeGenerator returnTypeGenerator;
    private readonly MethodAttributeGenerator methodAttributeGenerator;
    private readonly ParameterListBuilder parameterListBuilder;

    internal InterfaceGenerator(
        RefitGeneratorSettings settings,
        OpenApiDocument document,
        CustomCSharpClientGenerator generator,
        XmlDocumentationGenerator docGenerator)
    {
        this.settings = settings;
        this.document = document;
        this.generator = generator;
        this.docGenerator = docGenerator;
        returnTypeGenerator = new ReturnTypeGenerator(settings, generator);
        methodAttributeGenerator = new MethodAttributeGenerator(settings, document);
        parameterListBuilder = new ParameterListBuilder(
            settings,
            schema => generator.GetEmittedTypeName(schema));
        generator.BaseSettings.OperationNameGenerator = new OperationNameGenerator(document, settings, settings);
    }

    public IEnumerable<GeneratedCode> Generate(IInterfacePartitioning partitioning)
    {
        foreach (var path in document.Paths)
        {
            RouteValidator.EnsureRelativeRoute(path.Key);
        }

        var operations = document.Paths
            .SelectMany(
                path => path.Value,
                (path, op)
                    => new OpenApiOperationInfo(path.Key, op.Key, op.Value))
            .Where(op => IsSupportedByRefit(op.Path, op.Verb))
            .ToList();

        var groups = operations
            .GroupBy(partitioning.GetGroupKey)
            .ToList();

        // Interfaces share the namespace with the contracts, so they must not reuse a contract type name
        var knownInterfaceIdentifiers = new HashSet<string>(GetContractTypeNames());
        var title = ClientNaming.Create(settings.Naming, document.Info?.Title).Title;

        var queryMethodAttributeTypeName = "QueryMethodAttribute";
        var hasQueryOperations = operations.Any(IsGeneratedQueryOperation);
        if (hasQueryOperations)
        {
            // The attribute shares the namespace with the contracts too. The single-file suffix pass
            // renames contracts by their original names, so those are reserved as well.
            var reservedNames = new HashSet<string>(knownInterfaceIdentifiers);
            reservedNames.UnionWith(generator.GeneratedTypeNames);
            queryMethodAttributeTypeName = IdentifierUtils.Counted(reservedNames, "QueryMethod", "Attribute");
            knownInterfaceIdentifiers.Add(queryMethodAttributeTypeName);
        }

        if (partitioning.IsSingleInterface)
        {
            var singleGroup = groups.Count > 0 ? groups[0].ToList() : new();
            yield return GenerateSingleInterface(
                singleGroup,
                partitioning,
                title,
                knownInterfaceIdentifiers,
                queryMethodAttributeTypeName);
        }
        else
        {
            foreach (var group in groups)
            {
                var nonDeprecatedOperations = group
                    .Where(op => settings.GenerateDeprecatedOperations || !op.Operation.IsDeprecated)
                    .ToList();

                if (nonDeprecatedOperations.Count == 0)
                    continue;

                var generateMultipleInterface = GenerateMultipleInterface(
                    nonDeprecatedOperations,
                    partitioning,
                    title,
                    knownInterfaceIdentifiers,
                    queryMethodAttributeTypeName);

                foreach (var generatedCode in generateMultipleInterface)
                {
                    yield return generatedCode;
                }
            }
        }

        if (hasQueryOperations)
        {
            yield return GenerateQueryMethodAttribute(queryMethodAttributeTypeName);
        }
    }

    private IEnumerable<string> GetContractTypeNames()
    {
        // Mirrors ContractTypeSuffixApplier, which skips names that already end with the suffix
        // and names whose suffixed form is already taken by another contract
        var suffix = settings.ContractTypeSuffix;
        var names = new HashSet<string>(generator.GeneratedTypeNames, StringComparer.Ordinal);
        return names.Select(
            name => string.IsNullOrWhiteSpace(suffix) ||
                    name.EndsWith(suffix, StringComparison.Ordinal) ||
                    names.Contains(name + suffix)
                ? name
                : name + suffix);
    }

    // Refit has no attribute for TRACE, so those operations cannot be expressed. Any other key that
    // is not a known HTTP method would be emitted as an attribute name, so it is rejected outright.
    private static bool IsSupportedByRefit(string path, string verb)
    {
        if (string.Equals(verb, OpenApiOperationMethod.Trace, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (GetVerbAttributeName(verb) is null && !IsQuery(verb))
        {
            throw new InvalidOperationException(
                $"OpenAPI path '{path}' has unsupported operation '{verb}'. " +
                "Only get, put, post, delete, options, head, patch and query operations are supported.");
        }

        return true;
    }

    // Maps the operation key to a fixed Refit attribute name, never echoing the key itself.
    private static string? GetVerbAttributeName(string verb) =>
        verb.ToLowerInvariant() switch
        {
            "get" => "Get",
            "put" => "Put",
            "post" => "Post",
            "delete" => "Delete",
            "options" => "Options",
            "head" => "Head",
            "patch" => "Patch",
            _ => null,
        };

    // OpenAPI 3.2 QUERY operations. Refit has no QUERY attribute, and Refit.QueryAttribute
    // is the parameter attribute, so the client gets its own HttpMethodAttribute subclass.
    private static bool IsQuery(string verb) =>
        string.Equals(verb, "query", StringComparison.OrdinalIgnoreCase);

    private bool IsGeneratedQueryOperation(OpenApiOperationInfo op) =>
        IsQuery(op.Verb) && (settings.GenerateDeprecatedOperations || !op.Operation.IsDeprecated);

    // The Refit source generator only builds the request inline when Method constructs
    // HttpMethod from a string literal; the target-typed new("QUERY") falls back to reflection (RF006).
    private GeneratedCode GenerateQueryMethodAttribute(string queryMethodAttributeTypeName) =>
        new(
            queryMethodAttributeTypeName,
            $$"""
            {{Separator}}/// <summary>Sends the request with the HTTP QUERY method.</summary>
            {{Separator}}{{GetGeneratedCodeAttribute()}}
            {{Separator}}[global::System.AttributeUsage(global::System.AttributeTargets.Method)]
            {{Separator}}{{settings.TypeAccessibility.ToString().ToLowerInvariant()}} sealed class {{queryMethodAttributeTypeName}} : global::Refit.HttpMethodAttribute
            {{Separator}}{
            {{Separator}}{{Separator}}/// <summary>Initializes a new instance with the relative path of the endpoint.</summary>
            {{Separator}}{{Separator}}public {{queryMethodAttributeTypeName}}(string path) : base(path)
            {{Separator}}{{Separator}}{
            {{Separator}}{{Separator}}}

            {{Separator}}{{Separator}}/// <inheritdoc />
            {{Separator}}{{Separator}}public override global::System.Net.Http.HttpMethod Method => new global::System.Net.Http.HttpMethod("QUERY");
            {{Separator}}}
            """)
        {
            IsInterface = false,
        };

    private GeneratedCode GenerateSingleInterface(
        List<OpenApiOperationInfo> operations,
        IInterfacePartitioning partitioning,
        string title,
        HashSet<string> knownInterfaceIdentifiers,
        string queryMethodAttributeTypeName)
    {
        var baseOperationName = operations.Count > 0 ? GetBaseOperationName(operations[0]) : string.Empty;
        var rawInterfaceName = partitioning.GetInterfaceName(string.Empty, title, baseOperationName);
        var interfaceNameSuffix = partitioning.GetInterfaceNameSuffix();
        var interfaceName = IdentifierUtils.Counted(knownInterfaceIdentifiers, rawInterfaceName, interfaceNameSuffix);
        knownInterfaceIdentifiers.Add(interfaceName);

        var code = new StringBuilder();
        var dynamicQuerystringParametersCodeBuilder = new StringBuilder();
        var representativeOperation = operations.Count > 0
            ? operations[0]
            : new(string.Empty, string.Empty, new());
        partitioning.AppendInterfaceDocumentation(
            document,
            docGenerator,
            string.Empty,
            representativeOperation,
            code);

        var interfaceDeclaration = GenerateInterfaceDeclaration(interfaceName, partitioning.IsSingleInterface);
        code.AppendLine(interfaceDeclaration);
        code.AppendLine($"{Separator}{{");

        var knownMethodIdentifiers = new Dictionary<string, HashSet<string>>();
        var reservedMethodNames = GetReservedMethodNames(operations, interfaceName, partitioning);

        foreach (var op in operations)
        {
            foreach (var parameterType in GenerateMethod(
                op,
                interfaceName,
                partitioning,
                knownMethodIdentifiers,
                knownInterfaceIdentifiers,
                queryMethodAttributeTypeName,
                reservedMethodNames,
                code))
            {
                dynamicQuerystringParametersCodeBuilder.AppendLine(parameterType.Content);
            }
        }

        code.AppendLine($"{Separator}}}");
        code.AppendLine(dynamicQuerystringParametersCodeBuilder.ToString());

        return new(interfaceName, code.ToString());
    }

    private IEnumerable<GeneratedCode> GenerateMultipleInterface(
        List<OpenApiOperationInfo> operations,
        IInterfacePartitioning partitioning,
        string title,
        HashSet<string> knownInterfaceIdentifiers,
        string queryMethodAttributeTypeName)
    {
        var representativeOperation = operations[0];
        var baseOperationName = GetBaseOperationName(representativeOperation);
        var groupKey = partitioning.GetGroupKey(representativeOperation);
        var rawInterfaceName = partitioning.GetInterfaceName(groupKey, title, baseOperationName);
        var interfaceNameSuffix = partitioning.GetInterfaceNameSuffix();
        var interfaceName = IdentifierUtils.Counted(knownInterfaceIdentifiers, rawInterfaceName, interfaceNameSuffix);
        knownInterfaceIdentifiers.Add(interfaceName);

        var code = new StringBuilder();
        partitioning.AppendInterfaceDocumentation(document, docGenerator, groupKey, representativeOperation, code);
        var interfaceDeclaration = GenerateInterfaceDeclaration(interfaceName, partitioning.IsSingleInterface);
        code.AppendLine(interfaceDeclaration);
        code.AppendLine($"{Separator}{{");

        var knownMethodIdentifiers = new Dictionary<string, HashSet<string>>();
        var reservedMethodNames = GetReservedMethodNames(operations, interfaceName, partitioning);

        foreach (var op in operations)
        {
            foreach (var parameterType in GenerateMethod(
                op,
                interfaceName,
                partitioning,
                knownMethodIdentifiers,
                knownInterfaceIdentifiers,
                queryMethodAttributeTypeName,
                reservedMethodNames,
                code))
            {
                yield return parameterType;
            }
        }

        code.AppendLine($"{Separator}}}");

        yield return new(interfaceName, code.ToString());
    }

    private void ValidateRoute(ParameterList parameterList)
    {
        RouteValidator.EnsureRelativeRoute(parameterList.Path);
        RouteValidator.EnsureNoLeadingCatchAll(parameterList.Path);
        if (!settings.AllowEmptyLeadingRouteParameters)
        {
            RouteValidator.EnsureRelativeAfterEmptySubstitution(parameterList.Path, parameterList.Parameters);
        }
    }

    // Returns the wrapper types (dynamic querystring and multipart form object) the method's parameters use
    private List<GeneratedCode> GenerateMethod(
        OpenApiOperationInfo op,
        string interfaceName,
        IInterfacePartitioning partitioning,
        Dictionary<string, HashSet<string>> knownMethodIdentifiers,
        HashSet<string> knownTypeIdentifiers,
        string queryMethodAttributeTypeName,
        HashSet<string> reservedMethodNames,
        StringBuilder code)
    {
        var operation = op.Operation;

        if (!settings.GenerateDeprecatedOperations && operation.IsDeprecated)
        {
            return [];
        }

        var returnType = returnTypeGenerator.Generate(operation);
        // The full attribute name, so the suffix pass cannot match it against a contract named QueryMethod
        var verb = IsQuery(op.Verb) ? queryMethodAttributeTypeName : GetVerbAttributeName(op.Verb)!;
        var baseOperationName = GetBaseOperationName(op);
        var rawMethodName = ReservedMemberNames.Avoid(
            partitioning.GetMethodName(op, interfaceName, baseOperationName),
            reservedMethodNames);
        reservedMethodNames.Add(rawMethodName);

        var operationModel = generator.CreateOperationModel(operation);
        operationModel.Path = op.Path;

        var signature = GetParameterSignature(operation, operationModel);
        var methodName = IdentifierUtils.Counted(knownMethodIdentifiers, rawMethodName, signature, reservedMethodNames);

        var dynamicQuerystringParameterType =
            partitioning.GetDynamicQuerystringParameterType(interfaceName, methodName);

        // The form object shares the namespace with the contracts and interfaces
        var formObjectParameterType = IdentifierUtils.Counted(
            knownTypeIdentifiers,
            ParameterNaming.GetFormObjectParameterType(dynamicQuerystringParameterType));

        var parameterList = parameterListBuilder.Build(
            operationModel,
            operation,
            dynamicQuerystringParameterType,
            formObjectParameterType);

        var isApiResponseType = returnTypeGenerator.IsApiResponseType(returnType);

        if (settings.GenerateXmlDocCodeComments)
        {
            docGenerator.AppendMethodDocumentation(
                operationModel,
                parameterList.Parameters,
                isApiResponseType,
                code,
                dynamicQuerystringParameterType);
        }

        foreach (var attribute in methodAttributeGenerator.Generate(operation, operationModel))
        {
            code.AppendLine($"{Separator}{Separator}{attribute}");
        }

        ValidateRoute(parameterList);
        code.AppendLine($"{Separator}{Separator}[{verb}(\"{ParameterNaming.EscapeString(parameterList.Path)}\")]")
            .AppendLine($"{Separator}{Separator}{returnType} {methodName}({parameterList.Render()});")
            .AppendLine();

        if (parameterList.Parameters.Any(parameter => parameter.IsNullable) &&
            settings is { OptionalParameters: true, ApizrSettings: not null })
        {
            var nonOptionalParameters = parameterList.Parameters.Where(parameter => !parameter.IsNullable).ToList();
            if (settings.GenerateXmlDocCodeComments)
            {
                docGenerator.AppendMethodDocumentation(
                    operationModel,
                    nonOptionalParameters,
                    isApiResponseType,
                    code,
                    dynamicQuerystringParameterType);
            }

            foreach (var attribute in methodAttributeGenerator.Generate(operation, operationModel))
            {
                code.AppendLine($"{Separator}{Separator}{attribute}");
            }

            var nonOptionalParametersString = MethodParameter.Render(nonOptionalParameters);

            code.AppendLine($"{Separator}{Separator}[{verb}(\"{ParameterNaming.EscapeString(parameterList.Path)}\")]")
                .AppendLine($"{Separator}{Separator}{returnType} {methodName}({nonOptionalParametersString});")
                .AppendLine();
        }

        var parameterTypes = new List<GeneratedCode>();
        if (parameterList.DynamicQuerystringCode is { } dynamicQuerystringParameters &&
            !string.IsNullOrWhiteSpace(dynamicQuerystringParameters))
        {
            parameterTypes.Add(new GeneratedCode(dynamicQuerystringParameterType, dynamicQuerystringParameters)
            {
                IsInterface = false,
            });
        }

        if (parameterList.FormObjectCode is { } formObjectParameters &&
            !string.IsNullOrWhiteSpace(formObjectParameters))
        {
            knownTypeIdentifiers.Add(formObjectParameterType);
            parameterTypes.Add(new GeneratedCode(formObjectParameterType, formObjectParameters)
            {
                IsInterface = false,
            });
        }

        return parameterTypes;
    }

    private string GetParameterSignature(
        OpenApiOperation operation,
        CSharpOperationModel operationModel)
    {
        var parts = new List<string>();

        foreach (var p in operationModel.Parameters
            .Where(p => !p.IsBinaryBodyParameter)
            // A header that is not generated must not make two operations look like different overloads
            .Where(p => p.Kind != OpenApiParameterKind.Header || HeaderParameterExtractor.IsGeneratedHeaderParameter(p.Name, settings))
            .OrderBy(p => p.Kind switch
            {
                OpenApiParameterKind.Path => 0,
                OpenApiParameterKind.Query => 1,
                OpenApiParameterKind.Body => 2,
                OpenApiParameterKind.Header => 3,
                OpenApiParameterKind.FormData => 4,
                _ => 99,
            }))
        {
            parts.Add(p.Type);
        }

        if (operation.RequestBody is { Content.Count: > 0 })
        {
            var contentType = operation.RequestBody.Content.Keys.First();
            parts.Add($"body:{contentType}");
        }

        return string.Join("|", parts);
    }

    // Every name the interface's operations can take, so a renamed operation cannot collide with one of them
    private HashSet<string> GetReservedMethodNames(
        List<OpenApiOperationInfo> operations,
        string interfaceName,
        IInterfacePartitioning partitioning) =>
        new(
            operations.Select(op => partitioning.GetMethodName(op, interfaceName, GetBaseOperationName(op))),
            StringComparer.Ordinal);

    private string GetBaseOperationName(OpenApiOperationInfo op)
    {
        return generator
            .BaseSettings
            .OperationNameGenerator
            .GetOperationName(document, op.Path, op.Verb, op.Operation);
    }

    private string GenerateInterfaceDeclaration(string interfaceName, bool isSingleInterface)
    {
        var inheritance = isSingleInterface && settings.GenerateDisposableClients
            ? " : IDisposable"
            : null;

        var modifier = settings.TypeAccessibility.ToString().ToLowerInvariant();
        return $"""
                {Separator}{GetGeneratedCodeAttribute()}
                {Separator}{modifier} partial interface {interfaceName}{inheritance}
                """;
    }

    private string GetGeneratedCodeAttribute() =>
        $"""
         [System.CodeDom.Compiler.GeneratedCode("Refitter", "{GetType().Assembly.GetName().Version}")]
         """;
}
