using System.Globalization;
using System.Text.RegularExpressions;
using NJsonSchema.CodeGeneration;
using NJsonSchema.CodeGeneration.CSharp;
using NSwag.CodeGeneration.CSharp;

namespace Refitter.Core;

/// <summary>
/// Custom template factory for tweaking NJsonSchema's embedded C# templates:
/// <list type="bullet">
/// <item>Adds UnknownDerivedTypeHandling = FallBackToBaseType and IgnoreUnrecognizedTypeDiscriminators = true
/// to the JsonPolymorphic attribute. Remove once NSwag supports setting these.</item>
/// <item>Keeps types deriving from a generic base type (the array, dictionary or tuple base type) as classes
/// when native records are generated, since a record cannot inherit from a class (#1398).</item>
/// <item>Renders the schema property names, the discriminator property name and the discriminator mapping keys
/// as escaped verbatim string literals, since NJsonSchema interpolates them raw into C# string literals
/// (GHSA-h924-jfhp-9vjr).</item>
/// <item>Removes the assembly-wide discriminator type lookup from the generated polymorphic converter and
/// verifies mapped subtypes are assignable to the base type (GHSA-5gj9-m4xc-cv9f).</item>
/// </list>
/// </summary>
internal class CustomTemplateFactory(
    CodeGeneratorSettingsBase settings)
    : NSwag.CodeGeneration.DefaultTemplateFactory(
        settings,
        [
            typeof(CSharpGenerator).Assembly,
            typeof(CSharpGeneratorBaseSettings).Assembly,
            typeof(CSharpGeneratorSettings).Assembly
        ])
{
    private const string ClassDeclaration = "partial {{ ClassType }} {{ClassName}}";

    // NJsonSchema caches parsed templates per process, so the template text must not depend on settings.
    // Generated contracts are never generic, so a generic base class is a collection type and never a record.
    private const string ClassDeclarationWithCollectionBaseAsClass =
        "{% if HasInheritance and BaseClassName contains \"<\" %}class{% else %}{{ ClassType }}{% endif %} {{ClassName}}";

    // Spec-derived strings that the Class template interpolates raw into C# string literals
    private static readonly string[] StringLiteralVariables =
    [
        "property.Name",
        "Discriminator",
        "derivedClass.Discriminator",
    ];

    protected override string GetEmbeddedLiquidTemplate(string language, string template)
    {
        var templateText = base.GetEmbeddedLiquidTemplate(language, template);
        // A custom template that delegates to the embedded one asks for it with a trailing "!"
        return template.TrimEnd('!') switch
        {
            "Class" => EscapeStringLiterals(templateText
                .Replace(
                    "[System.Text.Json.Serialization.JsonPolymorphic(TypeDiscriminatorPropertyName = \"{{ Discriminator }}\")]",
                    "[System.Text.Json.Serialization.JsonPolymorphic(TypeDiscriminatorPropertyName = \"{{ Discriminator }}\", UnknownDerivedTypeHandling = System.Text.Json.Serialization.JsonUnknownDerivedTypeHandling.FallBackToBaseType, IgnoreUnrecognizedTypeDiscriminators = true)]")
                .Replace(ClassDeclaration, ClassDeclarationWithCollectionBaseAsClass)),
            "JsonInheritanceConverter" => HardenJsonInheritanceConverter(templateText),
            _ => templateText,
        };
    }

    private static readonly Regex ArbitraryDiscriminatorTypeLookup = new(
        @"\r?\n\s*var typeName = objectType\.Namespace \+ ""\."" \+ discriminatorValue;\r?\n\s*var subtype = System\.Reflection\.IntrospectionExtensions\.GetTypeInfo\(objectType\)\.Assembly\.GetType\(typeName\);\r?\n\s*if \(subtype != null\)\r?\n\s*\{\r?\n\s*return subtype;\r?\n\s*\}",
        RegexOptions.Compiled,
        TimeSpan.FromSeconds(1));

    // Restrict outbound serialization to the base type and its mapped subtypes. Serializing an unknown
    // consumer subtype would emit fields that no schema declared (GHSA-g95q-7jfc-x6x6, GHSA-jf7q-hqrr-8xhp).
    private static readonly Regex UnmappedSubtypeWrite = new(
        @"(?<indent>[ \t]*)if \(value != null\)\s*\{\s*(?<memberIndent>[ \t]*)writer\.WriteStartObject\(\);",
        RegexOptions.Compiled,
        TimeSpan.FromSeconds(1));

    private static string HardenJsonInheritanceConverter(string templateText) =>
        RejectUnmappedSubtypes(
            ArbitraryDiscriminatorTypeLookup.Replace(
                    templateText,
                    string.Empty)
                .Replace(
                    "if (attribute.Key == discriminatorValue)",
                    "if (attribute.Key == discriminatorValue && baseType.IsAssignableFrom(attribute.Type))")
                .Replace(
                    "if (attribute.Key == discriminator)",
                    "if (attribute.Key == discriminator && objectType.IsAssignableFrom(attribute.Type))"));

    private static string RejectUnmappedSubtypes(string templateText)
    {
        var newLine = templateText.Contains("\r\n", StringComparison.Ordinal) ? "\r\n" : "\n";
        return UnmappedSubtypeWrite.Replace(
            templateText,
            match =>
            {
                var indent = match.Groups["indent"].Value;
                var memberIndent = match.Groups["memberIndent"].Value;
                var guardIndent = memberIndent + "    ";
                return string.Join(
                    newLine,
                    indent + "if (value != null)",
                    indent + "{",
                    memberIndent + "var valueType = value.GetType();",
                    memberIndent + "if (valueType != typeof(TBase) && GetSubtypeDiscriminator(valueType) == null)",
                    memberIndent + "{",
                    guardIndent + "throw new System.Text.Json.JsonException(\"The runtime type '\" + valueType.FullName + \"' is not a mapped discriminator subtype of '\" + typeof(TBase).FullName + \"'.\");",
                    memberIndent + "}",
                    string.Empty,
                    memberIndent + "writer.WriteStartObject();");
            });
    }

    // C# escape sequences for the characters that end a regular string literal or the line it is on.
    // The backslash goes first, so the backslashes added by the others are not escaped again.
    private static readonly (string Character, string EscapeSequence)[] StringLiteralEscapes =
    [
        ("\\", "\\\\"),
        ("\"", "\\\""),
        ("\r", "\\r"),
        ("\n", "\\n"),
        ("\u0085", "\\u0085"),
        ("\u2028", "\\u2028"),
        ("\u2029", "\\u2029"),
    ];

    private static readonly string EscapeFilters = string.Concat(
        StringLiteralEscapes.Select(
            escape => $" | replace: {ToLiquidString(escape.Character)}, {ToLiquidString(escape.EscapeSequence)}"));

    private static string EscapeStringLiterals(string templateText) =>
        StringLiteralVariables.Aggregate(
            templateText,
            (text, variable) => text.Replace(
                "\"{{ " + variable + " }}\"",
                "\"{{ " + variable + EscapeFilters + " }}\""));

    // Liquid string literals take backslash escapes. Line breaks and other control characters are written
    // as unicode escapes, since Fluid does not read them as they are.
    private static string ToLiquidString(string value) =>
        "'" + string.Concat(value.Select(ToLiquidCharacter)) + "'";

    private static string ToLiquidCharacter(char c) => c switch
    {
        '\\' => "\\\\",
        '\'' => "\\'",
        _ when char.IsControl(c) || (char.IsSeparator(c) && c != ' ') => "\\u" + ((int)c).ToString("X4", CultureInfo.InvariantCulture),
        _ => c.ToString(),
    };
}
