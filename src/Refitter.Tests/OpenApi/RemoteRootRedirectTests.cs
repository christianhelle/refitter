using System.Net;
using System.Net.Sockets;
using System.Text;
using AwesomeAssertions;
using Refitter.Core;

namespace Refitter.Tests.OpenApi;

/// <summary>
/// Regression coverage for GHSA-38mq-w2pp-499w: a redirect returned while downloading a remote root
/// document must not let the server choose a loopback or private-network destination.
/// </summary>
[TestClass]
public class RemoteRootRedirectTests
{
    private const string Spec =
        "{\"openapi\":\"3.0.0\",\"info\":{\"title\":\"t\",\"version\":\"1\"},\"paths\":{}}";

    [TestMethod]
    public async Task Rejects_A_Redirect_To_A_Loopback_Destination()
    {
        await using var privateService = new CountingServer(Spec);
        await using var redirect = new RedirectServer(privateService.Url);

        var act = () => OpenApiDocumentFactory.CreateAsync(redirect.Url);

        var exception = (await act.Should().ThrowAsync<InvalidOperationException>()).Which;
        exception.Message.Should().Contain("redirect");
        exception.Message.Should().Contain("loopback");
        privateService.RequestCount.Should().Be(0);
    }

    [TestMethod]
    public async Task Rejects_A_Redirect_To_A_Different_Loopback_Port()
    {
        await using var privateService = new CountingServer(Spec);
        await using var redirect = new RedirectServer(privateService.Url);

        var act = () => OpenApiDocumentFactory.CreateAsync(redirect.Url);

        await act.Should().ThrowAsync<InvalidOperationException>();
        privateService.RequestCount.Should().Be(0);
    }

    [TestMethod]
    public async Task Follows_A_Same_Origin_Redirect()
    {
        await using var server = new SameOriginRedirectServer(Spec);

        var document = await OpenApiDocumentFactory.CreateAsync(server.Url);

        document.Should().NotBeNull();
        server.RequestCount.Should().Be(2);
    }

    private sealed class RedirectServer : IAsyncDisposable
    {
        private readonly TcpListener listener = new(IPAddress.Loopback, 0);
        private readonly string location;
        private readonly Task acceptTask;

        public RedirectServer(string location)
        {
            this.location = location;
            listener.Start();
            acceptTask = Task.Run(ServeAsync);
        }

        public string Url => $"http://127.0.0.1:{((IPEndPoint)listener.LocalEndpoint).Port}/openapi";

        public async ValueTask DisposeAsync()
        {
            listener.Stop();
            await acceptTask;
        }

        private async Task ServeAsync()
        {
            try
            {
                using var client = await listener.AcceptTcpClientAsync();
                await client.GetStream().ReadRequestAsync();
                await client.GetStream().WriteResponseAsync(302, "Found", "text/plain", "", location);
            }
            catch (SocketException)
            {
            }
            catch (ObjectDisposedException)
            {
            }
            catch (InvalidOperationException)
            {
                // Stop() can race with the accept call and is then reported as "Not listening" rather than
                // as a socket or disposal error, depending on when the kernel call is entered
            }
        }
    }

    private sealed class SameOriginRedirectServer : IAsyncDisposable
    {
        private readonly TcpListener listener = new(IPAddress.Loopback, 0);
        private readonly string body;
        private readonly Task acceptTask;
        private int requests;

        public SameOriginRedirectServer(string body)
        {
            this.body = body;
            listener.Start();
            acceptTask = Task.Run(ServeAsync);
        }

        public string Url => $"http://127.0.0.1:{((IPEndPoint)listener.LocalEndpoint).Port}/openapi";

        public int RequestCount => Volatile.Read(ref requests);

        public async ValueTask DisposeAsync()
        {
            listener.Stop();
            await acceptTask;
        }

        private async Task ServeAsync()
        {
            try
            {
                while (true)
                {
                    using var client = await listener.AcceptTcpClientAsync();
                    var requestLine = await client.GetStream().ReadRequestAsync();
                    Interlocked.Increment(ref requests);

                    if (requestLine.Contains("/openapi ", StringComparison.Ordinal))
                    {
                        await client.GetStream().WriteResponseAsync(302, "Found", "text/plain", "", "/spec");
                        continue;
                    }

                    await client.GetStream().WriteResponseAsync(200, "OK", "application/json", body);
                }
            }
            catch (SocketException)
            {
            }
            catch (ObjectDisposedException)
            {
            }
            catch (InvalidOperationException)
            {
                // Stop() can race with the accept call and is then reported as "Not listening" rather than
                // as a socket or disposal error, depending on when the kernel call is entered
            }
        }
    }

    private sealed class CountingServer : IAsyncDisposable
    {
        private readonly TcpListener listener = new(IPAddress.Loopback, 0);
        private readonly string body;
        private readonly Task acceptTask;
        private int requests;

        public CountingServer(string body)
        {
            this.body = body;
            listener.Start();
            acceptTask = Task.Run(ServeAsync);
        }

        public string Url => $"http://127.0.0.1:{((IPEndPoint)listener.LocalEndpoint).Port}/private";

        public int RequestCount => Volatile.Read(ref requests);

        public async ValueTask DisposeAsync()
        {
            listener.Stop();
            await acceptTask;
        }

        private async Task ServeAsync()
        {
            try
            {
                while (true)
                {
                    using var client = await listener.AcceptTcpClientAsync();
                    await client.GetStream().ReadRequestAsync();
                    Interlocked.Increment(ref requests);
                    await client.GetStream().WriteResponseAsync(200, "OK", "application/json", body);
                }
            }
            catch (SocketException)
            {
            }
            catch (ObjectDisposedException)
            {
            }
            catch (InvalidOperationException)
            {
                // Stop() can race with the accept call and is then reported as "Not listening" rather than
                // as a socket or disposal error, depending on when the kernel call is entered
            }
        }
    }
}

internal static class TestHttpExtensions
{
    public static async Task<string> ReadRequestAsync(this NetworkStream stream)
    {
        using var reader = new StreamReader(stream, Encoding.ASCII, false, 1024, leaveOpen: true);
        var requestLine = await reader.ReadLineAsync() ?? "";
        while (await reader.ReadLineAsync() is { Length: > 0 })
        {
        }

        return requestLine;
    }

    public static async Task WriteResponseAsync(
        this NetworkStream stream,
        int status,
        string reason,
        string contentType,
        string body,
        string? location = null)
    {
        var bytes = Encoding.UTF8.GetBytes(body);
        var header =
            $"HTTP/1.1 {status} {reason}\r\n" +
            $"Content-Type: {contentType}\r\n" +
            $"Content-Length: {bytes.Length}\r\n" +
            (location is null ? "" : $"Location: {location}\r\n") +
            "Connection: close\r\n\r\n";
        await stream.WriteAsync(Encoding.ASCII.GetBytes(header));
        await stream.WriteAsync(bytes);
        await stream.FlushAsync();
    }
}
