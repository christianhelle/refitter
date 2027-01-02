using System.Diagnostics;
using System.Globalization;
using System.Text;
using AwesomeAssertions;
using Refitter.Core;

namespace Refitter.Tests.Scenarios;

[TestClass]
public class ReadOnlyWriteOnlyRuntimeTests
{
    private const string OpenApiSpec = """
        openapi: '3.0.1'
        info:
          title: 'Orders API'
          version: '1.0'
        paths:
          /orders:
            post:
              operationId: 'CreateOrder'
              requestBody:
                required: true
                content:
                  application/json:
                    schema:
                      $ref: '#/components/schemas/Order'
              responses:
                '200':
                  description: 'OK'
                  content:
                    application/json:
                      schema:
                        $ref: '#/components/schemas/Order'
        components:
          schemas:
            Order:
              type: object
              required: [id, password, secretDate]
              properties:
                id:
                  type: integer
                  readOnly: true
                count:
                  type: integer
                  nullable: true
                  readOnly: true
                createdAt:
                  type: string
                  format: date-time
                  nullable: true
                  readOnly: true
                birthDate:
                  type: string
                  format: date
                  readOnly: true
                history:
                  type: array
                  readOnly: true
                  items:
                    type: string
                metadata:
                  type: object
                  readOnly: true
                  additionalProperties:
                    type: string
                password:
                  type: string
                  writeOnly: true
                pin:
                  type: integer
                  nullable: true
                  writeOnly: true
                secretDate:
                  type: string
                  format: date-time
                  writeOnly: true
                secretDay:
                  type: string
                  format: date
                  writeOnly: true
                name:
                  type: string
            Base:
              type: object
              properties:
                id:
                  type: integer
                  readOnly: true
                secret:
                  type: string
                  writeOnly: true
                name:
                  type: string
            ChildReadOnly:
              allOf:
                - $ref: '#/components/schemas/Base'
                - type: object
                  properties:
                    id:
                      type: integer
                      readOnly: true
            ChildNormal:
              allOf:
                - $ref: '#/components/schemas/Base'
                - type: object
                  properties:
                    id:
                      type: integer
                    secret:
                      type: string
        """;

    private const string RuntimeProgram = """
        using System;
        using System.Collections.Generic;
        using System.Text.Json;
        using OrdersApi;

        static void Check(bool condition, string message)
        {
            if (!condition)
                throw new InvalidOperationException(message);
        }

        var responseJson = "{\"id\":5,\"count\":7,\"createdAt\":\"2020-01-02T03:04:05+00:00\",\"birthDate\":\"2020-01-02\",\"history\":[\"a\"],\"metadata\":{\"k\":\"v\"},\"password\":\"secret\",\"pin\":8,\"secretDate\":\"2021-02-03T04:05:06+00:00\",\"secretDay\":\"2021-02-03\",\"name\":\"x\"}";
        var order = JsonSerializer.Deserialize(responseJson, OrdersAPISerializerContext.Default.Order)!;
        Check(order.Id == 5 && order.Count == 7, "read-only value types were not deserialized");
        Check(order.CreatedAt == DateTimeOffset.Parse("2020-01-02T03:04:05+00:00"), "read-only nullable DateTimeOffset was not deserialized");
        Check(order.BirthDate == DateTimeOffset.Parse("2020-01-02"), "read-only date was not deserialized");
        Check(order.History.Count == 1 && order.History.First() == "a", "read-only collection was not deserialized");
        Check(order.Metadata["k"] == "v", "read-only dictionary was not deserialized");
        Check(order.Password is null && order.Pin is null && order.SecretDate == default && order.SecretDay == default, "write-only properties were deserialized");
        Check(order.Name == "x", "normal property was not deserialized");

        order.Password = "newsecret";
        order.Pin = 9;
        order.SecretDate = new DateTimeOffset(2022, 1, 2, 3, 4, 5, TimeSpan.Zero);
        order.SecretDay = new DateTimeOffset(2022, 1, 3, 0, 0, 0, TimeSpan.Zero);

        AssertRequestJson(JsonSerializer.Serialize(order, OrdersAPISerializerContext.Default.Order), "source-generated context");
        AssertRequestJson(JsonSerializer.Serialize(order), "reflection");

        var defaults = new Order { Name = "n" };
        var defaultsJson = JsonSerializer.Serialize(defaults, OrdersAPISerializerContext.Default.Order);
        using (var document = JsonDocument.Parse(defaultsJson))
        {
            var root = document.RootElement;
            foreach (var omitted in new[] { "id", "count", "createdAt", "birthDate", "history", "metadata" })
                Check(!root.TryGetProperty(omitted, out _), $"default request serialized read-only property '{omitted}': {defaultsJson}");
        }

        var emptyCollections = JsonSerializer.Deserialize("{\"history\":[],\"metadata\":{},\"name\":\"n\"}", OrdersAPISerializerContext.Default.Order)!;
        var emptyCollectionsJson = JsonSerializer.Serialize(emptyCollections, OrdersAPISerializerContext.Default.Order);
        using (var document = JsonDocument.Parse(emptyCollectionsJson))
        {
            var root = document.RootElement;
            Check(!root.TryGetProperty("history", out _), $"empty read-only collection was serialized: {emptyCollectionsJson}");
            Check(!root.TryGetProperty("metadata", out _), $"empty read-only dictionary was serialized: {emptyCollectionsJson}");
        }

        var baseObject = JsonSerializer.Deserialize("{\"id\":9,\"secret\":\"s\",\"name\":\"b\"}", OrdersAPISerializerContext.Default.Base)!;
        Check(baseObject.Id == 9 && baseObject.Secret is null && baseObject.Name == "b", "base directional properties failed");
        baseObject.Secret = "bs";
        AssertBaseRequestJson(JsonSerializer.Serialize(baseObject, OrdersAPISerializerContext.Default.Base), "base");

        var childReadOnly = JsonSerializer.Deserialize("{\"id\":5,\"secret\":\"s\",\"name\":\"c\"}", OrdersAPISerializerContext.Default.ChildReadOnly)!;
        Check(childReadOnly.Id == 5 && childReadOnly.Secret is null && childReadOnly.Name == "c", "child restated read-only property failed");
        childReadOnly.Secret = "cs";
        AssertBaseRequestJson(JsonSerializer.Serialize(childReadOnly, OrdersAPISerializerContext.Default.ChildReadOnly), "child read-only");

        var childNormal = JsonSerializer.Deserialize("{\"id\":6,\"secret\":\"s\",\"name\":\"n\"}", OrdersAPISerializerContext.Default.ChildNormal)!;
        Check(childNormal.Id == 6 && childNormal.Secret == "s" && childNormal.Name == "n", "child normal property override failed");
        var childNormalJson = JsonSerializer.Serialize(childNormal, OrdersAPISerializerContext.Default.ChildNormal);
        using (var document = JsonDocument.Parse(childNormalJson))
        {
            var root = document.RootElement;
            Check(root.GetProperty("id").GetInt32() == 6, $"child normal id lost: {childNormalJson}");
            Check(root.GetProperty("secret").GetString() == "s", $"child normal secret lost: {childNormalJson}");
            Check(root.GetProperty("name").GetString() == "n", $"child normal name lost: {childNormalJson}");
        }

        const string malformedResponse = "{\"password\":{\"nested\":true},\"pin\":\"oops\",\"secretDay\":\"not-a-date\",\"name\":\"y\"}";
        var malformed = JsonSerializer.Deserialize(malformedResponse, OrdersAPISerializerContext.Default.Order)!;
        Check(malformed.Name == "y" && malformed.Password is null && malformed.Pin is null && malformed.SecretDay == default, "malformed write-only values were not skipped by source-generated context");
        var malformedReflection = JsonSerializer.Deserialize<Order>(malformedResponse)!;
        Check(malformedReflection.Name == "y" && malformedReflection.Password is null && malformedReflection.Pin is null && malformedReflection.SecretDay == default, "malformed write-only values were not skipped by reflection");

        static void AssertRequestJson(string json, string serializer)
        {
            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;
            foreach (var omitted in new[] { "id", "count", "createdAt", "birthDate", "history", "metadata" })
                Check(!root.TryGetProperty(omitted, out _), $"{serializer} serialized read-only property '{omitted}': {json}");

            Check(root.GetProperty("password").GetString() == "newsecret", $"{serializer} lost write-only string: {json}");
            Check(root.GetProperty("pin").GetInt32() == 9, $"{serializer} lost write-only nullable integer: {json}");
            Check(root.GetProperty("secretDate").GetDateTimeOffset() == new DateTimeOffset(2022, 1, 2, 3, 4, 5, TimeSpan.Zero), $"{serializer} lost write-only DateTimeOffset: {json}");
            Check(root.GetProperty("secretDay").GetString() == "2022-01-03", $"{serializer} lost write-only date format: {json}");
            Check(root.GetProperty("name").GetString() == "x", $"{serializer} lost normal property: {json}");
        }

        static void AssertBaseRequestJson(string json, string serializer)
        {
            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;
            Check(!root.TryGetProperty("id", out _), $"{serializer} serialized read-only id: {json}");
            Check(root.GetProperty("secret").GetString() == "bs" || root.GetProperty("secret").GetString() == "cs", $"{serializer} lost write-only secret: {json}");
            Check(root.GetProperty("name").GetString() is "b" or "c", $"{serializer} lost name: {json}");
        }
        """;

    private const string ImmutableRecordsSpec = """
        openapi: '3.0.1'
        info:
          title: 'Immutable API'
          version: '1.0'
        paths:
          /records:
            post:
              operationId: 'CreateRecord'
              requestBody:
                required: true
                content:
                  application/json:
                    schema:
                      $ref: '#/components/schemas/Child'
              responses:
                '200':
                  description: 'OK'
                  content:
                    application/json:
                      schema:
                        $ref: '#/components/schemas/Child'
        components:
          schemas:
            Base:
              type: object
              properties:
                id:
                  type: integer
                  readOnly: true
                count:
                  type: integer
                  nullable: true
                  readOnly: true
                secret:
                  type: string
                  writeOnly: true
                pin:
                  type: integer
                  nullable: true
                  writeOnly: true
                name:
                  type: string
            Child:
              allOf:
                - $ref: '#/components/schemas/Base'
                - type: object
                  properties:
                    extra:
                      type: string
            SingleInt:
              type: object
              required: [id]
              properties:
                id:
                  type: integer
                  readOnly: true
        """;

    private const string ImmutableRecordsRuntimeProgram = """
        using System;
        using System.Text.Json;
        using ImmutableApi;

        static void Check(bool condition, string message)
        {
            if (!condition)
                throw new InvalidOperationException(message);
        }

        var baseObject = JsonSerializer.Deserialize("{\"id\":5,\"count\":7,\"secret\":\"s\",\"pin\":8,\"name\":\"b\"}", ImmutableAPISerializerContext.Default.Base)!;
        Check(baseObject.Id == 5 && baseObject.Count == 7 && baseObject.Secret is null && baseObject.Pin is null && baseObject.Name == "b", "immutable base record deserialization failed");
        var baseReflection = JsonSerializer.Deserialize<Base>("{\"id\":6,\"count\":8,\"secret\":\"s\",\"pin\":9,\"name\":\"br\"}")!;
        Check(baseReflection.Id == 6 && baseReflection.Count == 8 && baseReflection.Secret is null && baseReflection.Pin is null && baseReflection.Name == "br", "immutable base record reflection deserialization failed");
        var baseRequest = baseObject with { Secret = "bs", Pin = 9 };
        var baseJson = JsonSerializer.Serialize(baseRequest, ImmutableAPISerializerContext.Default.Base);
        using (var document = JsonDocument.Parse(baseJson))
        {
            var root = document.RootElement;
            Check(!root.TryGetProperty("id", out _) && !root.TryGetProperty("count", out _), $"immutable base record serialized read-only properties: {baseJson}");
            Check(root.GetProperty("secret").GetString() == "bs" && root.GetProperty("pin").GetInt32() == 9 && root.GetProperty("name").GetString() == "b", $"immutable base record lost write-only or normal properties: {baseJson}");
        }

        var single = JsonSerializer.Deserialize("{\"id\":5}", ImmutableAPISerializerContext.Default.SingleInt)!;
        Check(single.Id == 5, "immutable single-property record deserialization failed");
        var singleJson = JsonSerializer.Serialize(single, ImmutableAPISerializerContext.Default.SingleInt);
        Check(!singleJson.Contains("\"id\"", StringComparison.Ordinal), $"immutable single-property record serialized read-only id: {singleJson}");

        var child = JsonSerializer.Deserialize("{\"id\":7,\"count\":9,\"secret\":\"s\",\"pin\":10,\"name\":\"n\",\"extra\":\"e\"}", ImmutableAPISerializerContext.Default.Child)!;
        Check(child.Id == 7 && child.Count == 9 && child.Secret is null && child.Pin is null && child.Name == "n" && child.Extra == "e", "immutable child record deserialization failed");
        var childRequest = child with { Secret = "cs", Pin = 11 };
        var childJson = JsonSerializer.Serialize(childRequest, ImmutableAPISerializerContext.Default.Child);
        using (var document = JsonDocument.Parse(childJson))
        {
            var root = document.RootElement;
            Check(!root.TryGetProperty("id", out _) && !root.TryGetProperty("count", out _), $"immutable child record serialized read-only properties: {childJson}");
            Check(root.GetProperty("secret").GetString() == "cs" && root.GetProperty("pin").GetInt32() == 11 && root.GetProperty("name").GetString() == "n" && root.GetProperty("extra").GetString() == "e", $"immutable child record lost properties: {childJson}");
        }
        """;

    private const string ValuePropertySpec = """
        openapi: '3.0.1'
        info:
          title: 'Value API'
          version: '1.0'
        paths:
          /value:
            post:
              operationId: 'UpdateValue'
              requestBody:
                required: true
                content:
                  application/json:
                    schema:
                      $ref: '#/components/schemas/ValueHolder'
              responses:
                '200':
                  description: 'OK'
                  content:
                    application/json:
                      schema:
                        $ref: '#/components/schemas/ValueHolder'
        components:
          schemas:
            ValueHolder:
              type: object
              properties:
                value:
                  type: integer
                  readOnly: true
        """;

    private const string ValueRuntimeProgram = """
        using System;
        using System.Text.Json;
        using ValueApi;

        static void Check(bool condition, string message)
        {
            if (!condition)
                throw new InvalidOperationException(message);
        }

        var holder = JsonSerializer.Deserialize("{\"value\":7}", ValueAPISerializerContext.Default.ValueHolder)!;
        Check(holder.value == 7, "read-only property named value was not deserialized by source-generated context");
        var holderReflection = JsonSerializer.Deserialize<ValueHolder>("{\"value\":8}")!;
        Check(holderReflection.value == 8, "read-only property named value was not deserialized by reflection");
        var json = JsonSerializer.Serialize(holder, ValueAPISerializerContext.Default.ValueHolder);
        Check(!json.Contains("\"value\"", StringComparison.Ordinal), $"read-only value property was serialized: {json}");
        """;

    [TestMethod]
    [TestCategory("Integration")]
    [DataRow("net8.0", "8.0")]
    [DataRow("net9.0", "9.0")]
    public async Task Pre_10_Directional_Serialization_Works_On_Real_SystemTextJson_Runtime(
        string targetFramework,
        string jsonLibraryVersion)
    {
        var generatedCode = await GenerateCode(
            OpenApiSpec,
            "OrdersApi",
            decimal.Parse(jsonLibraryVersion, CultureInfo.InvariantCulture),
            settings =>
            {
                settings.CodeGeneratorSettings = new CodeGeneratorSettings
                {
                    JsonLibraryVersion = settings.CodeGeneratorSettings!.JsonLibraryVersion,
                    GenerateImmutableArrayProperties = true,
                    GenerateImmutableDictionaryProperties = true
                };
            });

        var (exitCode, output) = RunGeneratedCode(targetFramework, generatedCode, RuntimeProgram);

        exitCode.Should().Be(0, output);
    }

    [TestMethod]
    [TestCategory("Integration")]
    [DataRow("net8.0", "8.0")]
    [DataRow("net9.0", "9.0")]
    public async Task Pre_10_Immutable_Records_Round_Trip_On_Real_SystemTextJson_Runtime(
        string targetFramework,
        string jsonLibraryVersion)
    {
        var generatedCode = await GenerateCode(
            ImmutableRecordsSpec,
            "ImmutableApi",
            decimal.Parse(jsonLibraryVersion, CultureInfo.InvariantCulture),
            settings => settings.ImmutableRecords = true);

        var (exitCode, output) = RunGeneratedCode(
            targetFramework,
            generatedCode,
            ImmutableRecordsRuntimeProgram);

        exitCode.Should().Be(0, output);
    }

    [TestMethod]
    [TestCategory("Integration")]
    [DataRow("net8.0", "8.0")]
    [DataRow("net9.0", "9.0")]
    public async Task Pre_10_ReadOnly_Property_Named_Value_Is_Deserialized_With_PreserveOriginal_Naming(
        string targetFramework,
        string jsonLibraryVersion)
    {
        var generatedCode = await GenerateCode(
            ValuePropertySpec,
            "ValueApi",
            decimal.Parse(jsonLibraryVersion, CultureInfo.InvariantCulture),
            settings => settings.PropertyNamingPolicy = PropertyNamingPolicy.PreserveOriginal);

        var (exitCode, output) = RunGeneratedCode(targetFramework, generatedCode, ValueRuntimeProgram);

        exitCode.Should().Be(0, output);
    }

    private static async Task<string> GenerateCode(
        string spec,
        string @namespace,
        decimal jsonLibraryVersion,
        Action<RefitGeneratorSettings>? configure = null)
    {
        var workingDirectory = CreateWorkingDirectory();
        var openApiPath = Path.Combine(workingDirectory, "openapi.yml");

        try
        {
            await File.WriteAllTextAsync(openApiPath, spec);

            var settings = new RefitGeneratorSettings
            {
                OpenApiPath = openApiPath,
                Namespace = @namespace,
                GenerateClients = false,
                GenerateJsonSerializerContext = true,
                CodeGeneratorSettings = new CodeGeneratorSettings
                {
                    JsonLibraryVersion = jsonLibraryVersion
                }
            };
            configure?.Invoke(settings);

            var generator = await RefitGenerator.CreateAsync(settings);
            return generator.Generate();
        }
        finally
        {
            DeleteDirectoryIfExists(workingDirectory);
        }
    }

    private static (int ExitCode, string Output) RunGeneratedCode(
        string targetFramework,
        string generatedCode,
        string program)
    {
        var workingDirectory = CreateWorkingDirectory();
        var projectPath = Path.Combine(workingDirectory, "RuntimeProof.csproj");
        var generatedPath = Path.Combine(workingDirectory, "GeneratedCode.cs");
        var programPath = Path.Combine(workingDirectory, "Program.cs");

        try
        {
            File.WriteAllText(
                projectPath,
                $$"""
                <Project Sdk="Microsoft.NET.Sdk">
                  <PropertyGroup>
                    <OutputType>Exe</OutputType>
                    <TargetFramework>{{targetFramework}}</TargetFramework>
                    <ImplicitUsings>enable</ImplicitUsings>
                    <Nullable>enable</Nullable>
                    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
                  </PropertyGroup>
                </Project>
                """);
            File.WriteAllText(generatedPath, generatedCode);
            File.WriteAllText(programPath, program);

            using var process = new Process
            {
                StartInfo = new ProcessStartInfo(
                    GetDotNetCli(),
                    $"run --project \"{projectPath}\" -c Release --nologo --verbosity quiet")
                {
                    WorkingDirectory = workingDirectory,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            process.Start();

            var output = new StringBuilder()
                .AppendLine(process.StandardOutput.ReadToEnd())
                .AppendLine(process.StandardError.ReadToEnd())
                .ToString();

            process.WaitForExit();
            return (process.ExitCode, output);
        }
        finally
        {
            DeleteDirectoryIfExists(workingDirectory);
        }
    }

    private static string CreateWorkingDirectory()
    {
        var root = Path.Combine(GetRepositoryRoot(), ".test-work", "Issue1501");
        Directory.CreateDirectory(root);

        var workingDirectory = Path.Combine(root, Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workingDirectory);
        return workingDirectory;
    }

    private static void DeleteDirectoryIfExists(string? path)
    {
        if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
            return;

        try
        {
            Directory.Delete(path, true);
        }
        catch
        {
            // Ignore cleanup errors.
        }
    }

    private static string GetDotNetCli() =>
        Environment.OSVersion.Platform is PlatformID.Unix or PlatformID.MacOSX
            ? "dotnet"
            : "dotnet.exe";

    private static string GetRepositoryRoot()
    {
        var directory = new DirectoryInfo(
            Path.GetDirectoryName(typeof(ReadOnlyWriteOnlyRuntimeTests).Assembly.Location)
                ?? AppContext.BaseDirectory);

        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, ".git")) ||
                Directory.Exists(Path.Combine(directory.FullName, ".git")) ||
                File.Exists(Path.Combine(directory.FullName, "src", "Refitter.slnx")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        return Environment.CurrentDirectory;
    }
}
