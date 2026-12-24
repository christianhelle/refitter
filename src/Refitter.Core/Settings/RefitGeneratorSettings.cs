using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NSwag.CodeGeneration;

namespace Refitter.Core;

/// <summary>
/// Provide settings for Refit generator.
/// </summary>
[ExcludeFromCodeCoverage]
public class RefitGeneratorSettings : IOutputConfiguration, INamingConfiguration, IPartitioningConfiguration, ICodeGenerationConfiguration, ISchemaConfiguration
{
    /// <summary>
    /// Default output folder for generated files.
    /// </summary>
    public const string DefaultOutputFolder = "./Generated";

    /// <summary>
    /// Default namespace for generated code.
    /// </summary>
    public const string DefaultNamespace = "GeneratedCode";

    /// <summary>
    /// Gets or sets the path to the Open API.
    /// </summary>
    [Description("The path to the OpenAPI document.")]
    [JsonPropertyName("openApiPath")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? OpenApiPath { get; set; }

    /// <summary>
    /// Gets or sets the paths to multiple Open API documents. When specified, the documents are merged.
    /// This takes precedence over <see cref="OpenApiPath"/> when non-empty.
    /// </summary>
    [Description("The paths to multiple OpenAPI documents. When specified, the documents are merged into a single client.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public string[]? OpenApiPaths { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether remote <c>$ref</c> references (http/https) inside the
    /// OpenAPI document are resolved. Disabled by default to prevent generation-time SSRF and remote
    /// file inclusion. Local <c>$ref</c> references are always confined to the input document's directory.
    /// </summary>
    [Description("Resolve remote (http/https) $ref references inside the OpenAPI document. Disabled by default to prevent generation-time SSRF. Top-level remote document URLs are always allowed.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool AllowRemoteReferences { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether route templates whose leading path parameter could be empty
    /// are accepted. Disabled by default: such a route becomes a network-path reference (for example
    /// <c>//host/capture</c>) when the parameter is empty at runtime. See GHSA-5fp8-rj9f-m86r. Only enable this
    /// when callers never pass an empty or null value for that parameter.
    /// </summary>
    [Description("Accept route templates whose leading path parameter could be empty. Only safe when callers never pass an empty or null value for that parameter. Default is false.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool AllowEmptyLeadingRouteParameters { get; set; }

    /// <summary>
    /// Gets or sets the namespace for the generated code. (default: GeneratedCode)
    /// </summary>
    [Description("The namespace for the generated code. Default is GeneratedCode.")]
    public string Namespace { get; set; } = DefaultNamespace;

    /// <summary>
    /// Gets or sets the namespace for the generated contracts. (default: GeneratedCode);
    /// </summary>
    [Description("The namespace for the generated contracts. Default is GeneratedCode.")]
    public string? ContractsNamespace { get; set; }

    /// <summary>
    /// Gets or sets the naming settings.
    /// </summary>
    [Description("The naming settings.")]
    public NamingSettings Naming { get; set; } = new();

    /// <summary>
    /// Gets or sets how generated contract properties are named.
    /// </summary>
    [Description("Controls how generated contract properties are named. Default is PascalCase. Possible values: PascalCase, PreserveOriginal.")]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public PropertyNamingPolicy PropertyNamingPolicy { get; set; } = PropertyNamingPolicy.PascalCase;

    /// <summary>
    /// Gets or sets a value indicating whether contracts should be generated.
    /// </summary>
    [Description("Generate contracts. Default is true.")]
    public bool GenerateContracts { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether clients should be generated.
    /// </summary>
    [Description("Generate clients. Default is true.")]
    public bool GenerateClients { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether clients should implement IDisposable.
    /// </summary>
    [Description("Generate clients that implement IDisposable.")]
    public bool GenerateDisposableClients { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether XML doc comments should be generated.
    /// </summary>
    [Description("Generate XML doc comments. Default is true.")]
    public bool GenerateXmlDocCodeComments { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether <c>ApiException</c> and <c>IApiResponse</c> should be documented with
    /// the relevant status codes specified in the OpenAPI document.
    /// </summary>
    [Description(
        """
        Indicating whether <c>ApiException</c> and <c>IApiResponse</c> should be documented with
        the relevant status codes specified in the OpenAPI document.
        """
    )]
    public bool GenerateStatusCodeComments { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether to add auto-generated header.
    /// </summary>
    [Description("Add auto-generated header. Default is true.")]
    public bool AddAutoGeneratedHeader { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether to add accept headers [Headers("Accept: application/json")].
    /// </summary>
    [Description("Add accept headers [Headers(\"Accept: application/json\")]. Default is true.")]
    public bool AddAcceptHeaders { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether to add content-type headers [Headers("Content-Type: application/json")].
    /// </summary>
    [Description("Add content-type headers [Headers(\"Content-Type: application/json\")]. Default is true.")]
    public bool AddContentTypeHeaders { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether to return <c>IApiResponse</c> objects.
    /// </summary>
    [Description("Return IApiResponse objects.")]
    public bool ReturnIApiResponse { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to return IObservable or Task
    /// </summary>
    [Description("Return IObservable or Task.")]
    public bool ReturnIObservable { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether streaming responses generate <c>IAsyncEnumerable&lt;T&gt;</c>.
    /// Default is <c>true</c>. Set to <c>false</c> to skip <c>IAsyncEnumerable&lt;T&gt;</c>
    /// and use the normal configured return type instead.
    /// </summary>
    [Description("Generate IAsyncEnumerable for streaming responses. Default is true.")]
    public bool ReturnIAsyncEnumerable { get; set; } = true;

    /// <summary>
    /// Gets or sets a dictionary of operation ids and a specific response type that they should use. The type is
    /// wrapped in a task, but otherwise unmodified (so make sure that the namespaces are imported or specified).
    /// </summary>
    [Description(
        """
        A dictionary of operation ids and a specific response type that they should use.
        The type is wrapped in a task, but otherwise unmodified (so make sure that the namespaces are imported or specified).
        """
    )]
    public Dictionary<string, string> ResponseTypeOverride { get; set; } = new();

    /// <summary>
    /// Gets or sets a value indicating whether to generate operation headers.
    /// </summary>
    [Description("Generate operation headers. Default is true.")]
    public bool GenerateOperationHeaders { get; set; } = true;

    /// <summary>
    /// Gets or sets a collection of headers to omit from operation signatures. (default: [])
    /// </summary>
    [Description("A collection of headers to omit from operation signatures.")]
    public string[] IgnoredOperationHeaders { get; set; } = [];

    /// <summary>
    /// Gets or sets the generated type accessibility. (default: Public)
    /// </summary>
    [Description("The generated type accessibility. Default is Public.")]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public TypeAccessibility TypeAccessibility { get; set; } = TypeAccessibility.Public;

    /// <summary>
    /// Enable or disable the use of cancellation tokens.
    /// </summary>
    [Description("Enable or disable the use of cancellation tokens.")]
    public bool UseCancellationTokens { get; set; }

    /// <summary>
    /// Set to <c>true</c> to explicitly format date query string parameters
    /// in ISO 8601 standard date format using delimiters (for example: 2023-06-15)
    /// </summary>
    [Description(
        """
        Set to true to explicitly format date query string parameters
        in ISO 8601 standard date format using delimiters (for example: 2023-06-15)
        """
    )]
    public bool UseIsoDateFormat { get; set; }

    /// <summary>
    /// Add additional namespace to generated types
    /// </summary>
    [Description("Add additional namespace to generated types.")]
    public string[] AdditionalNamespaces { get; set; } = [];

    /// <summary>
    /// Exclude namespaces on generated types
    /// </summary>
    [Description("Exclude namespaces on generated types.")]
    public string[] ExcludeNamespaces { get; set; } = [];

    /// <summary>
    /// Set to <c>true</c> to Generate a Refit interface for each endpoint
    /// </summary>
    [Description("Generate a Refit interface for each endpoint.")]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public MultipleInterfaces MultipleInterfaces { get; set; }

    /// <summary>
    /// Set to <c>true</c> to only include Paths that match the provided regular expression.
    /// May be set multiple times
    /// </summary>
    [Description("Only include Paths that match the provided regular expression. May be set multiple times.")]
    public string[] IncludePathMatches { get; set; } = [];

    /// <summary>
    /// Set to <c>true</c> to only include Endpoints that contain this tag.
    /// May be set multiple times and result in OR'ed evaluation.
    /// </summary>
    [Description("Generate a Refit interface for each endpoint.")]
    public string[] IncludeTags { get; set; } = [];

    /// <summary>
    /// Only include operations whose OpenAPI <c>operationId</c> matches one of the specified values
    /// (exact, case-sensitive match). Operations without an <c>operationId</c> are excluded when this filter is set.
    /// When combined with <see cref="IncludeTags"/> or <see cref="IncludePathMatches"/>, filters narrow each other (AND).
    /// </summary>
    [Description("Only include operations whose OpenAPI operationId matches one of the specified values (exact, case-sensitive match). Operations without an operationId are excluded when this filter is set.")]
    public string[] IncludeOperationIds { get; set; } = [];

    /// <summary>
    /// Gets or sets a value indicating whether to generate deprecated operations, otherwise <c>false</c>
    /// </summary>
    [Description("Generate deprecated operations. Default is true.")]
    public bool GenerateDeprecatedOperations { get; set; } = true;

    /// <summary>
    /// Generate operation names using pattern.
    /// When using <see cref="Core.MultipleInterfaces.ByEndpoint"/>, this is name of the Execute() method in the interface.
    /// </summary>
    [Description(
        """
        Generate operation names using pattern. When using --multiple-interfaces ByEndpoint,
        this is name of the Execute() method in the interface.
        """
    )]
    public string? OperationNameTemplate { get; set; }

    /// <summary>
    /// Set to <c>true</c> to re-order optional parameters to the end of the parameter list
    /// </summary>
    [Description("Re-order optional parameters to the end of the parameter list.")]
    public bool OptionalParameters { get; set; }

    /// <summary>
    /// Gets or sets the relative path to a folder in which the output files are generated. (default: ./Generated)
    /// </summary>
    [Description("The relative path to a folder in which the output files are generated. Default is ./Generated.")]
    public string OutputFolder { get; set; } = DefaultOutputFolder;

    /// <summary>
    /// Gets or sets the relative path to a folder where to store the generated contracts. (default: ./Generated)
    /// </summary>
    [Description("The relative path to a folder where to store the generated contracts. Default is ./Generated.")]
    public string? ContractsOutputFolder { get; set; }

    /// <summary>
    /// Gets or sets the filename of the generated code.
    /// For the CLI tool, the default is Output.cs
    /// For the Source Generator, this is the name of the generated class and the default is [.refitter defined naming OR .refitter filename].g.cs)
    /// </summary>
    [Description(
        """
        The filename of the generated code.
        For the CLI tool, the default is Output.cs
        The the Source Generator, this is the name of the generated class
        and the default is [.refitter defined naming OR .refitter filename].g.cs)
        """
    )]
    public string? OutputFilename { get; set; }

    /// <summary>
    /// Gets or sets the settings describing how to register generated interface to the .NET Core DI container
    /// </summary>
    [Description("The settings describing how to register generated interface to the .NET Core DI container.")]
    public DependencyInjectionSettings? DependencyInjectionSettings { get; set; }

    /// <summary>
    /// Gets or sets the settings describing how to generate types using NSwag
    /// </summary>
    [Description("The settings describing how to generate types using NSwag.")]
    public CodeGeneratorSettings? CodeGeneratorSettings { get; set; }

    /// <summary>
    /// Set to <c>true</c> to apply tree-shaking to the OpenApi schema.
    /// This works in conjunction with <see cref="IncludeTags"/>, <see cref="IncludePathMatches"/>, and <see cref="IncludeOperationIds"/>.
    /// </summary>
    [Description(
        """
        Apply tree-shaking to the OpenApi schema.
        This works in conjunction with includeTags, includePathMatches, and includeOperationIds.
        """
    )]
    public bool TrimUnusedSchema { get; set; }

    /// <summary>
    /// Array of regular expressions that determine if a schema needs to be kept.
    /// This works in conjunction with <see cref="TrimUnusedSchema"/>.
    /// </summary>
    [Description(
        """
        Array of regular expressions that determine if a schema needs to be kept.
        This works in conjunction with TrimUnusedSchema.
        """
    )]
    public string[] KeepSchemaPatterns { get; set; } = [];

    /// <summary>
    /// Set to <c>true</c> to keep all possible type-instances of inheritance/union types.
    /// If this is <c>false</c> only directly referenced types will be kept.
    /// This works in conjunction with <see cref="TrimUnusedSchema"/>.
    /// </summary>
    [Description(
        """
        Keep all possible type-instances of inheritance/union types.
        If this is false only directly referenced types will be kept.
        This works in conjunction with TrimUnusedSchema.
        """
    )]
    public bool IncludeInheritanceHierarchy { get; set; }

    /// <summary>
    /// The NSwag IOperationNameGenerator implementation to use
    /// </summary>
    [Description("The NSwag IOperationNameGenerator implementation to use.")]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public OperationNameGeneratorTypes OperationNameGenerator { get; set; }

    /// <summary>
    /// Set to <c>false</c> to skip default additional properties. Default is <c>true</c>
    /// </summary>
    [Description("Skip default additional properties. Default is true.")]
    public bool GenerateDefaultAdditionalProperties { get; set; } = true;

    /// <summary>
    /// Set to <c>true</c> to generate additional properties (extension data) on every contract,
    /// even when the schema sets <c>additionalProperties: false</c>. Schema-valued additional properties are left unchanged.
    /// This takes precedence over <see cref="GenerateDefaultAdditionalProperties"/>. Default is <c>false</c>
    /// </summary>
    [Description(
        """
        Generate additional properties (extension data) on every contract, even when the schema sets additionalProperties to false.
        Schema-valued additional properties are left unchanged.
        This takes precedence over GenerateDefaultAdditionalProperties. Default is false.
        """
    )]
    public bool ForceAdditionalProperties { get; set; }

    /// <summary>
    /// Set to <c>true</c> to generate contracts as immutable records instead of classes
    /// </summary>
    [Description("Generate contracts as immutable records instead of classes.")]
    public bool ImmutableRecords { get; set; }

    /// <summary>
    /// Get ot set the settings describing how to configure Apizr
    /// </summary>
    [Description("The settings describing how to configure Apizr.")]
    public ApizrSettings? ApizrSettings { get; set; }

    /// <summary>
    /// Set to <c>true</c> to wrap multiple query parameters into a single complex one. Default is <c>false</c> (no wrapping).
    /// See https://github.com/reactiveui/refit?tab=readme-ov-file#dynamic-querystring-parameters for more information.
    /// </summary>
    [Description(
        """
        Wrap multiple query parameters into a single complex one.
        See https://github.com/reactiveui/refit?tab=readme-ov-file#dynamic-querystring-parameters for more information.
        """
    )]
    public bool UseDynamicQuerystringParameters { get; set; }

    /// <summary>
    /// Set to <c>true</c> to wrap the non-file fields of a multipart/form-data request body into a single
    /// <c>[FormObject]</c> parameter, so Refit writes each field as a plain text part. File and object fields stay as
    /// separate parameters. Default is <c>false</c> (no wrapping).
    /// Requires the Refit.Reflection package and is not supported by AddRefitGeneratedClient or NativeAOT.
    /// See https://www.reactiveui.net/documentation/refit/requests/multipart/#flatten-a-form-object-reflection-only-path for more information.
    /// </summary>
    [Description(
        """
        Wrap the non-file fields of a multipart/form-data request body into a single [FormObject] parameter.
        Requires the Refit.Reflection package and is not supported by AddRefitGeneratedClient or NativeAOT.
        See https://www.reactiveui.net/documentation/refit/requests/multipart/#flatten-a-form-object-reflection-only-path for more information.
        """
    )]
    public bool UseMultipartFormObject { get; set; }

    /// <summary>
    /// Set to <c>true</c> to generate multiple files. Default is <c>false</c>
    /// This is automatically set to <c>true</c> when <see cref="ContractsOutputFolder"/> is specified
    /// Refit interface(s) are written to a file called RefitInterfaces.cs
    /// Contracts are written to a file called Contracts.cs
    /// Dependency Injection is written to a file called DependencyInjection.cs
    /// When <see cref="GenerateJsonSerializerContext"/> is enabled, an additional serializer context file is emitted.
    /// </summary>
    [Description(
        """
        Generate multiple files. Default is false.
        This is automatically set to true when ContractsOutputFolder is specified
        Refit interface(s) are written to a file called RefitInterfaces.cs
        Contracts are written to a file called Contracts.cs
        Dependency Injection is written to a file called DependencyInjection.cs
        When GenerateJsonSerializerContext is enabled, an additional serializer context file is emitted.
        """
    )]
    public bool GenerateMultipleFiles { get; set; }

    /// <summary>
    /// Set to <c>true</c> to use System.Text.Json polymorphic serialization. Default is <c>false</c>
    /// Gets a value indicating whether to use System.Text.Json polymorphic serialization
    /// Replaces NSwag JsonInheritanceConverter attributes with System.Text.Json JsonPolymorphicAttributes.
    /// To have the native support of inheritance (de)serialization and fallback to base types when
    /// payloads with (yet) unknown types are offered by newer versions of an API
    /// See https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/polymorphism for more information
    /// </summary>
    [Description(
        """
        Use System.Text.Json polymorphic serialization. Default is false.
        Replace NSwag JsonInheritanceConverter attributes with System.Text.Json JsonPolymorphicAttributes.
        To have the native support of inheritance (de)serialization and fallback to base types when
        payloads with (yet) unknown types are offered by newer versions of an API
        See https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/polymorphism for more information
        """
    )]
    public bool UsePolymorphicSerialization { get; set; }

    /// <summary>
    /// Gets or sets the parameter name generator for customizing parameter names.
    /// </summary>
    [JsonIgnore]
    public IParameterNameGenerator? ParameterNameGenerator { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to generate Security Schema Authentication headers.
    /// </summary>
    [Description("Generate Security Schema Authentication headers")]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public AuthenticationHeaderStyle AuthenticationHeaderStyle { get; set; }

    /// <summary>
    /// Gets or sets the collection format to use for array query parameters.
    /// Default is CollectionFormat.Multi.
    /// </summary>
    [Description("The collection format to use for array query parameters. Default is CollectionFormat.Multi.")]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public CollectionFormat CollectionFormat { get; set; } = CollectionFormat.Multi;

    /// <summary>
    /// Gets or sets a directory path which contains liquid templates for NSwag. If null or empty, uses default
    /// templates.
    /// </summary>
    [Description("Custom directory with NSwag fluid templates for code generation. Default is null which uses the default NSwag templates. See https://github.com/RicoSuter/NSwag/wiki/Templates")]
    public string? CustomTemplateDirectory { get; set; }

    /// <summary>
    /// Gets or sets the security scheme name for which to generate authentication headers.
    /// When specified, only endpoints using this security scheme will have authentication headers generated.
    /// </summary>
    [Description("Security scheme for which to generate authentication headers.")]
    public string? SecurityScheme { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to generate JsonSerializerContext for AOT compilation support.
    /// The context is emitted into the contracts namespace and only when contracts are generated.
    /// </summary>
    [Description("Generate JsonSerializerContext for AOT compilation support in the contracts namespace when contracts are generated.")]
    public bool GenerateJsonSerializerContext { get; set; }

    /// <summary>
    /// Gets or sets a suffix to append to all generated contract type names.
    /// </summary>
    [Description("Suffix to append to all generated contract type names. Default is null which doesn't append any suffix.")]
    public string? ContractTypeSuffix { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the CLI should suppress all console output.
    /// </summary>
    [Description("Suppress all console output when running the CLI tool. Default is false.")]
    [JsonPropertyName("silent")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool Silent { get; set; }
}
