using NJsonSchema;
using NSwag;
using NSwag.CodeGeneration.CSharp.Models;

namespace Refitter.Core;

internal static class RouteParameterExtractor
{
    public static IEnumerable<MethodParameter> Extract(
        CSharpOperationModel operationModel,
        RefitGeneratorSettings settings)
    {
        var path = operationModel.Path;

        return operationModel.Parameters
            .Where(p => p.Kind == OpenApiParameterKind.Path)
            .OrderBy(p => GetUrlPosition(path, p.Name))
            .Select(p =>
            {
                EnsureSupportedPathSchema(path, p);
                var variableName = ParameterNaming.GetVariableName(p);
                return new MethodParameter(
                    ParameterTypeResolver.QualifyTransportTypeName(p.Type, settings),
                    variableName)
                {
                    Alias = ParameterAttributeFormatter.GetAlias(p.Name, variableName),
                    CanBeEmpty = p.IsNullable || CanFormatAsEmpty(p.Schema),
                };
            })
            .ToList();
    }

    private static void EnsureSupportedPathSchema(string path, CSharpParameterModel parameter)
    {
        var schema = parameter.Schema?.ActualSchema;
        var schemaType = schema?.Type;
        if (schemaType is null)
        {
            if (!string.Equals(parameter.Type, "object", StringComparison.OrdinalIgnoreCase))
                return;
        }
        else
        {
            var nonNullType = schemaType.Value & ~JsonObjectType.Null;
            if (nonNullType == JsonObjectType.None)
            {
                if (schema!.Properties.Count != 0)
                    return;
            }
            else if (!nonNullType.HasFlag(JsonObjectType.Object) || schema!.Properties.Count != 0)
            {
                return;
            }
        }

        throw new InvalidOperationException(
            $"OpenAPI path '{path}' path parameter '{parameter.Name}' uses a bare object schema, which cannot be " +
            "formatted into the request URI without exposing undeclared properties. Declare the properties or use a " +
            "scalar schema.");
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
