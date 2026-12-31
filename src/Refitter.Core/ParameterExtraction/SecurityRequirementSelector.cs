using NSwag;

namespace Refitter.Core;

/// <summary>
/// Selects security schemes from OpenAPI security requirements. Separate requirement objects are
/// alternatives, while schemes listed in the same object are jointly required. Generated methods can
/// only represent one alternative, so the first fully supported requirement is used instead of
/// flattening every alternative into the same request. A partial requirement is only used when no
/// complete requirement is available (GHSA-5x38-g8m3-vjjc).
/// </summary>
internal static class SecurityRequirementSelector
{
    public static IReadOnlyList<OpenApiSecurityScheme> SelectSupportedSchemes(
        IEnumerable<OpenApiSecurityRequirement> requirements,
        IDictionary<string, OpenApiSecurityScheme> securityDefinitions,
        string? securitySchemeFilter,
        Func<OpenApiSecurityScheme, bool> isSupported)
    {
        List<OpenApiSecurityScheme>? firstPartialRequirement = null;
        foreach (var requirement in requirements)
        {
            var schemes = new List<OpenApiSecurityScheme>();
            var hasUnsupportedScheme = false;
            foreach (var securitySchemeName in requirement.Keys)
            {
                if (securitySchemeFilter != null && securitySchemeName != securitySchemeFilter)
                    continue;

                if (!securityDefinitions.TryGetValue(securitySchemeName, out var securityScheme) ||
                    !isSupported(securityScheme))
                {
                    hasUnsupportedScheme = true;
                    continue;
                }

                schemes.Add(securityScheme);
            }

            if (schemes.Count == 0)
                continue;

            if (!hasUnsupportedScheme)
                return schemes;

            firstPartialRequirement ??= schemes;
        }

        return (IReadOnlyList<OpenApiSecurityScheme>?)firstPartialRequirement ?? Array.Empty<OpenApiSecurityScheme>();
    }
}
