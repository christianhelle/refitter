using System.Text.RegularExpressions;

namespace Refitter.Core.Validation;

/// <summary>
/// Rejects routes that Refit would resolve as network-path references. A route starting with two
/// slashes (or a slash and a backslash, which .NET treats the same way for http) replaces the host of
/// the configured base address, so the request and its Authorization header go to another host.
/// See GHSA-7hgj-q592-v892.
/// <para>
/// A route can also become a network-path reference at runtime when a leading path parameter is empty
/// (GHSA-5fp8-rj9f-m86r), for example <c>/{id}/host/capture</c> with an empty <c>id</c> becomes
/// <c>//host/capture</c>. <see cref="EnsureRelativeAfterEmptySubstitution"/> rejects such routes at generation time.
/// </para>
/// </summary>
internal static class RouteValidator
{
    private static readonly Regex PlaceholderPattern = new(
        @"\{([^{}]*)\}",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    /// <summary>
    /// Types that Refit cannot format as an empty string. Nullable and reference types are not listed,
    /// so they are treated as possibly empty.
    /// </summary>
    private static readonly HashSet<string> NonEmptyTypes = new(StringComparer.Ordinal)
    {
        "int", "long", "short", "byte", "sbyte", "uint", "ulong", "ushort", "float", "double", "decimal", "bool",
        "Guid", "System.Guid",
        "DateTime", "System.DateTime",
        "DateTimeOffset", "System.DateTimeOffset",
        "TimeSpan", "System.TimeSpan",
        "DateOnly", "System.DateOnly",
        "TimeOnly", "System.TimeOnly",
    };

    internal static bool IsRelativeRoute(string? route) =>
        !string.IsNullOrEmpty(route)
        && route![0] == '/'
        && (route.Length == 1 || (route[1] != '/' && route[1] != '\\'));

    internal static void EnsureRelativeRoute(string? route)
    {
        if (!IsRelativeRoute(route))
        {
            throw new InvalidOperationException(
                $"OpenAPI path '{route}' is rejected: it must start with a single '/' because a path starting " +
                "with two slashes or a backslash would be resolved as a different host.");
        }
    }

    /// <summary>
    /// Rejects a route that would not be relative if its path parameters were substituted with empty values
    /// where that is possible. A placeholder bound to a non-nullable value type, <c>Guid</c> or a date/time type
    /// is replaced with a non-empty stand-in, since such a value cannot format as an empty string. Every other
    /// placeholder, including unmatched ones, is replaced with an empty string.
    /// See GHSA-5fp8-rj9f-m86r.
    /// </summary>
    internal static void EnsureRelativeAfterEmptySubstitution(string route, IReadOnlyList<MethodParameter> parameters)
    {
        string substituted = PlaceholderPattern.Replace(
            route,
            match => IsNonEmpty(match.Groups[1].Value, parameters) ? "x" : string.Empty);

        if (!IsRelativeRoute(substituted))
        {
            throw new InvalidOperationException(
                $"OpenAPI path '{route}' is rejected: an empty value for a leading path parameter would make " +
                "the route start with two slashes, which would be resolved as a different host. " +
                "Make the parameter a non-string type such as integer or a GUID, or move it after a literal path segment. " +
                "To accept this route, set allowEmptyLeadingRouteParameters in the .refitter file or pass " +
                "--allow-empty-leading-route-parameters. That is only safe when callers never pass an empty or null value for that parameter.");
        }
    }

    private static bool IsNonEmpty(string placeholder, IReadOnlyList<MethodParameter> parameters)
    {
        MethodParameter? parameter = parameters.FirstOrDefault(
            candidate => string.Equals(candidate.BoundName, placeholder, StringComparison.Ordinal));

        return parameter is not null && NonEmptyTypes.Contains(parameter.Type);
    }
}
