using NJsonSchema;
using NSwag;
using NSwag.CodeGeneration.CSharp.Models;

namespace Refitter.Core;

internal static class RouteParameterExtractor
{
    public static IEnumerable<MethodParameter> Extract(CSharpOperationModel operationModel)
    {
        var path = operationModel.Path;

        return operationModel.Parameters
            .Where(p => p.Kind == OpenApiParameterKind.Path)
            .OrderBy(p => GetUrlPosition(path, p.Name))
            .Select(p =>
            {
                var variableName = ParameterNaming.GetVariableName(p);
                return new MethodParameter(p.Type, variableName)
                {
                    Alias = ParameterAttributeFormatter.GetAlias(p.Name, variableName),
                    CanBeEmpty = p.IsNullable || CanFormatAsEmpty(p.Schema),
                };
            })
            .ToList();
    }

    /// <summary>
    /// Reads from the schema whether a formatted value can be empty. Numbers, booleans and date/time or
    /// GUID formatted strings always format to a non-empty value; a string, an array or an object can be
    /// empty, and an enum only counts as non-empty when none of its wire values is empty.
    /// </summary>
    private static bool CanFormatAsEmpty(JsonSchema? schema)
    {
        if (schema is null)
            return true;

        if (schema.IsEnumeration)
        {
            return schema.Enumeration.Any(
                value => value is null || (value is string text && text.Length == 0));
        }

        return schema.Type switch
        {
            JsonObjectType.Integer or JsonObjectType.Number or JsonObjectType.Boolean => false,
            JsonObjectType.String => !HasNonEmptyFormat(schema.Format),
            _ => true,
        };
    }

    private static bool HasNonEmptyFormat(string? format) =>
        format is not null &&
        new[] { "uuid", "guid", "date-time", "date", "time", "duration" }
            .Contains(format.ToLowerInvariant());

    private static int GetUrlPosition(string path, string parameterName)
    {
        var placeholder = $"{{{parameterName}}}";
        var index = path.IndexOf(placeholder, StringComparison.Ordinal);
        return index >= 0 ? index : int.MaxValue;
    }
}
