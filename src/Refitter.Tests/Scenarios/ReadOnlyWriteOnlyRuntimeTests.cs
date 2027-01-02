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

        var responseJson = "{\"id\":5,\"count\":7,\"createdAt\":\"2020-01-02T03:04:05+00:00\",\"birthDate\":\"2020-01-02\",\"history\":[\"a\"],\"password\":\"secret\",\"pin\":8,\"secretDate\":\"2021-02-03T04:05:06+00:00\",\"secretDay\":\"2021-02-03\",\"name\":\"x\"}";
        var order = JsonSerializer.Deserialize(responseJson, OrdersAPISerializerContext.Default.Order)!;
        Check(order.Id == 5 && order.Count == 7, "read-only value types were not deserialized");
        Check(order.CreatedAt == DateTimeOffset.Parse("2020-01-02T03:04:05+00:00"), "read-only nullable DateTimeOffset was not deserialized");
        Check(order.BirthDate == DateTimeOffset.Parse("2020-01-02"), "read-only date was not deserialized");
        Check(order.History.Count == 1 && order.History.First() == "a", "read-only collection was not deserialized");
        Check(order.Password is null && order.Pin is null && order.SecretDate == default && order.SecretDay == default, "write-only properties were deserialized");
        Check(order.Name == "x", "normal property was not deserialized");

        order.Password = "newsecret";
        order.Pin = 9;
        order.SecretDate = new DateTimeOffset(2022, 1, 2, 3, 4, 5, TimeSpan.Zero);
        order.SecretDay = new DateTimeOffset(2022, 1, 3, 0, 0, 0, TimeSpan.Zero);

        AssertRequestJson(JsonSerializer.Serialize(order, OrdersAPISerializerContext.Default.Order), "source-generated context");
        AssertRequestJson(JsonSerializer.Serialize(order), "reflection");

        var defaults = new Order { Name = "n", History = new List<string>() };
        var defaultsJson = JsonSerializer.Serialize(defaults, OrdersAPISerializerContext.Default.Order);
        using (var document = JsonDocument.Parse(defaultsJson))
        {
            var root = document.RootElement;
            foreach (var omitted in new[] { "id", "count", "createdAt", "birthDate", "history" })
                Check(!root.TryGetProperty(omitted, out _), $"default request serialized read-only property '{omitted}': {defaultsJson}");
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
            foreach (var omitted in new[] { "id", "count", "createdAt", "birthDate", "history" })
                Check(!root.TryGetProperty(omitted, out _), $"{serializer} serialized read-only property '{omitted}': {json}");

            Check(root.GetProperty("password").GetString() == "newsecret", $"{serializer} lost write-only string: {json}");
            Check(root.GetProperty("pin").GetInt32() == 9, $"{serializer} lost write-only nullable integer: {json}");
            Check(root.GetProperty("secretDate").GetDateTimeOffset() == new DateTimeOffset(2022, 1, 2, 3, 4, 5, TimeSpan.Zero), $"{serializer} lost write-only DateTimeOffset: {json}");
            Check(root.GetProperty("secretDay").GetString() == "2022-01-03", $"{serializer} lost write-only date format: {json}");
            Check(root.GetProperty("name").GetString() == "x", $"{serializer} lost normal property: {json}");
        }
        """;

    [TestMethod]
    [TestCategory("Integration")]
    [DataRow("net8.0", "8.0")]
    [DataRow("net9.0", "9.0")]
    public async Task Pre_10_Directional_Serialization_Works_On_Real_SystemTextJson_Runtime(
        string targetFramework,
        string jsonLibraryVersion)
    {
        var generatedCode = await GenerateCode(decimal.Parse(jsonLibraryVersion, CultureInfo.InvariantCulture));

        var (exitCode, output) = RunGeneratedCode(targetFramework, generatedCode);

        exitCode.Should().Be(0, output);
    }

    private static async Task<string> GenerateCode(decimal jsonLibraryVersion)
    {
        var workingDirectory = CreateWorkingDirectory();
        var openApiPath = Path.Combine(workingDirectory, "openapi.yml");

        try
        {
            await File.WriteAllTextAsync(openApiPath, OpenApiSpec);

            var settings = new RefitGeneratorSettings
            {
                OpenApiPath = openApiPath,
                Namespace = "OrdersApi",
                GenerateClients = false,
                GenerateJsonSerializerContext = true,
                CodeGeneratorSettings = new CodeGeneratorSettings
                {
                    JsonLibraryVersion = jsonLibraryVersion
                }
            };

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
        string generatedCode)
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
            File.WriteAllText(programPath, RuntimeProgram);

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
