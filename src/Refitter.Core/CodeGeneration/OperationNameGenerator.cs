using System.Diagnostics.CodeAnalysis;
using NSwag;
using NSwag.CodeGeneration.OperationNameGenerators;
using GeneratorType = Refitter.Core.OperationNameGeneratorTypes;

namespace Refitter.Core;

internal class OperationNameGenerator : IOperationNameGenerator
{
    private readonly IOperationNameGenerator defaultGenerator;
    private readonly IPartitioningConfiguration partitioning;
    private readonly INamingConfiguration namingConfiguration;
    private readonly IOperationNameGenerator collisionFallbackGenerator =
        new MultipleClientsFromFirstTagAndPathSegmentsOperationNameGenerator();
    private readonly Dictionary<string, string> collisionFallbackNames = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string> operationNames = new(StringComparer.Ordinal);

    public OperationNameGenerator(
        OpenApiDocument document,
        IPartitioningConfiguration partitioning,
        INamingConfiguration namingConfiguration)
    {
        this.partitioning = partitioning;
        this.namingConfiguration = namingConfiguration;
        switch (partitioning.OperationNameGenerator)
        {
            case GeneratorType.MultipleClientsFromOperationId:
                defaultGenerator = new MultipleClientsFromOperationIdOperationNameGenerator();
                break;

            case GeneratorType.MultipleClientsFromPathSegments:
                defaultGenerator = new MultipleClientsFromPathSegmentsOperationNameGenerator();
                break;

            case GeneratorType.MultipleClientsFromFirstTagAndOperationId:
                defaultGenerator = new MultipleClientsFromFirstTagAndOperationIdGenerator();
                break;

            case GeneratorType.MultipleClientsFromFirstTagAndOperationName:
                defaultGenerator = new MultipleClientsFromFirstTagAndOperationNameGenerator();
                break;

            case GeneratorType.MultipleClientsFromFirstTagAndPathSegments:
                defaultGenerator = new MultipleClientsFromFirstTagAndPathSegmentsOperationNameGenerator();
                break;

            case GeneratorType.SingleClientFromOperationId:
                defaultGenerator = new SingleClientFromOperationIdOperationNameGenerator();
                break;

            case GeneratorType.SingleClientFromPathSegments:
                defaultGenerator = new SingleClientFromPathSegmentsOperationNameGenerator();
                break;

            default:
                defaultGenerator = new MultipleClientsFromOperationIdOperationNameGenerator();
                collisionFallbackNames = CreateCollisionFallbackNames(document);
                break;
        }
    }

    [ExcludeFromCodeCoverage]
    public bool SupportsMultipleClients => defaultGenerator.SupportsMultipleClients;

    [ExcludeFromCodeCoverage]
    public string GetClientName(OpenApiDocument document, string path, string httpMethod, OpenApiOperation operation)
    {
        return defaultGenerator.GetClientName(document, path, httpMethod, operation);
    }

    public string GetOperationName(
        OpenApiDocument document,
        string path,
        string httpMethod,
        OpenApiOperation operation)
    {
        var key = GetOperationKey(path, httpMethod);
        if (collisionFallbackNames.TryGetValue(key, out var fallbackName))
            return fallbackName;

        // NSwag's GenerateOperationIds mutates duplicate or missing operationIds after this
        // generator is constructed, so keep the name resolved from the original specification.
        if (operationNames.TryGetValue(key, out var operationName))
            return operationName;

        return NormalizeOperationName(
            defaultGenerator.GetOperationName(document, path, httpMethod, operation));
    }

    private Dictionary<string, string> CreateCollisionFallbackNames(OpenApiDocument document)
    {
        var ungroupedTitle = partitioning.MultipleInterfaces == MultipleInterfaces.ByTag
            ? ClientNaming.Create(namingConfiguration.Naming, document.Info?.Title)
                .Title
                .CapitalizeFirstCharacter()
            : string.Empty;
        var operations = new List<(string Key, string GroupKey, string Path, string HttpMethod, OpenApiOperation Operation, string Name)>();
        foreach (var path in document.Paths)
        {
            foreach (var operation in path.Value)
            {
                var key = GetOperationKey(path.Key, operation.Key);
                var hasExplicitOperationId = !string.IsNullOrWhiteSpace(operation.Value.OperationId);
                var name = hasExplicitOperationId
                    ? NormalizeOperationName(
                        defaultGenerator.GetOperationName(document, path.Key, operation.Key, operation.Value))
                    : string.Empty;

                if (hasExplicitOperationId && !string.IsNullOrWhiteSpace(name))
                    operationNames[key] = name;

                operations.Add((
                    key,
                    GetCollisionGroupKey(operation.Value, ungroupedTitle),
                    path.Key,
                    operation.Key,
                    operation.Value,
                    name));
            }
        }

        var nameCounts = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var operation in operations.Where(operation => !string.IsNullOrWhiteSpace(operation.Name)))
        {
            var countKey = GetCollisionKey(operation.GroupKey, operation.Name);
            nameCounts[countKey] = nameCounts.TryGetValue(countKey, out var count) ? count + 1 : 1;
        }

        // Fallback names must never reuse the emitted method name of an operation with an explicit
        // operationId. Otherwise a colliding operation can take over the method name of an existing
        // operation and bind it to a different verb or route. Operations without operationIds keep
        // their existing fallback naming, including valid overloads that share a name with
        // different parameters.
        var reservedNamesByGroup = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
        foreach (var operation in operations.Where(operation => !string.IsNullOrWhiteSpace(operation.Operation.OperationId)))
        {
            if (!reservedNamesByGroup.TryGetValue(operation.GroupKey, out var reservedNames))
            {
                reservedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                reservedNamesByGroup[operation.GroupKey] = reservedNames;
            }

            reservedNames.Add(operation.Name);
        }

        var fallbackNames = new Dictionary<string, string>(StringComparer.Ordinal);
        var isByEndpoint = partitioning.MultipleInterfaces == MultipleInterfaces.ByEndpoint;
        var assignedNamesByGroup = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
        var assignedByEndpointNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var noIdOperations = operations.Where(operation => string.IsNullOrWhiteSpace(operation.Name));
        var collidingExplicitOperations = operations.Where(
            operation => !string.IsNullOrWhiteSpace(operation.Name) &&
                         nameCounts[GetCollisionKey(operation.GroupKey, operation.Name)] > 1);

        // Operations without an operationId keep their existing path-derived names and may share an
        // overload as they always have. Colliding explicit operationIds must choose a name unused by any
        // method in the group so they cannot add a better overload that steals an existing call.
        foreach (var operation in noIdOperations)
            AssignFallbackName(operation, avoidAssignedNames: false);

        foreach (var operation in collidingExplicitOperations)
            AssignFallbackName(operation, avoidAssignedNames: true);

        void AssignFallbackName(
            (string Key, string GroupKey, string Path, string HttpMethod, OpenApiOperation Operation, string Name) operation,
            bool avoidAssignedNames)
        {
            var fallbackName = NormalizeOperationName(
                collisionFallbackGenerator.GetOperationName(
                    document,
                    operation.Path,
                    operation.HttpMethod,
                    operation.Operation));
            var baseName = string.IsNullOrWhiteSpace(fallbackName) ? "Operation" : fallbackName;
            reservedNamesByGroup.TryGetValue(operation.GroupKey, out var reservedNames);
            if (!assignedNamesByGroup.TryGetValue(operation.GroupKey, out var assignedNames))
            {
                assignedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                assignedNamesByGroup[operation.GroupKey] = assignedNames;
            }

            var candidate = baseName;
            var suffix = 2;
            while ((reservedNames?.Contains(candidate) ?? false) ||
                   (avoidAssignedNames && assignedNames.Contains(candidate)) ||
                   (isByEndpoint && assignedByEndpointNames.Contains(candidate)))
            {
                candidate = baseName + suffix;
                suffix++;
            }

            assignedNames.Add(candidate);
            if (isByEndpoint)
                assignedByEndpointNames.Add(candidate);

            fallbackNames[operation.Key] = candidate;
        }

        return fallbackNames;
    }

    private string GetCollisionGroupKey(OpenApiOperation operation, string ungroupedTitle)
    {
        return partitioning.MultipleInterfaces == MultipleInterfaces.ByTag
            ? GetByTagGroupKey(operation, ungroupedTitle)
            : string.Empty;
    }

    private static string GetByTagGroupKey(OpenApiOperation operation, string ungroupedTitle)
    {
        var tag = operation.Tags?.FirstOrDefault();
        var groupName = string.IsNullOrWhiteSpace(tag)
            ? ungroupedTitle
#pragma warning disable S8969 // netstandard2.0 lacks nullability annotations
            : tag!.SanitizeControllerTag();
#pragma warning restore S8969

        return "\0tag:" + groupName;
    }

    private static string GetCollisionKey(string groupKey, string name) =>
        groupKey + "\0" + name.ToUpperInvariant();

    private static string NormalizeOperationName(string operationName) =>
        operationName
            .ConvertKebabCaseToPascalCase()
            .ConvertSnakeCaseToPascalCase()
            .ConvertRouteToCamelCase()
            .ConvertSpacesToPascalCase()
            .ConvertColonsToPascalCase()
            .Sanitize()
            .CapitalizeFirstCharacter();

    private static string GetOperationKey(string path, string httpMethod) =>
        path.TrimStart('/') + "\0" + httpMethod;
}
