using NSwag;

namespace Refitter.Core;

/// <summary>
/// Selects security schemes from OpenAPI security requirements. Separate requirement objects are
/// alternatives, while schemes listed in the same object are jointly required. Generated methods can
/// only represent one alternative, so the first supported requirement is used instead of flattening
/// every alternative into the same request (GHSA-5x38-g8m3-vjjc).
/// </summary>
internal static class SecurityRequirementSelector
{
    public static IReadOnlyList<OpenApiSecurityScheme> SelectSupportedSchemes(
        IEnumerable<OpenApiSecurityRequirement> requirements,
        IDictionary<string, OpenApiSecurityScheme> securityDefinitions,
        string? securitySchemeFilter,
        Func<OpenApiSecurityScheme, bool> isSupported)
    {
        foreach (var requirement in requirements)
        {
            var schemes = new List<OpenApiSecurityScheme>();
            foreach (var securitySchemeName in requirement.Keys)
            {
                if ((securitySchemeFilter != null && securitySchemeName != securitySchemeFilter) ||
                    !securityDefinitions.TryGetValue(securitySchemeName, out var securityScheme) ||
                    !isSupported(securityScheme))
                {
                    continue;
                }

                schemes.Add(securityScheme);
            }

            if (schemes.Count > 0)
                return schemes;
        }

        return Array.Empty<OpenApiSecurityScheme>();
    }
}
