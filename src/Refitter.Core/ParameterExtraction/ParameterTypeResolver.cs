using NJsonSchema;
using NSwag.CodeGeneration.Models;

namespace Refitter.Core;

/// <summary>
/// Resolves the C# type rendered for a generated parameter from its OpenAPI schema.
/// </summary>
internal static class ParameterTypeResolver
{
    private static readonly HashSet<string> TransportTypeNames = new(StringComparer.Ordinal)
    {
        "HttpRequestMessage",
        "HttpResponseMessage",
        "Stream",
        "Task",
        "CancellationToken",
        "IApiResponse",
        "ApiException",
        "IObservable",
    };

    public static string QualifyTransportTypeName(string typeName, RefitGeneratorSettings settings)
    {
        if (settings.GenerateContracts ||
            string.IsNullOrEmpty(typeName) ||
            !TransportTypeNames.Contains(typeName))
            return typeName;

        // Consumer-owned contracts can be imported through additionalNamespaces instead of being
        // generated in the interface namespace, so resolve their namespace before qualifying.
        var contractsNamespace = settings.ContractsNamespace;
        if (string.IsNullOrWhiteSpace(contractsNamespace))
        {
            contractsNamespace = settings.AdditionalNamespaces
                .FirstOrDefault(ns => !string.IsNullOrWhiteSpace(ns));
        }

        contractsNamespace ??= settings.Namespace;
        return string.IsNullOrWhiteSpace(contractsNamespace)
            ? typeName
            : $"global::{contractsNamespace}.{typeName}";
    }

    public static string FindSupportedType(string typeName, bool isFile = false)
    {
        if (!isFile)
            return typeName;

        if (typeName is "FileResponse" or "FileParameter")
            return "StreamPart";

        if (typeName.Contains("FileParameter") || typeName.Contains("FileResponse"))
        {
            return typeName
                .Replace("FileParameter", "StreamPart")
                .Replace("FileResponse", "StreamPart");
        }

        return typeName;
    }

    private static string TrimImportedNamespaces(string returnTypeParameter) =>
        returnTypeParameter.StartsWith("System.Collections.Generic.", StringComparison.OrdinalIgnoreCase)
            ? returnTypeParameter.Replace("System.Collections.Generic.", string.Empty)
            : returnTypeParameter;

    public static string ResolveType(string typeName) =>
        TrimImportedNamespaces(FindSupportedType(typeName));

    public static string GetParameterType(
        ParameterModelBase parameterModel,
        RefitGeneratorSettings settings)
    {
        var type = TrimImportedNamespaces(
                FindSupportedType(
                    parameterModel.Type,
                    parameterModel.IsFile));

        type = QualifyTransportTypeName(type, settings);

        if (settings.OptionalParameters &&
            !type.EndsWith('?') &&
            (parameterModel.IsNullable || parameterModel.IsOptional || !parameterModel.IsRequired))
            type += "?";

        return type;
    }

    // OpenAPI header parameters always use style: simple (comma-separated values), and Refit sends
    // header values with ToString(), so arrays are exposed as the already-joined string
    public static string GetHeaderParameterType(
        ParameterModelBase parameterModel,
        RefitGeneratorSettings settings)
    {
        var type = GetParameterType(parameterModel, settings);
        if (!parameterModel.IsArray)
            return type;

        return type.EndsWith('?') ? "string?" : "string";
    }

    public static string GetQueryParameterType(
        ParameterModelBase parameterModel,
        RefitGeneratorSettings settings)
    {
        var type = GetParameterType(parameterModel, settings);

        if (parameterModel.IsQuery &&
            parameterModel.Type.Equals("object", StringComparison.OrdinalIgnoreCase))
            type = "string";

        return type;
    }

    public static string GetCSharpType(JsonSchema propertySchema, RefitGeneratorSettings settings)
    {
        // OpenAPI 3.1 represents a nullable scalar as a type array, which NJsonSchema parses as
        // the scalar flag combined with Null. The null flag does not change the underlying C# type.
        var schemaType = propertySchema.Type & ~JsonObjectType.Null;
        var type = schemaType switch
        {
            JsonObjectType.String => "string",
            JsonObjectType.Integer => GetIntegerTypeName(propertySchema, settings),
            JsonObjectType.Number => "double",
            JsonObjectType.Boolean => "bool",
            JsonObjectType.Array => GetArrayType(propertySchema, settings),
            JsonObjectType.Object => "object",
            _ => "object"
        };

        if (settings.OptionalParameters && propertySchema.IsNullable(SchemaType.OpenApi3))
        {
            type += "?";
        }

        return type;
    }

    public static string GetIntegerTypeName(JsonSchema schema, RefitGeneratorSettings settings)
    {
        if (schema.Format == "int64")
            return "long";
        if (schema.Format == "int32")
            return "int";

        var integerType = settings.CodeGeneratorSettings?.IntegerType ?? IntegerType.Int32;
        return integerType == IntegerType.Int64 ? "long" : "int";
    }

    public static string GetArrayType(JsonSchema arraySchema, RefitGeneratorSettings settings)
    {
        if (arraySchema.Item != null)
        {
            var itemType = GetCSharpType(arraySchema.Item, settings);
            return $"{itemType}[]";
        }

        return "object[]";
    }
}
