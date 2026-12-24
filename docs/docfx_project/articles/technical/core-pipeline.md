# Code Generation Pipeline

All code generation happens in `Refitter.Core`. The CLI, the MSBuild task (through the CLI) and the source generator all call the same pipeline. This page follows a `RefitGeneratorSettings` object from the moment it reaches [`RefitterRunner`](https://github.com/christianhelle/refitter/blob/main/src/Refitter.Core/RefitterRunner.cs) until generated C# source comes back.

## The big picture

```mermaid
flowchart TD
    S["RefitGeneratorSettings"] --> L

    subgraph Create["RefitGenerator.CreateAsync"]
        L["Load OpenAPI document(s)<br/>OpenApiDocumentFactory"] --> F1["Filter by tags<br/>RefitDocumentFilter.FilterByTags"]
        F1 --> F2["Filter by path<br/>RefitDocumentFilter.FilterByPath"]
        F2 --> F3["Filter by operation IDs<br/>RefitDocumentFilter.FilterByOperationIds"]
        F3 --> T["Trim unused schemas<br/>SchemaCleaner (optional)"]
    end

    T --> RP

    subgraph Run["RefitGenerator.RunPipeline"]
        RP["CSharpClientGeneratorFactory<br/>mutators + NSwag settings"] --> GP["GeneratorPipeline.Run"]
        GP --> C["Contracts<br/>NSwag GenerateFile + post-processors"]
        GP --> J["JsonSerializerContext<br/>(optional)"]
        GP --> I["Refit interfaces<br/>InterfaceGenerator"]
        GP --> D["DI / Apizr registration"]
    end

    C --> FMT
    J --> FMT
    I --> FMT
    D --> FMT
    FMT{"GenerateMultipleFiles?"}
    FMT -- no --> SF["FormatSingleFile<br/>one string"]
    FMT -- yes --> MF["FormatMultipleFiles<br/>one GeneratedCode per type"]
    SF --> OP["OutputPlanner.Plan"]
    MF --> OP
    OP --> PF["PlannedFile[]<br/>path + content"]
```

## RefitterRunner

[`RefitterRunner.RunAsync`](https://github.com/christianhelle/refitter/blob/main/src/Refitter.Core/RefitterRunner.cs) is the single entry point used by every host. The order of steps matters: code is generated and the output is planned **before** the specification is validated, but files are only written **after** validation succeeds. A spec that fails validation never leaves half-written output behind.

```mermaid
sequenceDiagram
    autonumber
    participant Host as Host (CLI / Source Generator)
    participant Runner as RefitterRunner
    participant Gen as RefitGenerator
    participant Planner as OutputPlanner
    participant Val as IValidator (optional)
    participant Writer as IFileWriter (optional)

    Host->>Runner: RunAsync(settings, writer, validator, settingsFilePath, outputPath)
    Runner->>Gen: CreateAsync(settings)
    Gen-->>Runner: generator (loaded, filtered, trimmed document)
    alt GenerateMultipleFiles
        Runner->>Gen: GenerateMultipleFiles()
    else single file
        Runner->>Gen: Generate()
        Note over Runner: normalize line endings to CRLF
    end
    Gen-->>Runner: GeneratorOutput
    Runner->>Planner: Plan(output, settings, settingsFilePath, outputPath)
    Planner-->>Runner: PlannedFile[]
    opt validator != null
        Runner->>Val: validate every OpenAPI path
        Val-->>Runner: errors / warnings → RunnerDiagnostic
        Note over Runner: ThrowIfInvalid()
    end
    opt writer != null
        Runner->>Writer: WriteAsync(path, content) per planned file
    end
    Runner->>Runner: DetectWarnings (date format override, deprecated usePolly)
    Runner->>Runner: DetectPathFilteringDiagnostics (all paths filtered)
    Runner->>Runner: DetectOperationIdFilteringDiagnostics (missing operation IDs)
    Runner-->>Host: RunResult(GeneratedFiles, Warnings, Diagnostics, Elapsed, ExitCode)
```

`RunAsync` catches every exception. On failure it returns an empty file list, appends the exception message as an error `RunnerDiagnostic`, and sets `ExitCode` to the exception's `HResult`. The host decides how to surface that: the CLI prints it and exits with a non-zero code, and the source generator reports `REFITTER000`.

## Loading the OpenAPI document

Loading lives in the [`Document`](https://github.com/christianhelle/refitter/tree/main/src/Refitter.Core/Document) folder. The result is always a single NSwag `OpenApiDocument`, regardless of whether the input was one file, a URL, or several specifications.

```mermaid
flowchart TD
    IN["OpenApiPath or OpenApiPaths[]"] --> MULTI{"More than one path?"}
    MULTI -- yes --> EACH["Load each document"] --> MERGE["DocumentMerger.Merge"]
    MULTI -- no --> KIND
    EACH -.-> KIND
    KIND{"http(s) URL?"}
    KIND -- yes --> HTTP["RemoteDocumentDownloader<br/>50 MB limit, 30s deadline"] --> READ
    KIND -- no --> READ

    subgraph READ["OpenApiDocumentReader (each file read once)"]
        direction TB
        R1["check $ref rules"] --> R2["YAML → JSON (YamlDotNet)"] --> R3["OpenApiJsonNormalizer"]
    end

    READ --> SET["DocumentSet"]
    SET --> LOADER
    subgraph LOADER["DocumentLoader"]
        S1["OpenApiDocumentParser<br/>NSwag, resolving refs from the set only"]
    end
    LOADER --> DOC["OpenApiDocument"]
    MERGE --> DOC
```

### Reading the document set

[`OpenApiDocumentReader`](https://github.com/christianhelle/refitter/blob/main/src/Refitter.Core/Document/OpenApiDocumentReader.cs) reads the specification and every file it references exactly once into a [`DocumentSet`](https://github.com/christianhelle/refitter/blob/main/src/Refitter.Core/Document/DocumentSet.cs). Each file is checked as it is read, converted to JSON and normalized. NSwag's reference resolvers then serve files from the set only: a file the reader did not read is rejected, never read from disk or the network, so the file that is parsed is the file that was checked. Validation reads the same set: Microsoft.OpenApi is given the referenced files from the set, so it does not read the disk or the network either. A run reads the set once and generates and validates from it.

The reader checks each `$ref` against two separate rules:

- Remote `http(s)` references are rejected, to avoid server-side request forgery when Refitter runs on a build server. Setting `allowRemoteReferences` in the `.refitter` file allows them.
- Local file references (absolute or `../`) that resolve outside the input specification's directory tree are always rejected. `allowRemoteReferences` does not change this; move the referenced files under the specification's directory instead. The check compares normalized paths, and any referenced file that is, or sits below, a symbolic link inside the directory is rejected, because a link can point outside it. The input specification is rejected if it is itself a symbolic link; the directories above it are not checked.

### Loading a local document

[`DocumentLoader`](https://github.com/christianhelle/refitter/blob/main/src/Refitter.Core/Document/DocumentLoader.cs) reads a local file into a document set and parses it with NSwag. A rejected reference is reported as it is; any other parse failure is reported as a failure to load the document.

Remote documents are downloaded by `RemoteDocumentDownloader`, which rejects responses larger than 50 MB or slower than 30 seconds.

### Normalizing the JSON

NSwag was written for OpenAPI 2.0 and 3.0. [`OpenApiJsonNormalizer`](https://github.com/christianhelle/refitter/blob/main/src/Refitter.Core/Document/OpenApiJsonNormalizer.cs) parses the raw JSON once and rewrites constructs NSwag can't handle before NSwag sees them:

```mermaid
flowchart LR
    RAW["raw JSON"] --> N1["NumericBoundsSanitizer<br/>clamp min/max to decimal range"]
    N1 --> N2["EnumExtensionsSanitizer<br/>object-valued enum extensions → arrays"]
    N2 --> N3["ItemSchemaSanitizer<br/>3.1 itemSchema → array schema"]
    N3 --> N4["PathItemReferenceInliner<br/>inline 3.1 components/pathItems refs<br/>(root document only)"]
    N4 --> OUT["normalized JSON"]
```

Externally referenced files go through the same normalization, because the parser installs `SanitizingJsonReferenceResolver` / `SanitizingYamlReferenceResolver` as NSwag's reference resolvers.

### Merging multiple specifications

When `openApiPaths` lists several specifications, [`DocumentMerger`](https://github.com/christianhelle/refitter/blob/main/src/Refitter.Core/Document/DocumentMerger.cs) clones the first document and merges paths, component schemas, definitions and security definitions from the rest. Tags are de-duplicated by name. A key that appears in two documents is only accepted when [`DocumentEquivalenceComparer`](https://github.com/christianhelle/refitter/blob/main/src/Refitter.Core/Document/DocumentEquivalenceComparer.cs) considers both definitions identical; otherwise merging fails fast with an `InvalidOperationException` instead of silently picking one.

## Filtering and trimming

[`RefitGenerator.CreateAsync`](https://github.com/christianhelle/refitter/blob/main/src/Refitter.Core/Pipeline/RefitGenerator.cs) then narrows the document:

- **`RefitDocumentFilter.FilterByTags`** keeps only operations with one of the `includeTags`.
- **`RefitDocumentFilter.FilterByPath`** keeps only paths matching one of the `includePathMatches` regular expressions (evaluated with a 1 second regex timeout).
- **`RefitDocumentFilter.FilterByOperationIds`** keeps only operations whose `operationId` matches one of the `includeOperationIds` exactly (case-sensitive ordinal comparison); operations without an `operationId` are excluded when this filter is active.
- **`SchemaCleaner.RemoveUnreferencedSchema`** runs when `trimUnusedSchema` is enabled. [`SchemaWalker`](https://github.com/christianhelle/refitter/blob/main/src/Refitter.Core/Schema/SchemaWalker.cs) collects every schema reachable from the remaining operations, and everything else is removed, except schemas matching `keepSchemaPatterns`. With `includeInheritanceHierarchy` disabled, discriminator mappings that point at removed types are pruned too.

Each filter works on a clone of the document (`ToJson()` / `FromJsonAsync()`), so the original is never mutated. If path filtering removes every path (checked immediately after `FilterByPath`), `RefitterRunner` reports an `AllPathsFiltered` diagnostic instead of silently producing an empty interface. If any requested `includeOperationIds` entry is missing, `RefitterRunner` reports an `OperationIdNotFound` warning diagnostic that distinguishes entries absent from the OpenAPI document (with a case-insensitive suggestion when available, trimming whitespace) from entries excluded by `includeTags` or `includePathMatches`.

## Preparing NSwag

[`CSharpClientGeneratorFactory`](https://github.com/christianhelle/refitter/blob/main/src/Refitter.Core/Pipeline/CSharpClientGeneratorFactory.cs) first runs a fixed chain of document mutators. Each mutator rewrites schemas into a shape NSwag generates good contracts for:

```mermaid
flowchart LR
    M1["DisableAdditionalProperties"] --> M2["ForceAdditionalProperties"]
    M2 --> M3["FlattenPrimitiveAllOf"]
    M3 --> M4["OneOfDiscriminatorToAllOf"]
    M4 --> M5["InlineOneOfDerivedTypesToBaseType"]
    M5 --> M6["FixMissingIntegerTypes"]
    M6 --> M7["CustomIntegerType"]
    M7 --> M8["NonLiteralValue<br/>(always on)"]
```

`NonLiteralValueMutator` runs last, even when a caller supplies its own mutators. NJsonSchema writes numeric and boolean defaults and integer enum values into the contracts as they are, so it drops a numeric or boolean default that is not a number or boolean, and generates an integer enum with a non-numeric value as a string enum.

It then builds NSwag's `CSharpClientGeneratorSettings`. NSwag is used **only for contracts**: `GenerateClientClasses`, `GenerateClientInterfaces` and `GenerateExceptionClasses` are all `false`, `GenerateDtoTypes` is `true`, and the JSON library is System.Text.Json. Refitter also plugs in its own naming components (`UniquePropertyNameGenerator`, `SafeSchemaTypeNameGenerator`, `UniqueEnumNameGenerator`, optionally `PreserveOriginalPropertyNameGenerator`) and a `CustomTemplateFactory` that patches NSwag's class template, for example for polymorphic serialization attributes, and escapes the schema property names, discriminator property name and discriminator mapping keys that the template writes into C# string literals. The `codeGeneratorSettings` section of the `.refitter` file is copied onto these settings.

The result is a [`CustomCSharpClientGenerator`](https://github.com/christianhelle/refitter/blob/main/src/Refitter.Core/CodeGeneration/CustomCSharpClientGenerator.cs), a subclass of NSwag's `CSharpClientGenerator` that exposes NSwag's operation models and type resolver to Refitter.

## GeneratorPipeline

[`GeneratorPipeline.Run`](https://github.com/christianhelle/refitter/blob/main/src/Refitter.Core/Pipeline/GeneratorPipeline.cs) produces the four parts of the output:

```mermaid
flowchart TD
    G["CustomCSharpClientGenerator"] --> GF["GenerateFile()<br/>NSwag contracts (DTOs, enums)"]
    GF --> PP1["Swagger2OptionalReferenceNullabilityNormalizer<br/>(Roslyn rewriter, Swagger 2 + nullable refs)"]
    PP1 --> PP2["EnumStringConverterInjector<br/>JsonStringEnumConverter"]
    PP2 --> CON["contracts"]

    CON --> JSC{"generateJsonSerializerContext<br/>and generateContracts?"}
    JSC -- yes --> JSG["JsonSerializerContextGenerator<br/>(Roslyn)"]
    JSC -- no --> NOJ["(none)"]

    IG["InterfaceGenerator.Generate(partitioning)"] --> IFACES["interfaces + wrapper types"]
    IFACES --> OBS["ObsoleteContractAttributeRemover<br/>(when generating clients)"]
    CON --> OBS

    IFACES --> DI{"apizrSettings set?"}
    DI -- yes --> APZ["ApizrRegistrationGenerator"]
    DI -- no --> DIG["DependencyInjectionGenerator"]

    OBS --> RES["GenerationResult<br/>Contracts · Interfaces · SerializerContext<br/>DependencyInjectionCode · InterfaceNames"]
    JSG --> RES
    APZ --> RES
    DIG --> RES
```

### Interface partitioning

`multipleInterfaces` decides how operations are grouped into Refit interfaces. Each mode is an [`IInterfacePartitioning`](https://github.com/christianhelle/refitter/tree/main/src/Refitter.Core/Partitioning) implementation that returns a group key per operation.

```mermaid
flowchart LR
    OPS["All operations<br/>(TRACE dropped: Refit has no attribute for it)"] --> P{"multipleInterfaces"}
    P -- "Unset" --> S["SingleInterfacePartitioning<br/>key: empty<br/>one interface: I{Title}"]
    P -- "ByEndpoint" --> E["ByEndpointInterfacePartitioning<br/>key: path#verb<br/>I{OperationName}, method Execute"]
    P -- "ByTag" --> T["ByTagInterfacePartitioning<br/>key: first tag (or title)<br/>I{Tag}"]
```

Interface names are de-duplicated against the generated contract type names (adding an `Endpoint` or `Api` suffix where needed), and in multi-interface modes, when `generateDeprecatedOperations` is `false`, a group whose operations are all deprecated is skipped.

### Generating a method

For every operation, [`InterfaceGenerator`](https://github.com/christianhelle/refitter/blob/main/src/Refitter.Core/Generation/InterfaceGenerator.cs) asks NSwag for its `CSharpOperationModel` and then builds the Refit method around it:

```mermaid
flowchart TD
    OP["OpenApiOperation"] --> RT["ReturnTypeGenerator<br/>Task / Task of T / IApiResponse / IObservable"]
    OP --> OM["NSwag CreateOperationModel"]
    OM --> PLB

    subgraph PLB["ParameterListBuilder.Build"]
        direction TB
        X1["RouteParameterExtractor"] --> X2["QueryParameterExtractor<br/>(may emit a dynamic querystring wrapper type)"]
        X2 --> X3["BodyParameterExtractor"]
        X3 --> X4["HeaderParameterExtractor"]
        X4 --> X5["FormParameterExtractor<br/>(may emit a form object wrapper type)"]
        X5 --> X6["OptionalParameterReorderer"]
        X6 --> X7["append CancellationToken<br/>or Apizr request options"]
        X7 --> X8["ParameterNameDeduplicator"]
        X8 --> X9["RouteTemplateDisambiguator"]
    end

    RT --> EMIT
    PLB --> EMIT
    OP --> DOCS["XmlDocumentationGenerator"] --> EMIT
    OP --> ATTR["MethodAttributeGenerator<br/>headers, multipart, etc."] --> EMIT
    EMIT["[Verb(path)] ReturnType Name(parameters);<br/>(QUERY: [QueryMethodAttribute(path)], a generated attribute)"]
```

When Apizr is enabled together with `optionalParameters`, an extra overload without the optional parameters is emitted. Wrapper types created for dynamic querystrings and form objects are returned alongside the interfaces as non-interface `GeneratedCode` entries, so they end up in their own files in multi-file mode.

### Dependency injection registration

When `dependencyInjectionSettings` is set, [`DependencyInjectionGenerator`](https://github.com/christianhelle/refitter/blob/main/src/Refitter.Core/Pipeline/DependencyInjectionGenerator.cs) emits an `IServiceCollection` extension method that registers every generated interface:

```mermaid
flowchart LR
    R["AddRefitClient (or AddRefitGeneratedClient)"] --> B["ConfigureHttpClient<br/>BaseAddress"]
    B --> H["AddHttpMessageHandler<br/>for each configured handler"]
    H --> T{"transientErrorHandler"}
    T -- "Polly" --> PO["AddPolicyHandler<br/>WaitAndRetryAsync + DecorrelatedJitterBackoffV2"]
    T -- "HttpResilience" --> HR["AddStandardResilienceHandler<br/>HttpRetryStrategyOptions"]
    T -- "None" --> N["(nothing)"]
```

With `apizrSettings`, [`ApizrRegistrationGenerator`](https://github.com/christianhelle/refitter/blob/main/src/Refitter.Core/Apizr/ApizrRegistrationGenerator.cs) emits either a `Configure...ApizrManager(s)` extension (DI) or a static `Build...ApizrManager(s)` method, composed from adapters for caching, mapping, mediation, file transfer, retry, priority and handlers.

## Formatting the output

`RefitGenerator` formats the `GenerationResult` in one of two ways.

**Single file** (`FormatSingleFile`) concatenates, in order: interfaces (if `generateClients`), contracts (if `generateContracts`, with namespace prefixes already imported by the interface file removed), the serializer context, and the DI code. The contract type suffix is then applied, and `RefitterRunner` normalizes line endings to CRLF.

**Multiple files** (`FormatMultipleFiles`) returns one `GeneratedCode` per interface or wrapper type, plus `Contracts`, the serializer context type and `DependencyInjection`. Every file is named `{TypeName}.cs`.

## Planning the output paths

[`OutputPlanner`](https://github.com/christianhelle/refitter/blob/main/src/Refitter.Core/Pipeline/OutputPlanner.cs) turns generated code into `PlannedFile` objects. For settings-file runs, paths are resolved against the `.refitter` file's directory. For direct CLI runs, paths are used as given and may be relative to the current directory: in single-file mode `--output` is the file path (default `Output.cs`); in multi-file mode `--output` is a directory (default the current directory) and each file is written as `{TypeName}.cs` inside it. The planner only computes paths; whether they are written is up to the host.

```mermaid
flowchart TD
    START["GeneratorOutput"] --> MF{"multiple files?"}
    MF -- no --> SF{"settings file run?"}
    SF -- no --> CLI1["CLI --output value<br/>or Output.cs"]
    SF -- yes --> SFP["outputFolder / outputFilename<br/>relative to the .refitter file"]
    MF -- yes --> EACH["for each GeneratedCode"]
    EACH --> CF{"Contracts file and<br/>contractsOutputFolder set and<br/>different from outputFolder?"}
    CF -- yes --> CPATH["contractsOutputFolder/Contracts.cs"]
    CF -- no --> OPATH["outputFolder (or CLI output dir)/TypeName.cs"]
```

Setting `contractsOutputFolder` implies multiple files: [`RefitterSettingsLoader.ApplyDefaults`](https://github.com/christianhelle/refitter/blob/main/src/Refitter.Core/Settings/RefitterSettingsLoader.cs) turns on `generateMultipleFiles` in that case, and defaults `outputFilename` to `<name of the .refitter file>.cs`.

## Warnings and diagnostics

After generation, `RefitterRunner` adds:

| Kind | When |
|---|---|
| `WarningKind.DateFormatOverride` | `dateFormat` is set but ignored because `useIsoDateFormat` is enabled |
| `WarningKind.DeprecatedSetting` | The deprecated `usePolly` setting is used |
| `RunnerDiagnosticKind.AllPathsFiltered` | `includePathMatches` removed every path from the specification |
| `RunnerDiagnosticKind.OperationIdNotFound` | One or more `includeOperationIds` entries were not found in the OpenAPI document |
| Validation diagnostics | Errors and warnings from the optional `IValidator` |

Hosts decide which of these to surface. On success, the CLI prints the configuration warnings, the all-paths-filtered warning, and missing operation ID warnings; validation errors and warnings are only printed when validation fails. `Refitter.MSBuild` inherits that output through the CLI. The source generator reports error diagnostics as `REFITTER000`, the date-format warning as `REFITTER002`, and missing operation ID warnings as `REFITTER012`, but it does **not** report `AllPathsFiltered`, so a filter that removes every path silently produces an empty interface there.

## Validation

Validation is optional and pluggable through `IValidator`. The CLI's [`OpenApiValidatorAdapter`](https://github.com/christianhelle/refitter/tree/main/src/Refitter.Core/Validation) checks the references with `OpenApiDocumentReader`, loads the specification with Microsoft.OpenApi (independently of NSwag), walks it to collect statistics (paths, operations, schemas and so on, shown by the CLI), and checks strings that end up inside C# attributes. Errors make `ThrowIfInvalid()` throw an `OpenApiValidationException` before anything is written.
