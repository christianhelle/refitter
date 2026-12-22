using System.Net;
using System.Net.Sockets;

namespace Refitter.Core;

/// <summary>
/// Decides whether a redirect returned while downloading a remote document may be followed. The caller chooses
/// the document URL, so the first request is not restricted. Every later hop is chosen by the server. The policy
/// performs no DNS lookup and rejects any destination that changes host before a request is sent, preventing
/// DNS rebinding. Same-origin hops and a standard HTTP-to-HTTPS upgrade of a public IP literal host are allowed;
/// origin-changing loopback and private destinations are rejected. See GHSA-95rf-f5fv-5v43.
/// </summary>
internal static class RemoteRedirectPolicy
{
    /// <summary>
    /// The largest number of redirects followed for one download.
    /// </summary>
    internal const int MaxRedirects = 5;

    /// <summary>
    /// Allows same-origin hops and standard HTTP-to-HTTPS upgrades of public IP literals; rejects all other
    /// origin changes and loopback/private destinations.
    /// </summary>
    /// <exception cref="ReferenceResolutionException">The redirect destination is not allowed.</exception>
    public static Task EnsureAllowedAsync(
        Uri current,
        Uri destination,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (!IsHttp(destination))
        {
            throw Blocked(destination, $"the address is not an http(s) URL");
        }

        // A same-origin hop stays on the host the caller chose, so it adds no reachability the caller did not
        // already have. Trailing-slash and default-document redirects therefore keep working
        if (IsSameOrigin(current, destination))
        {
            return Task.CompletedTask;
        }

        if (IsStandardHttpsUpgrade(current, destination) && !IsRestrictedDestination(destination))
        {
            return Task.CompletedTask;
        }

        if (IsRestrictedDestination(destination))
        {
            throw Blocked(destination, "the address is a loopback or private-network destination");
        }

        throw Blocked(destination, "redirects that change host, port, or scheme are not followed");
    }

    internal static bool IsSameOrigin(Uri left, Uri right) =>
        string.Equals(left.Scheme, right.Scheme, StringComparison.OrdinalIgnoreCase) &&
        string.Equals(left.IdnHost, right.IdnHost, StringComparison.OrdinalIgnoreCase) &&
        left.Port == right.Port;

    internal static bool IsSameHost(Uri left, Uri right) =>
        string.Equals(left.IdnHost, right.IdnHost, StringComparison.OrdinalIgnoreCase);

    private static bool IsStandardHttpsUpgrade(Uri current, Uri destination) =>
        IsSameHost(current, destination) &&
        current.Scheme.Equals(Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) &&
        destination.Scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase) &&
        current.Port == 80 &&
        destination.Port == 443 &&
        IPAddress.TryParse(destination.DnsSafeHost, out _);

    private static bool IsHttp(Uri uri) =>
        uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps;

    private static bool IsRestrictedHost(string host) =>
        host.TrimEnd('.').Equals("localhost", StringComparison.OrdinalIgnoreCase) ||
        host.TrimEnd('.').EndsWith(".localhost", StringComparison.OrdinalIgnoreCase);

    private static bool IsRestrictedDestination(Uri destination) =>
        IsRestrictedHost(destination.DnsSafeHost) ||
        (IPAddress.TryParse(destination.DnsSafeHost, out var literal) && IsRestricted(literal));

    /// <summary>
    /// Determines whether <paramref name="address"/> is loopback, private, link-local, or otherwise reserved.
    /// </summary>
    internal static bool IsRestricted(IPAddress address)
    {
        if (address.IsIPv4MappedToIPv6)
        {
            address = address.MapToIPv4();
        }

        if (IPAddress.IsLoopback(address))
        {
            return true;
        }

        if (address.AddressFamily == AddressFamily.InterNetworkV6)
        {
            return address.IsIPv6LinkLocal ||
                   address.IsIPv6SiteLocal ||
                   IsUniqueLocal(address) ||
                   address.IsIPv6Multicast ||
                   IPAddress.IPv6Any.Equals(address) ||
                   IsDocumentation(address);
        }

        var bytes = address.GetAddressBytes();
        return bytes[0] switch
        {
            0 => true,                                    // 0.0.0.0/8 "this network"
            10 => true,                                   // 10.0.0.0/8 private
            100 when bytes[1] is >= 64 and <= 127 => true, // 100.64.0.0/10 carrier-grade NAT
            127 => true,                                  // 127.0.0.0/8 loopback
            169 when bytes[1] == 254 => true,             // 169.254.0.0/16 link-local
            172 when bytes[1] is >= 16 and <= 31 => true, // 172.16.0.0/12 private
            192 when bytes[1] == 0 && bytes[2] == 0 => true,   // 192.0.0.0/24 IETF protocol assignments
            192 when bytes[1] == 168 => true,             // 192.168.0.0/16 private
            198 when bytes[1] is 18 or 19 => true,        // 198.18.0.0/15 benchmarking
            >= 224 and < 240 => true,                     // 224.0.0.0/4 multicast
            >= 240 => true,                               // 240.0.0.0/4 reserved, including broadcast
            _ => IsDocumentation(address)
        };
    }

    private static bool IsDocumentation(IPAddress address)
    {
        var bytes = address.GetAddressBytes();
        if (address.AddressFamily == AddressFamily.InterNetworkV6)
        {
            return bytes[0] == 0x20 && bytes[1] == 0x01 && bytes[2] == 0x0d && bytes[3] == 0xb8;
        }

        return (bytes[0] == 192 && bytes[1] == 0 && bytes[2] == 2) ||
               (bytes[0] == 198 && bytes[1] == 51 && bytes[2] == 100) ||
               (bytes[0] == 203 && bytes[1] == 0 && bytes[2] == 113);
    }

    private static bool IsUniqueLocal(IPAddress address) =>
        (address.GetAddressBytes()[0] & 0xFE) == 0xFC;

    private static ReferenceResolutionException Blocked(Uri destination, string reason) =>
        new($"The remote document redirected to \"{destination.Scheme}://{destination.Host}:{destination.Port}\", " +
            $"but {reason}. Refitter only follows same-host redirects.");
}
