using NSwag;
using NSwag.CodeGeneration.CSharp.Models;

namespace Refitter.Core;

internal static class HeaderParameterExtractor
{
    /// <summary>
    /// Headers that choose the request target or frame the message. A parameter for one of them would let the
    /// OpenAPI document (through its default) decide where an authenticated request is sent, for example the
    /// virtual host selected by <c>Host</c>, or produce malformed framing. See GHSA-79v9-8fxw-f76q and
    /// GHSA-p8rx-gj49-4f86.
    /// </summary>
    private static readonly HashSet<string> RestrictedHeaders = new(StringComparer.OrdinalIgnoreCase)
    {
        "Host",
        "Content-Length",
        "Transfer-Encoding",
        "Connection",
        "Expect",
        "Upgrade",
        "TE",
        "Trailer",
        "Keep-Alive",
        "Proxy-Connection",
    };

    public static IEnumerable<MethodParameter> Extract(
        CSharpOperationModel operationModel,
        OpenApiOperation operation,
        RefitGeneratorSettings settings)
    {
        var headerParameters = settings.GenerateOperationHeaders
            ? GetOperationHeaderParameters(operationModel, settings)
            : new List<MethodParameter>();

        if (settings.AuthenticationHeaderStyle == AuthenticationHeaderStyle.Parameter)
        {
            headerParameters.AddRange(GetAuthenticationHeaderParameters(operationModel, operation, settings));
        }

        return headerParameters;
    }

    /// <summary>
    /// Whether an OpenAPI header parameter named <paramref name="name"/> becomes a generated parameter. The
    /// method signature used to tell overloads apart must use the same answer, so a header that is not
    /// generated cannot make two otherwise identical operations look different.
    /// </summary>
    internal static bool IsGeneratedHeaderParameter(string name, RefitGeneratorSettings settings)
    {
        if (!settings.GenerateOperationHeaders || RestrictedHeaders.Contains(name))
            return false;

        return !settings.IgnoredOperationHeaders
            .Select(header => header?.Trim())
            .Any(header => !string.IsNullOrEmpty(header) &&
                           string.Equals(header, name, StringComparison.OrdinalIgnoreCase));
    }

    private static List<MethodParameter> GetOperationHeaderParameters(
        CSharpOperationModel operationModel,
        RefitGeneratorSettings settings)
    {
        return operationModel.Parameters
            .Where(p => p.Kind == OpenApiParameterKind.Header && p.IsHeader)
            .Where(p => IsGeneratedHeaderParameter(p.Name, settings))
            .Select(p =>
            {
                var variableName = ParameterNaming.GetVariableName(p);
                return new MethodParameter(ParameterTypeResolver.GetHeaderParameterType(p, settings), variableName)
                {
                    Attributes = [GetHeaderAttribute(p.Name)],
                };
            })
            .ToList();
    }

    private static IEnumerable<MethodParameter> GetAuthenticationHeaderParameters(
        CSharpOperationModel operationModel,
        OpenApiOperation operation,
        RefitGeneratorSettings settings)
    {
        var document = operation.Parent.Parent;
        var securitySchemes = SecurityRequirementSelector.SelectSupportedSchemes(
            operationModel.Security,
            document.SecurityDefinitions,
            settings.SecurityScheme,
            securityScheme =>
                securityScheme is { Type: OpenApiSecuritySchemeType.ApiKey, In: OpenApiSecurityApiKeyLocation.Header } ||
                securityScheme is { Type: OpenApiSecuritySchemeType.Http } &&
                string.Equals(securityScheme.Scheme, "bearer", StringComparison.OrdinalIgnoreCase));

        foreach (var securityScheme in securitySchemes)
        {
            if (securityScheme.Type == OpenApiSecuritySchemeType.ApiKey
                && securityScheme.In == OpenApiSecurityApiKeyLocation.Header
                && !operationModel.Parameters.Any(p => p.Kind == OpenApiParameterKind.Header && p.IsHeader && p.Name == securityScheme.Name))
            {
                yield return new MethodParameter("string", ParameterNaming.ReplaceUnsafeCharacters(securityScheme.Name))
                {
                    Attributes = [GetHeaderAttribute(securityScheme.Name)],
                };
            }
            else if (securityScheme is { Type: OpenApiSecuritySchemeType.Http }
                && string.Equals(securityScheme.Scheme, "bearer", StringComparison.OrdinalIgnoreCase))
            {
                yield return new MethodParameter("string", "bearerToken")
                {
                    Attributes = [GetHeaderAttribute("Authorization: Bearer")],
                };
            }
        }
    }

    private static string GetHeaderAttribute(string name) =>
        $"Header(\"{ParameterNaming.EscapeString(name)}\")";
}
