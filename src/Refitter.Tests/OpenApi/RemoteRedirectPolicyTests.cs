using System.Net;
using AwesomeAssertions;
using Refitter.Core;

namespace Refitter.Tests.OpenApi;

[TestClass]
public class RemoteRedirectPolicyTests
{
    [TestMethod]
    [DataRow("127.0.0.1")]
    [DataRow("127.10.0.1")]
    [DataRow("10.1.2.3")]
    [DataRow("172.16.0.1")]
    [DataRow("172.31.255.254")]
    [DataRow("192.168.1.1")]
    [DataRow("169.254.169.254")]
    [DataRow("100.64.0.1")]
    [DataRow("0.0.0.0")]
    [DataRow("224.0.0.1")]
    [DataRow("225.1.2.3")]
    [DataRow("239.255.255.255")]
    [DataRow("255.255.255.255")]
    [DataRow("::1")]
    [DataRow("fe80::1")]
    [DataRow("fd00::1")]
    [DataRow("::ffff:127.0.0.1")]
    public void Restricted_Addresses_Are_Recognized(string address) =>
        RemoteRedirectPolicy.IsRestricted(IPAddress.Parse(address)).Should().BeTrue();

    [TestMethod]
    [DataRow("8.8.8.8")]
    [DataRow("1.1.1.1")]
    [DataRow("172.32.0.1")]
    [DataRow("2606:4700:4700::1111")]
    public void Public_Addresses_Are_Not_Restricted(string address) =>
        RemoteRedirectPolicy.IsRestricted(IPAddress.Parse(address)).Should().BeFalse();

    [TestMethod]
    public void Same_Origin_Is_Recognized()
    {
        RemoteRedirectPolicy.IsSameOrigin(
            new Uri("https://example.com/openapi"),
            new Uri("https://example.com/spec.json")).Should().BeTrue();
        RemoteRedirectPolicy.IsSameOrigin(
            new Uri("https://example.com/openapi"),
            new Uri("https://example.com:443/spec.json")).Should().BeTrue();
    }

    [TestMethod]
    public void Different_Origins_Are_Not_Confused()
    {
        RemoteRedirectPolicy.IsSameOrigin(
            new Uri("http://example.com/openapi"),
            new Uri("http://example.com:8080/spec.json")).Should().BeFalse();
        RemoteRedirectPolicy.IsSameOrigin(
            new Uri("https://example.com/openapi"),
            new Uri("http://example.com/spec.json")).Should().BeFalse();
        RemoteRedirectPolicy.IsSameOrigin(
            new Uri("https://example.com/openapi"),
            new Uri("https://other.example.com/spec.json")).Should().BeFalse();
    }

    [TestMethod]
    public async Task Rejects_A_Cross_Origin_Redirect_Before_Dns_Resolution()
    {
        var act = () => RemoteRedirectPolicy.EnsureAllowedAsync(
            new Uri("https://example.com/openapi"),
            new Uri("https://attacker.example/spec.json"));

        await act.Should().ThrowAsync<ReferenceResolutionException>()
            .WithMessage("*change host*");
    }

    [TestMethod]
    public async Task Follows_A_Same_Origin_Redirect_From_The_Policy()
    {
        var act = () => RemoteRedirectPolicy.EnsureAllowedAsync(
            new Uri("https://example.com/openapi"),
            new Uri("https://example.com/spec.json"));

        await act.Should().NotThrowAsync();
    }

    [TestMethod]
    public async Task Follows_A_Same_Host_Http_To_Https_Redirect()
    {
        var act = () => RemoteRedirectPolicy.EnsureAllowedAsync(
            new Uri("http://8.8.8.8/openapi"),
            new Uri("https://8.8.8.8:443/spec.json"));

        await act.Should().NotThrowAsync();
    }

    [TestMethod]
    public async Task Rejects_A_Loopback_Https_Upgrade()
    {
        var act = () => RemoteRedirectPolicy.EnsureAllowedAsync(
            new Uri("http://127.0.0.1/openapi"),
            new Uri("https://127.0.0.1/admin"));

        await act.Should().ThrowAsync<ReferenceResolutionException>()
            .WithMessage("*loopback*");
    }

    [TestMethod]
    public async Task Rejects_A_Nonstandard_Scheme_Or_Port_Change()
    {
        var act = () => RemoteRedirectPolicy.EnsureAllowedAsync(
            new Uri("http://example.com:8080/openapi"),
            new Uri("https://example.com:8443/spec.json"));

        await act.Should().ThrowAsync<ReferenceResolutionException>()
            .WithMessage("*change host, port, or scheme*");
    }

    [TestMethod]
    public async Task Rejects_A_Hostname_Https_Upgrade_Without_Address_Pinning()
    {
        var act = () => RemoteRedirectPolicy.EnsureAllowedAsync(
            new Uri("http://example.com/openapi"),
            new Uri("https://example.com/spec.json"));

        await act.Should().ThrowAsync<ReferenceResolutionException>()
            .WithMessage("*change host, port, or scheme*");
    }
}
