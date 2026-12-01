using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Refitter.Tests.TestUtilities;

/// <summary>
/// A minimal loopback HTTP server that answers every request with the same body and counts the requests it received
/// </summary>
public sealed class LoopbackHttpServer : IDisposable
{
    private const int MaxStartAttempts = 10;

    private HttpListener listener = new();
    private readonly Func<string, byte[]?> bodyFor;
    private readonly string contentType;
    private int requestCount;

    public LoopbackHttpServer(string responseBody, string contentType = "application/json")
        : this(_ => responseBody, contentType)
    {
    }

    /// <summary>
    /// Answers with a body built from the server's base address, for a document that refers to the server itself
    /// </summary>
    public LoopbackHttpServer(Func<string, string> responseBody, string contentType = "application/json")
    {
        this.contentType = contentType;
        BaseUrl = StartListening();
        var body = Encoding.UTF8.GetBytes(responseBody(BaseUrl));
        bodyFor = _ => body;
    }

    /// <summary>
    /// Answers each path with its own body, and any other path with 404
    /// </summary>
    public LoopbackHttpServer(IReadOnlyDictionary<string, string> bodiesByPath, string contentType = "application/json")
    {
        this.contentType = contentType;
        BaseUrl = StartListening();
        bodyFor = path => bodiesByPath.TryGetValue(path, out var body) ? Encoding.UTF8.GetBytes(body) : null;
    }

    // The free port is found with a probe socket that is closed before the listener binds it, so another test can
    // take the port in between. A listener that fails to start is closed, so retry with a new one on a new port
    private string StartListening()
    {
        for (var attempt = 1; ; attempt++)
        {
            var baseUrl = $"http://127.0.0.1:{FindFreePort()}/";
            try
            {
                listener.Prefixes.Add(baseUrl);
                listener.Start();
                _ = Task.Run(ServeAsync);
                return baseUrl;
            }
            catch (HttpListenerException) when (attempt < MaxStartAttempts)
            {
                listener.Close();
                listener = new HttpListener();
            }
        }
    }

    private static int FindFreePort()
    {
        var probe = new TcpListener(IPAddress.Loopback, 0);
        probe.Start();
        var port = ((IPEndPoint)probe.LocalEndpoint).Port;
        probe.Stop();
        return port;
    }

    /// <summary>
    /// The base address of the server, ending in a slash
    /// </summary>
    public string BaseUrl { get; }

    /// <summary>
    /// The number of requests received so far
    /// </summary>
    public int RequestCount => Volatile.Read(ref requestCount);

    private async Task ServeAsync()
    {
        while (listener.IsListening)
        {
            try
            {
                var context = await listener.GetContextAsync().ConfigureAwait(false);
                Interlocked.Increment(ref requestCount);
                var body = bodyFor(context.Request.Url!.AbsolutePath);
                if (body is null)
                {
                    context.Response.StatusCode = 404;
                    context.Response.Close();
                    continue;
                }

                context.Response.StatusCode = 200;
                context.Response.ContentType = contentType;
                context.Response.ContentLength64 = body.Length;
                await context.Response.OutputStream.WriteAsync(body).ConfigureAwait(false);
                context.Response.Close();
            }
            catch (Exception)
            {
                // The listener was stopped or the client went away
                return;
            }
        }
    }

    public void Dispose() => listener.Close();
}
