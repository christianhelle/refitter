using System.Globalization;
using System.Text;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using NSwag;
using NSwag.CodeGeneration.CSharp.Models;

namespace Refitter.Core;

/// <summary>
/// Generator class for creating XML documentation.
/// </summary>
public class XmlDocumentationGenerator
{
    private readonly ICodeGenerationConfiguration codeGeneration;
    private const string Separator = "    ";
    private const string SummaryTag = "summary";
    private const string ParamKeyword = "param";

    private static readonly Dictionary<char, char> SimpleEscapes = new()
    {
        ['"'] = '"',
        ['\\'] = '\\',
        ['/'] = '/',
        ['b'] = '\b',
        ['f'] = '\f',
        ['n'] = '\n',
        ['r'] = '\r',
        ['t'] = '\t',
    };

    /// <summary>
    /// Instantiates a new instance of the <see cref="XmlDocumentationGenerator"/> class.
    /// </summary>
    /// <param name="codeGeneration">The code generation settings to use.</param>
    internal XmlDocumentationGenerator(ICodeGenerationConfiguration codeGeneration)
    {
        this.codeGeneration = codeGeneration;
    }

    /// <summary>
    /// Generates an interface description from the tags of the given OpenAPI document and appends it to the builder.
    /// </summary>
    /// <param name="document">The parent document of the controller.</param>
    /// <param name="tag">The controller tag that the endpoints were grouped by.</param>
    /// <param name="code">The builder to append the documentation to.</param>
    public void AppendInterfaceDocumentationByTag(OpenApiDocument document, string tag, StringBuilder code)
    {
        if (!codeGeneration.GenerateXmlDocCodeComments)
            return;

        var controllerTag = document.Tags?.FirstOrDefault(t => t.Name.SanitizeControllerTag() == tag);
        var controllerDescription = controllerTag?.Description;
        var fallbackSummary = $"Operations for {EscapeSymbols(tag)}.";
        AppendInterfaceSummary(controllerDescription, fallbackSummary, code);
    }

    /// <summary>
    /// Generates an interface description from the summary of the given endpoint and appends it to the builder.
    /// </summary>
    /// <param name="endpoint">The OpenAPI definition of the endpoint.</param>
    /// <param name="code">The builder to append the documentation to.</param>
    public void AppendInterfaceDocumentationByEndpoint(OpenApiOperation endpoint, StringBuilder code)
    {
        if (!codeGeneration.GenerateXmlDocCodeComments)
            return;

        var summary = endpoint.Summary;
        var operationId = endpoint.OperationId;
        var fallbackSummary = !string.IsNullOrWhiteSpace(operationId)
            ? $"Operations for {EscapeDocumentationText(operationId!)}."
            : "Operations for endpoint.";
        AppendInterfaceSummary(summary, fallbackSummary, code);
    }

    /// <summary>
    /// Generates an interface description from the title of the given document and appends it to the builder.
    /// </summary>
    /// <param name="document">The OpenAPI definition of the document.</param>
    /// <param name="code">The builder to append the documentation to.</param>
    public void AppendSingleInterfaceDocumentation(OpenApiDocument document, StringBuilder code)
    {
        if (!codeGeneration.GenerateXmlDocCodeComments)
            return;

        var title = document.Info?.Title;
        if (!string.IsNullOrEmpty(title))
        {
#pragma warning disable S8969 // netstandard2.0 lacks nullability annotations
            AppendXmlCommentBlock(SummaryTag, EscapeDocumentationText(title!), code, indent: Separator);
#pragma warning restore S8969
        }
    }

    /// <summary>
    /// Appends XML docs for the given method to the given code builder.
    /// </summary>
    /// <param name="method">The NSwag model of the method's OpenAPI definition.</param>
    /// <param name="parameters">
    /// The parameters the method is emitted with. The param tags are written for exactly these,
    /// so they always match the signature.
    /// </param>
    /// <param name="hasApiResponse">Indicates whether the method returns an <c>ApiResponse</c>.</param>
    /// <param name="code">The builder to append the documentation to.</param>
    /// <param name="dynamicQuerystringParameterType">
    /// The type of the dynamic querystring wrapper parameter, when the method may have one.
    /// </param>
    [Obsolete("Refitter no longer uses this overload. It parses the parameter list it is given and will be removed in a future version.")]
    public void AppendMethodDocumentation(
        CSharpOperationModel method,
        IReadOnlyList<string> parameters,
        bool hasApiResponse,
        StringBuilder code,
        string? dynamicQuerystringParameterType = null) =>
        AppendMethodDocumentation(
            method,
            ParseParameters(parameters),
            hasApiResponse,
            code,
            dynamicQuerystringParameterType);

    /// <summary>
    /// Appends XML docs for the given method to the given code builder.
    /// </summary>
    /// <param name="method">The NSwag model of the method's OpenAPI definition.</param>
    /// <param name="parameters">
    /// The parameters the method is emitted with. The param tags are written for exactly these,
    /// so they always match the signature.
    /// </param>
    /// <param name="hasApiResponse">Indicates whether the method returns an <c>ApiResponse</c>.</param>
    /// <param name="code">The builder to append the documentation to.</param>
    /// <param name="dynamicQuerystringParameterType">
    /// The type of the dynamic querystring wrapper parameter, when the method may have one.
    /// </param>
    internal void AppendMethodDocumentation(
        CSharpOperationModel method,
        IReadOnlyList<MethodParameter> parameters,
        bool hasApiResponse,
        StringBuilder code,
        string? dynamicQuerystringParameterType = null)
    {
        if (!codeGeneration.GenerateXmlDocCodeComments)
            return;

        if (!string.IsNullOrWhiteSpace(method.Summary))
            AppendXmlCommentBlock(SummaryTag, EscapeDocumentationText(method.Summary), code);

        if (!string.IsNullOrWhiteSpace(method.Description))
            AppendXmlCommentBlock("remarks", EscapeDocumentationText(method.Description), code);

        foreach (var parameter in parameters)
        {
            AppendXmlCommentBlock(
                ParamKeyword,
                GetParameterDescription(method, parameter.Identifier, parameter.Type, parameter.Alias, dynamicQuerystringParameterType),
                code,
                new()
                {
                    ["name"] = parameter.Identifier
                });
        }

        if (hasApiResponse)
        {
            AppendXmlCommentBlock("returns", this.BuildApiResponseDescription(method.Responses), code);
        }
        else
        {
            if (method.HasResult)
            {
                // Document the result with a fallback description.
                var description = method.ResultDescription;
                description = string.IsNullOrWhiteSpace(description)
                    ? "A <see cref=\"Task\"/> representing the result of the request."
                    : SanitizeResponseDescription(description);

                AppendXmlCommentBlock("returns", description, code);
            }
            else
            {
                // Document the returned task even when there is no result.
                AppendXmlCommentBlock(
                    "returns",
                    "A <see cref=\"Task\"/> that completes when the request is finished.",
                    code);
            }

            AppendXmlCommentBlock(
                "exception",
                this.BuildErrorDescription(method.Responses),
                code,
                new()
                {
                    ["cref"] = "ApiException"
                });
        }
    }

    /// <summary>
    /// Append a single XML element to the given code builder.
    /// If the content includes line breaks, it is placed on a new line and the existing breaks are preserved.
    /// Otherwise, the element and its content are placed on the same line.
    /// </summary>
    /// <param name="tagName">The name of the tag to write.</param>
    /// <param name="content">The content to place within the tag.</param>
    /// <param name="code">The builder to append the tag to.</param>
    /// <param name="attributes">An optional dictionary of attributes to add to the tag.</param>
    /// <param name="indent">The whitespace to add before new lines.</param>
    private static void AppendXmlCommentBlock(
        string tagName,
        string content,
        StringBuilder code,
        Dictionary<string, string>? attributes = null,
        string indent = $"{Separator}{Separator}")
    {
        code.Append($"{indent}/// <{tagName}");
        if (attributes != null)
            foreach (var attribute in attributes)
                code.Append($" {attribute.Key}=\"{EscapeSymbols(attribute.Value).Replace("\"", "&quot;")}\"");

        code.Append(">");

        var lines = content.Split(
            ["\r\n", "\r", "\n"],
            StringSplitOptions.None);
        if (lines.Length > 1)
        {
            // When working with multiple lines, place the content on a separate line with normalized linebreaks.
            code.AppendLine();
            foreach (var line in lines)
                code.AppendLine($"{indent}/// {line.Trim()}");

            code.AppendLine($"{indent}/// </{tagName}>");
        }
        else
        {
            // When the content only has a single line, place it on the same line as the tag.
            code.AppendLine($"{content}</{tagName}>");
        }
    }

    private static void AppendInterfaceSummary(string? preferredSummary, string fallbackSummary, StringBuilder code)
    {
        var summary = fallbackSummary;
        if (!string.IsNullOrWhiteSpace(preferredSummary))
        {
#pragma warning disable S8969 // netstandard2.0 lacks nullability annotations
            summary = EscapeDocumentationText(preferredSummary!);
#pragma warning restore S8969
        }

        AppendXmlCommentBlock(SummaryTag, summary, code, indent: Separator);
    }

    /// <summary>
    /// Generates a human-readable error description for the given endpoint responses. This includes available
    /// documentation for response codes below 200 or above 299 if the
    /// <see cref="RefitGeneratorSettings.GenerateStatusCodeComments"/> setting is enabled.
    /// </summary>
    /// <param name="responses">The responses to the document.</param>
    /// <returns>A string detailing the error codes and their description.</returns>
    private string BuildErrorDescription(IEnumerable<CSharpResponseModel> responses)
    {
        return this.BuildResponseDescription(
            "Thrown when the request returns a non-success status code",
            responses.Where(response => !HttpUtilities.IsSuccessStatusCode(response.StatusCode)));
    }

    /// <summary>
    /// Generates a human-readable result description for the given endpoint responses. This includes all documented
    /// response codes if the <see cref="RefitGeneratorSettings.GenerateStatusCodeComments"/> setting is enabled.
    /// </summary>
    /// <param name="responses">The responses to the document.</param>
    /// <returns>A string detailing the response codes and their description.</returns>
    private string BuildApiResponseDescription(IEnumerable<CSharpResponseModel> responses)
    {
        return this.BuildResponseDescription(
            "A <see cref=\"Task\"/> representing the <see cref=\"IApiResponse\"/> instance containing the result",
            responses);
    }

    /// <summary>
    /// Generates a description for the given responses.
    /// </summary>
    /// <param name="text">The text to prepend to the responses.</param>
    /// <param name="responses">The responses to the document.</param>
    /// <returns>A string containing the given text and response descriptions.</returns>
    private string BuildResponseDescription(string text, IEnumerable<CSharpResponseModel> responses)
    {
        var description = new StringBuilder(text);
        var responseList = responses.ToList();

        if (!this.codeGeneration.GenerateStatusCodeComments || !responseList.Any())
            return description.Append(".").ToString();

        description.AppendLine(":")
            .AppendLine("<list type=\"table\">")
            .AppendLine("<listheader>")
            .AppendLine("<term>Status</term>")
            .AppendLine("<description>Description</description>")
            .AppendLine("</listheader>");

        foreach (var response in responseList)
        {
            description
                .AppendLine("<item>")
                .Append("<term>")
                .Append(EscapeDocumentationText(response.StatusCode))
                .AppendLine("</term>");

            if (!string.IsNullOrWhiteSpace(response.ExceptionDescription))
            {
                var responseDescription = SanitizeResponseDescription(response.ExceptionDescription);

                description
                    .Append("<description>")
                    .Append(responseDescription)
                    .AppendLine("</description>");
            }

            description.AppendLine("</item>");
        }

        description
            .Append("</list>");

        return description.ToString();
    }

    // Reads the parameter names, types and AliasAs names of an emitted parameter list, for the obsolete overload
    private static IReadOnlyList<MethodParameter> ParseParameters(IReadOnlyList<string> parameters)
    {
        if (parameters.Count == 0)
            return [];

        var tree = CSharpSyntaxTree.ParseText($"interface I {{ void M({string.Join(", ", parameters)}); }}");
        return tree.GetRoot()
            .DescendantNodes()
            .OfType<ParameterSyntax>()
            .Select(parameter => new MethodParameter(parameter.Type!.ToString(), parameter.Identifier.ValueText)
            {
                Alias = GetAlias(parameter),
            })
            .ToList();
    }

    private static string? GetAlias(ParameterSyntax parameter) =>
        parameter.AttributeLists
            .SelectMany(list => list.Attributes)
            .Where(attribute => attribute.Name.ToString() == "AliasAs")
            .Select(attribute => attribute.ArgumentList!.Arguments[0].Expression)
            .OfType<LiteralExpressionSyntax>()
            .Select(literal => literal.Token.ValueText)
            .FirstOrDefault();

    private static string GetParameterDescription(
        CSharpOperationModel method,
        string name,
        string type,
        string? alias,
        string? dynamicQuerystringParameterType)
    {
        if (type == "CancellationToken")
            return "The cancellation token to cancel the request.";

        if (type == "IApizrRequestOptions")
            return "The <see cref=\"IApizrRequestOptions\"/> instance to pass through the request.";

        // Identified by type, since a folded query parameter can itself be named queryParams
        if (type.TrimEnd('?') == dynamicQuerystringParameterType)
            return "The dynamic querystring parameter wrapping all others.";

        // A parameter renamed to keep names unique is matched by the wire name in its AliasAs
        var operationParameter =
            method.Parameters.FirstOrDefault(p => alias != null && p.Name == alias) ??
            method.Parameters.FirstOrDefault(p => GetVariableNames(p).Contains(name));

        return operationParameter?.HasDescription == true
            ? SanitizeResponseDescription(operationParameter.Description)
            : $"{name} parameter";
    }

    // The names the parameter extractors can emit for an operation parameter
    private static IEnumerable<string> GetVariableNames(CSharpParameterModel parameter) =>
        new[]
            {
                ParameterNaming.GetVariableName(parameter),
                ParameterNaming.ConvertToVariableName(parameter.VariableName),
            }
            .Select(variableName => variableName.TrimStart('@'));

    private static string EscapeSymbols(string input)
    {
        return input
            .Replace("&", "&amp;")
            .Replace("<", "&lt;")
            .Replace(">", "&gt;");
    }

    private static string EscapeDocumentationText(string input) =>
        EscapeSymbols(MarkdownDocumentationSanitizer.Escape(input) ?? input);

    internal static string SanitizeResponseDescription(string input)
    {
        return EscapeDocumentationText(DecodeJsonEscapedText(input));
    }

    internal static string DecodeJsonEscapedText(string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return input;
        }

        // Fast path: if no backslashes and no invalid control characters, return as is.
        // Invalid XML chars: < 0x20 except 0x09, 0x0A, 0x0D.
        bool needsDecoding = input.IndexOf('\\') >= 0;
        bool needsSanitization = input.Any(c => !IsValidXmlChar(c));

        if (!needsDecoding && !needsSanitization)
        {
            return input;
        }

        var result = new StringBuilder(input.Length);

        var index = 0;
        while (index < input.Length)
        {
            var current = input[index];
            if (current != '\\' || index == input.Length - 1)
            {
                AppendIfValidXmlChar(result, current);
                index++;
                continue;
            }

            var escapedCharacter = input[index + 1];
            index += 2;

            if (escapedCharacter == 'u' && index + 4 <= input.Length)
            {
                AppendUnicodeEscape(result, input.Substring(index, 4));
                index += 4;
                continue;
            }

            AppendSimpleEscape(result, escapedCharacter);
        }

        return result.ToString();
    }

    private static void AppendUnicodeEscape(StringBuilder result, string hexValue)
    {
        if (int.TryParse(
            hexValue,
            NumberStyles.HexNumber,
            CultureInfo.InvariantCulture,
            out var unicodeCodePoint))
        {
            AppendIfValidXmlChar(result, (char)unicodeCodePoint);
            return;
        }

        // Malformed \uXXXX (non-hex characters): append the raw escape sequence
        result.Append('\\');
        result.Append('u');
        result.Append(hexValue);
    }

    private static void AppendSimpleEscape(StringBuilder result, char escapedCharacter)
    {
        if (SimpleEscapes.TryGetValue(escapedCharacter, out var decodedSimpleChar))
        {
            AppendIfValidXmlChar(result, decodedSimpleChar);
            return;
        }

        // Fallback for unknown escape sequences: keep as is (e.g. \z -> \z)
        // But we must sanitize the escaped char
        result.Append('\\');
        AppendIfValidXmlChar(result, escapedCharacter);
    }

    private static void AppendIfValidXmlChar(StringBuilder result, char c)
    {
        if (IsValidXmlChar(c))
        {
            result.Append(c);
        }
    }

    private static bool IsValidXmlChar(char c)
    {
        // XML 1.0 allowed characters:
        // #x9 | #xA | #xD | [#x20-#xD7FF] | [#xE000-#xFFFD] | [#x10000-#x10FFFF]
        // C# char is UTF-16, so we handle surrogate pairs at string level if needed,
        // but here we check single char validity for simple control codes.
        return c == 0x09 || c == 0x0A || c == 0x0D || c >= 0x20;
    }
}
