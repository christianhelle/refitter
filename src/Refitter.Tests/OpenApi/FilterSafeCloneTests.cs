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
