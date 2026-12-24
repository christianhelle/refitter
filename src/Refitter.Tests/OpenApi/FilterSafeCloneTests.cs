using System.Net;
using System.Net.Sockets;
using AwesomeAssertions;
using NJsonSchema;
using NJsonSchema.References;
using NSwag;
using Refitter.Core;

namespace Refitter.Tests.OpenApi;

/// <summary>
/// GHSA-m58q-4wj8-v3fj: cloning a caller-supplied document while filtering tags must not fetch external
/// schema references from the network.
/// </summary>
[TestClass]
public class FilterSafeCloneTests
{
    [TestMethod]
    public async Task FilterByTags_Does_Not_Fetch_External_References()
    {
        using var listener = new CountingListener();
        var schema = new JsonSchema { Type = JsonObjectType.Object };
        ((IJsonReferenceBase)schema).ReferencePath =
            $"http://127.0.0.1:{listener.Port}/schema-response.json#/components/schemas/Payload";

        var operation = new OpenApiOperation { Tags = ["Probe"], OperationId = "Probe" };
        var response = new OpenApiResponse { Description = "OK" };
        response.Content["application/json"] = new OpenApiMediaType { Schema = schema };
        operation.Responses["200"] = response;
        var pathItem = new OpenApiPathItem();
        pathItem["get"] = operation;
        var document = new OpenApiDocument
        {
            Info = new OpenApiInfo { Title = "Filter", Version = "1.0.0" },
            Paths = { ["/probe"] = pathItem }
        };

        var act = () => RefitDocumentFilter.FilterByTags(document, ["Probe"]);

        act.Should().Throw<ReferenceResolutionException>()
            .WithMessage("*does not fetch external references*");
        await Task.Delay(200);
        listener.RequestCount.Should().Be(0);
    }

    [TestMethod]
    public void Rejection_Message_Does_Not_Expose_Reference_Secrets()
    {
        var document = CreateDocumentWithExternalSchema("https://[::1]/schema.json?token=SECRET");

        var act = () => RefitDocumentFilter.FilterByTags(document, ["Probe"]);

        var exception = act.Should().Throw<ReferenceResolutionException>().Which;
        exception.Message.Should().NotContain("SECRET");
    }

    [TestMethod]
    public async Task FilterByPath_Rejects_An_Existing_Local_File_Reference()
    {
        var directory = Path.Combine(Path.GetTempPath(), "refitter-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            var referenced = Path.Combine(directory, "schema.json");
            await File.WriteAllTextAsync(referenced, "{\"type\":\"object\",\"properties\":{\"value\":{\"type\":\"string\"}}}");
            var document = CreateDocumentWithExternalSchema($"file://{referenced}#/");

            var act = () => RefitDocumentFilter.FilterByPath(document, ["^/probe$"]);

            act.Should().Throw<ReferenceResolutionException>()
                .WithMessage("*does not fetch external references*");
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [TestMethod]
    public async Task FilterByTags_Rejects_An_Existing_Local_File_Reference()
    {
        var directory = Path.Combine(Path.GetTempPath(), "refitter-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            var referenced = Path.Combine(directory, "schema.json");
            await File.WriteAllTextAsync(referenced, "{\"type\":\"object\",\"properties\":{\"value\":{\"type\":\"string\"}}}");
            var document = CreateDocumentWithExternalSchema(referenced);

            var act = () => RefitDocumentFilter.FilterByTags(document, ["Probe"]);

            act.Should().Throw<ReferenceResolutionException>()
                .WithMessage("*does not fetch external references*");
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [TestMethod]
    public async Task FilterByOperationIds_Rejects_An_Existing_Local_File_Reference()
    {
        var directory = Path.Combine(Path.GetTempPath(), "refitter-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            var referenced = Path.Combine(directory, "schema.json");
            await File.WriteAllTextAsync(referenced, "{\"type\":\"object\",\"properties\":{\"value\":{\"type\":\"string\"}}}");
            var document = CreateDocumentWithExternalSchema(referenced);

            var act = () => RefitDocumentFilter.FilterByOperationIds(document, ["Probe"]);

            act.Should().Throw<ReferenceResolutionException>()
                .WithMessage("*does not fetch external references*");
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    private static OpenApiDocument CreateDocumentWithExternalSchema(string reference)
    {
        var schema = new JsonSchema { Type = JsonObjectType.Object };
        ((IJsonReferenceBase)schema).ReferencePath = reference;
        var operation = new OpenApiOperation { Tags = ["Probe"], OperationId = "Probe" };
        var response = new OpenApiResponse { Description = "OK" };
        response.Content["application/json"] = new OpenApiMediaType { Schema = schema };
        operation.Responses["200"] = response;
        var pathItem = new OpenApiPathItem();
        pathItem["get"] = operation;
        return new OpenApiDocument
        {
            Info = new OpenApiInfo { Title = "Filter", Version = "1.0.0" },
            Paths = { ["/probe"] = pathItem }
        };
    }

    [TestMethod]
    public async Task Filters_And_Generates_A_Loaded_MultiFile_Document()
    {
        const string spec = """
            openapi: '3.0.0'
            info: { version: '1.0.0', title: 'Multi File API' }
            paths:
              /users:
                get:
                  tags: ['Users']
                  operationId: 'getUsers'
                  responses:
                    '200':
                      description: 'Success'
                      content:
                        application/json:
                          schema:
                            $ref: './components.yml#/components/schemas/User'
              /other:
                get:
                  tags: ['Other']
                  operationId: 'getOther'
                  responses:
                    '200': { description: 'Success' }
            """;
        const string components = """
            components:
              schemas:
                User:
                  type: object
                  properties:
                    id: { type: integer, format: int32 }
                    name: { type: string }
            """;
        var folder = Path.Combine(Path.GetTempPath(), "refitter-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        try
        {
            var specFile = Path.Combine(folder, "main.yml");
            await File.WriteAllTextAsync(specFile, spec);
            await File.WriteAllTextAsync(Path.Combine(folder, "components.yml"), components);
            var document = await OpenApiDocumentFactory.CreateAsync(specFile);

            var filtered = RefitDocumentFilter.FilterByTags(document, ["Users"]);
            var generated = new RefitGenerator(new RefitGeneratorSettings(), filtered).Generate();

            filtered.Paths.Should().ContainKey("/users");
            filtered.Paths.Should().NotContainKey("/other");
            generated.Should().Contain("class User");
            generated.Should().Contain("Task<User> GetUsers(");
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    private sealed class CountingListener : IDisposable
    {
        private readonly TcpListener listener = new(IPAddress.Loopback, 0);
        private readonly CancellationTokenSource cts = new();
        private readonly Task acceptTask;
        private int requests;

        public CountingListener()
        {
            listener.Start();
            acceptTask = Task.Run(AcceptAsync);
        }

        public int Port => ((IPEndPoint)listener.LocalEndpoint).Port;

        public int RequestCount => Volatile.Read(ref requests);

        public void Dispose()
        {
            cts.Cancel();
            listener.Stop();
            try { acceptTask.Wait(TimeSpan.FromSeconds(2)); } catch { }
            cts.Dispose();
        }

        private async Task AcceptAsync()
        {
            try
            {
                while (!cts.IsCancellationRequested)
                {
                    using var client = await listener.AcceptTcpClientAsync(cts.Token);
                    Interlocked.Increment(ref requests);
                }
            }
            catch (Exception)
            {
            }
        }
    }
}
