using System.Diagnostics.CodeAnalysis;
using NSwag;
using NSwag.CodeGeneration.OperationNameGenerators;
using GeneratorType = Refitter.Core.OperationNameGeneratorTypes;

namespace Refitter.Core;

internal class OperationNameGenerator : IOperationNameGenerator
{
    private readonly IOperationNameGenerator defaultGenerator;
    private readonly IOperationNameGenerator collisionFallbackGenerator =
        new MultipleClientsFromFirstTagAndPathSegmentsOperationNameGenerator();
    private readonly Dictionary<string, string> collisionFallbackNames = new(StringComparer.Ordinal);

    public OperationNameGenerator(OpenApiDocument document, IPartitioningConfiguration partitioning)
    {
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
        OpenApiOperation operation) =>
        collisionFallbackNames.TryGetValue(GetOperationKey(path, httpMethod), out var fallbackName)
            ? fallbackName
            : NormalizeOperationName(
                defaultGenerator.GetOperationName(document, path, httpMethod, operation));

    private Dictionary<string, string> CreateCollisionFallbackNames(OpenApiDocument document)
    {
        var operations = new List<(string Key, string Path, string HttpMethod, OpenApiOperation Operation, string Name)>();
        foreach (var path in document.Paths)
        {
            foreach (var operation in path.Value)
            {
                var name = NormalizeOperationName(
                    defaultGenerator.GetOperationName(document, path.Key, operation.Key, operation.Value));
                operations.Add((GetOperationKey(path.Key, operation.Key), path.Key, operation.Key, operation.Value, name));
            }
        }

        var nameCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (var operation in operations)
        {
            nameCounts[operation.Name] = nameCounts.TryGetValue(operation.Name, out var count) ? count + 1 : 1;
        }

        if (!nameCounts.Values.Any(count => count > 1))
            return new Dictionary<string, string>(StringComparer.Ordinal);

        // Fallback names must never reuse any explicit operationId name. Otherwise a colliding
        // operation can take over the method name of an existing operation and bind it to a
        // different verb or route. Operations without operationIds keep their existing fallback
        // naming, including valid overloads that share a name with different parameters.
        var reservedNames = new HashSet<string>(
            operations
                .Where(operation => !string.IsNullOrWhiteSpace(operation.Operation.OperationId))
                .Select(operation => NormalizeOperationName(operation.Operation.OperationId)),
            StringComparer.OrdinalIgnoreCase);
        var fallbackNames = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var operation in operations)
        {
            if (nameCounts[operation.Name] == 1)
                continue;

            var fallbackName = NormalizeOperationName(
                collisionFallbackGenerator.GetOperationName(
                    document,
                    operation.Path,
                    operation.HttpMethod,
                    operation.Operation));
            var candidate = string.IsNullOrWhiteSpace(fallbackName) ? "Operation" : fallbackName;
            if (reservedNames.Contains(candidate))
            {
                var baseName = candidate;
                var suffix = 2;
                while (reservedNames.Contains(baseName + suffix))
                    suffix++;

                candidate = baseName + suffix;
            }

            fallbackNames[operation.Key] = candidate;
        }

        return fallbackNames;
    }

    private static string NormalizeOperationName(string operationName) =>
        operationName
            .ConvertKebabCaseToPascalCase()
            .ConvertSnakeCaseToPascalCase()
            .ConvertRouteToCamelCase()
            .ConvertSpacesToPascalCase()
            .ConvertColonsToPascalCase()
            .Sanitize()
            .CapitalizeFirstCharacter();

    private static string GetOperationKey(string path, string httpMethod) => path + "\0" + httpMethod;
}
