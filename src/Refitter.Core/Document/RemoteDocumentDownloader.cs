using System.Net;
using System.Text;

namespace Refitter.Core;

/// <summary>
/// Downloads the content of a remote reference for the reference resolvers. The resolvers download the content
/// themselves, instead of letting NJsonSchema do it, so the content can be checked before any parser reads
/// it, and so a response of unbounded size is never buffered.
/// </summary>
internal static class RemoteDocumentDownloader
{
    /// <summary>
    /// The largest response accepted. Real OpenAPI documents are a few megabytes at most.
    /// </summary>
    internal const long MaxResponseBytes = 50L * 1024 * 1024;

    /// <summary>
    /// The longest a download may take from sending the request to reading the last byte of the body.
    /// </summary>
    internal static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(30);

    private static readonly Lazy<HttpClient> SharedClient = new(CreateHttpClient);

    internal static async Task<string> DownloadAsync(
        string url,
        long maxBytes = MaxResponseBytes,
        CancellationToken cancellationToken = default,
        TimeSpan? timeout = null)
    {
        // HttpClient.Timeout stops applying once the headers arrive when reading with ResponseHeadersRead,
        // so one deadline covers the whole download, including a body that stalls after the headers
        var deadline = timeout ?? DefaultTimeout;
        using var timeoutSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutSource.CancelAfter(deadline);

        try
        {
            return await DownloadWithinDeadlineAsync(url, maxBytes, timeoutSource.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new ReferenceResolutionException(
                $"Remote reference \"{url}\" timed out after {deadline.TotalSeconds:0} seconds and is rejected.", ex);
        }
    }

    private static async Task<string> DownloadWithinDeadlineAsync(
        string url,
        long maxBytes,
        CancellationToken cancellationToken)
    {
        using var response = await GetFollowingAllowedRedirectsAsync(url, cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();

        if (response.Content.Headers.ContentLength > maxBytes)
            throw TooLarge(url, maxBytes);

        using var buffer = new MemoryStream();
        using (var stream = await response.Content.ReadAsStreamWithCancellationAsync(cancellationToken).ConfigureAwait(false))
        {
            var chunk = new byte[81920];
            int read;
            while ((read = await stream.ReadAsync(chunk, 0, chunk.Length, cancellationToken).ConfigureAwait(false)) > 0)
            {
                if (buffer.Length + read > maxBytes)
                    throw TooLarge(url, maxBytes);

                await buffer.WriteAsync(chunk, 0, read, cancellationToken).ConfigureAwait(false);
            }
        }

        buffer.Position = 0;
        using var reader = new StreamReader(buffer, GetEncoding(response), detectEncodingFromByteOrderMarks: true);
        return await reader.ReadToEndWithCancellationAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Sends the request and follows redirects one hop at a time, so each server-chosen destination can be
    /// checked before the request is sent. The shared client does not follow redirects by itself.
    /// </summary>
    private static async Task<HttpResponseMessage> GetFollowingAllowedRedirectsAsync(
        string url,
        CancellationToken cancellationToken)
    {
        var uri = new Uri(url, UriKind.Absolute);
        var redirects = 0;
        while (true)
        {
            var response = await SharedClient.Value
                .GetAsync(uri, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
                .ConfigureAwait(false);

            if (!IsRedirect(response.StatusCode) || response.Headers.Location is not { } location)
                return response;

            try
            {
                if (redirects++ >= RemoteRedirectPolicy.MaxRedirects)
                {
                    throw new ReferenceResolutionException(
                        $"Remote reference \"{url}\" redirected more than " +
                        $"{RemoteRedirectPolicy.MaxRedirects} times and is rejected.");
                }

                var destination = location.IsAbsoluteUri ? location : new Uri(uri, location);
                await RemoteRedirectPolicy.EnsureAllowedAsync(uri, destination, cancellationToken).ConfigureAwait(false);
                uri = destination;
            }
            finally
            {
                response.Dispose();
            }
        }
    }

    private const int PermanentRedirect = 308;

    private static bool IsRedirect(HttpStatusCode statusCode) =>
        statusCode is HttpStatusCode.MovedPermanently or HttpStatusCode.Found or HttpStatusCode.SeeOther
            or HttpStatusCode.TemporaryRedirect || (int)statusCode == PermanentRedirect;

    private static ReferenceResolutionException TooLarge(string url, long maxBytes) =>
        new($"Remote reference \"{url}\" is larger than the supported limit of {maxBytes} bytes and is rejected.");

    private static Encoding GetEncoding(HttpResponseMessage response)
    {
        var charSet = response.Content.Headers.ContentType?.CharSet?.Trim('"', ' ');
        if (string.IsNullOrEmpty(charSet))
            return Encoding.UTF8;

        try
        {
            return Encoding.GetEncoding(charSet);
        }
        catch (ArgumentException)
        {
            return Encoding.UTF8;
        }
    }

    private static HttpClient CreateHttpClient()
    {
        var client = new HttpClient(
            new HttpClientHandler
            {
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,

                // Each redirect destination is chosen by the server, so it is checked before the next request
                // instead of being followed inside the handler
                AllowAutoRedirect = false,

                // The client is shared by every download in the process, so a cookie set by one server
                // must not reach a later, unrelated download
                UseCookies = false
            })
        {
            Timeout = DefaultTimeout
        };

        client.DefaultRequestHeaders.Add(
            "User-Agent",
            $"refitter/{typeof(RemoteDocumentDownloader).Assembly.GetName().Version}");

        return client;
    }
}
