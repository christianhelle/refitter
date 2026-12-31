using System.Text.RegularExpressions;
using NJsonSchema;
using NSwag;

namespace Refitter.Core;

internal class ReturnTypeGenerator(
    ICodeGenerationConfiguration codeGeneration,
    CustomCSharpClientGenerator generator)
{
    private static readonly Regex HttpResponseMessageTypeRegex = new(
        "(Task|IObservable)<HttpResponseMessage>",
        RegexOptions.Compiled,
        TimeSpan.FromSeconds(1));

    private static readonly Regex StreamTypeRegex = new(
        "(Task|IObservable)<Stream>",
        RegexOptions.Compiled,
        TimeSpan.FromSeconds(1));

    private static readonly Regex ApiResponseTypeRegex = new(
        "(Task|IObservable)<(I)?ApiResponse(<[\\w<>]+>)?>",
        RegexOptions.Compiled,
        TimeSpan.FromSeconds(1));

    public string Generate(OpenApiOperation operation)
    {
        if (codeGeneration.ResponseTypeOverride.TryGetValue(operation.OperationId, out var type))
        {
            return type is null or "void"
                ? GetAsyncOperationType(true)
                : $"{GetAsyncOperationType(false)}<{TrimImportedNamespaces(type)}>";
        }

        if (IsFileStreamResponse(operation))
        {
            return $"{GetAsyncOperationType(false)}<global::System.IO.Stream>";
        }

        if (ShouldGenerateIAsyncEnumerable() &&
            TryGetStreamingResponseSchema(operation, out var streamingSchema))
        {
            return GetStreamingReturnType(streamingSchema);
        }

        var successCodes = new[] { "200", "201", "202", "203", "206" };
        var returnTypeParameter = successCodes
            .Where(operation.Responses.ContainsKey)
            .Select(code => GetTypeName(code, operation))
            .FirstOrDefault();

        if (returnTypeParameter == null && operation.Responses.ContainsKey("2XX"))
        {
            returnTypeParameter = GetTypeName("2XX", operation);
        }

        if (returnTypeParameter == null && operation.Responses.ContainsKey("default"))
        {
            returnTypeParameter = GetTypeName("default", operation);
        }

        return GetReturnType(returnTypeParameter);
    }

    public static bool ReturnsHttpResponseMessage(string code) =>
        HttpResponseMessageTypeRegex.IsMatch(code);

    public static bool ReturnsStream(string code) =>
        StreamTypeRegex.IsMatch(code);

    public bool IsApiResponseType(string typeName)
    {
        return HttpResponseMessageTypeRegex.IsMatch(typeName) ||
               ApiResponseTypeRegex.IsMatch(typeName);
    }

    public static bool IsFileStreamResponse(OpenApiOperation operation)
    {
        var successCodes = new[] { "200", "201", "202", "203", "206", "2XX" };

        foreach (var code in successCodes)
        {
            if (!operation.Responses.TryGetValue(code, out var apiResponse))
                continue;

            var response = apiResponse.ActualResponse;

            if (response.Content?.Any() != true)
                continue;

            foreach (var contentEntry in response.Content.Where(entry => IsFileContentType(entry.Key)))
            {
                var schema = contentEntry.Value?.Schema;
                if (schema?.Format == "binary" || schema?.Type == NJsonSchema.JsonObjectType.File)
                    return true;
            }
        }

        return false;
    }

    private static bool IsFileContentType(string contentType)
    {
        return
            contentType.StartsWith("application/octet-stream", StringComparison.OrdinalIgnoreCase) ||
            contentType.StartsWith("application/pdf", StringComparison.OrdinalIgnoreCase) ||
            contentType.StartsWith("application/vnd", StringComparison.OrdinalIgnoreCase) ||
            contentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase) ||
            contentType.StartsWith("video/", StringComparison.OrdinalIgnoreCase) ||
            contentType.StartsWith("audio/", StringComparison.OrdinalIgnoreCase) ||
            contentType.StartsWith("application/zip", StringComparison.OrdinalIgnoreCase) ||
            contentType.StartsWith("application/gzip", StringComparison.OrdinalIgnoreCase) ||
            (contentType.StartsWith("application/x-", StringComparison.OrdinalIgnoreCase) &&
             !contentType.StartsWith("application/x-www-form-urlencoded", StringComparison.OrdinalIgnoreCase));
    }

    private static readonly string[] StreamingContentTypes =
    [
        "application/x-ndjson",
        "application/jsonl",
        "application/x-jsonlines",
        "text/event-stream",
    ];

    private static bool TryGetStreamingResponseSchema(OpenApiOperation operation, out JsonSchema? schema)
    {
        var successCodes = new[] { "200", "201", "202", "203", "206", "2XX", "default" };

        foreach (var code in successCodes)
        {
            if (operation.Responses.TryGetValue(code, out var apiResponse) &&
                TryGetStreamingResponseSchema(apiResponse.ActualResponse, operation.ActualProduces, out schema))
            {
                return true;
            }
        }

        schema = null;
        return false;
    }

    private static bool TryGetStreamingResponseSchema(
        OpenApiResponse response,
        IEnumerable<string> produces,
        out JsonSchema? schema)
    {
        foreach (var contentEntry in response.Content.Where(entry => IsStreamingContentType(entry.Key)))
        {
            schema = contentEntry.Value?.Schema;
            if (!IsPrimitiveSchema(schema))
                return true;
        }

        // Swagger 2.0 has no per-media-type schema, so the produces list is the only
        // signal. A document-level produces list applies to every operation, so require
        // all of them to be streaming - otherwise a single streaming entry alongside
        // application/json would turn every operation in the document into a stream.
        schema = response.Schema;
        if (IsStreamingOnly(produces) && !IsPrimitiveSchema(schema))
            return true;

        schema = null;
        return false;
    }

    private static bool IsStreamingOnly(IEnumerable<string> produces)
    {
        bool any = false;
        foreach (string contentType in produces)
        {
            if (!IsStreamingContentType(contentType))
                return false;

            any = true;
        }

        return any;
    }

    private static bool IsStreamingContentType(string contentType)
    {
        int separatorIndex = contentType.IndexOf(';');
        string mediaType = separatorIndex >= 0
            ? contentType.Substring(0, separatorIndex)
            : contentType;

        return StreamingContentTypes.Contains(mediaType.Trim(), StringComparer.OrdinalIgnoreCase);
    }

    private static bool IsPrimitiveSchema(JsonSchema? schema)
    {
        if (schema is null)
            return false;

        JsonSchema actual = schema.ActualTypeSchema ?? schema;
        JsonObjectType type = actual.Type & ~JsonObjectType.Null;
        return type is JsonObjectType.String
            or JsonObjectType.Number
            or JsonObjectType.Integer
            or JsonObjectType.Boolean;
    }

    private string GetStreamingReturnType(JsonSchema? schema)
    {
        JsonSchema? itemSchema = schema?.Type == NJsonSchema.JsonObjectType.Array
            ? schema.Item
            : schema;
        string itemTypeName = itemSchema is null
            ? "object"
            : generator.GetTypeName(itemSchema, false, null);

        return $"IAsyncEnumerable<{TrimImportedNamespaces(itemTypeName)}>";
    }

    private bool ShouldGenerateIAsyncEnumerable()
    {
        return codeGeneration is not RefitGeneratorSettings settings || settings.ReturnIAsyncEnumerable;
    }

    private static JsonSchema? GetPreferredResponseSchema(OpenApiResponse response)
    {
        foreach (var contentEntry in response.Content)
        {
            if (IsStreamingContentType(contentEntry.Key))
                continue;

            return contentEntry.Value?.Schema ?? response.Schema;
        }

        return response.Schema;
    }

    private string GetTypeName(string code, OpenApiOperation operation)
    {
        var schema = GetPreferredResponseSchema(operation.Responses[code].ActualResponse);
        var typeName = generator.GetTypeName(schema, false, null);

        // Without generated contracts, an unqualified schema type named HttpResponseMessage binds to
        // System.Net.Http.HttpResponseMessage and returns the raw response instead of a DTO
        // (GHSA-gxv3-886m-5j54).
        if (!codeGeneration.GenerateContracts &&
            string.Equals(typeName, nameof(System.Net.Http.HttpResponseMessage), StringComparison.Ordinal) &&
            generator.Settings.CSharpGeneratorSettings.Namespace is { Length: > 0 } contractsNamespace)
        {
            typeName = $"global::{contractsNamespace}.{typeName}";
        }

        if (!string.IsNullOrWhiteSpace(codeGeneration.CodeGeneratorSettings?.ArrayType) &&
            schema?.Type == NJsonSchema.JsonObjectType.Array)
        {
            typeName = typeName
#pragma warning disable S8969 // netstandard2.0 lacks nullability annotations
                .Replace("ICollection", codeGeneration.CodeGeneratorSettings!.ArrayType)
#pragma warning restore S8969
                .Replace("IEnumerable", codeGeneration.CodeGeneratorSettings.ArrayType);
        }

        return typeName;
    }

    private string GetReturnType(string? returnTypeParameter)
    {
        return returnTypeParameter is null or "void"
            ? GetDefaultReturnType()
            : GetConfiguredReturnType(returnTypeParameter);
    }

    private string GetDefaultReturnType()
    {
        var asyncType = GetAsyncOperationType(true);
        return codeGeneration.ReturnIApiResponse
            ? $"{asyncType}<IApiResponse>"
            : asyncType;
    }

    private string GetConfiguredReturnType(string returnTypeParameter)
    {
        var asyncType = GetAsyncOperationType(false);
        return codeGeneration.ReturnIApiResponse
            ? $"{asyncType}<IApiResponse<{TrimImportedNamespaces(returnTypeParameter)}>>"
            : $"{asyncType}<{TrimImportedNamespaces(returnTypeParameter)}>";
    }

    private string GetAsyncOperationType(bool withVoidReturnType)
    {
        var type = withVoidReturnType ? "<Unit>" : string.Empty;
        if (codeGeneration.ReturnIObservable)
            return "IObservable" + type;

        // Task<T> still binds to System.Threading.Tasks.Task<T> by arity, but a plain
        // Task would bind to a generated contract named Task.
        return withVoidReturnType && generator.HasGeneratedType("Task")
            ? "System.Threading.Tasks.Task"
            : "Task";
    }

    private static string TrimImportedNamespaces(string returnTypeParameter) =>
        returnTypeParameter.StartsWith("System.Collections.Generic.", StringComparison.OrdinalIgnoreCase)
            ? returnTypeParameter.Replace("System.Collections.Generic.", string.Empty)
            : returnTypeParameter;
}
