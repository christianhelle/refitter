using Newtonsoft.Json;

namespace Refitter.Core;

/// <summary>
/// Builds a parser error message without echoing values read from the parsed document. Newtonsoft.Json
/// messages can include a value from a referenced local schema file, which must stay on the machine
/// (GHSA-m76c-7x44-j336).
/// </summary>
internal static class ParserErrorSanitizer
{
    public static bool TryDescribe(Exception exception, out string description)
    {
        var location = FindJsonLocation(exception);
        if (location is null)
        {
            description = string.Empty;
            return false;
        }

        description = $"OpenAPI document could not be parsed{location}.";
        return true;
    }

    private static string? FindJsonLocation(Exception exception)
    {
        string? location = null;
        for (var current = exception; current is not null; current = current.InnerException)
        {
            if (current is JsonReaderException reader)
                location = FormatLocation(reader.Path, reader.LineNumber, reader.LinePosition);
            else if (current is JsonSerializationException serialization)
                location = FormatLocation(serialization.Path, serialization.LineNumber, serialization.LinePosition);
        }

        return location;
    }

    private static string FormatLocation(string? path, object? lineNumber, object? linePosition)
    {
        var pathPart = string.IsNullOrEmpty(path)
            ? string.Empty
            : $" at JSON path '{path}'";
        if (lineNumber is null)
            return pathPart;

        return $"{pathPart} (line {lineNumber}, position {linePosition})";
    }
}
