using AwesomeAssertions;
using Refitter.Core;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests.OpenApi;

/// <summary>
/// Regression coverage for GHSA-wcqh-jmvh-c5jq: a blocked reference must not echo credential-bearing query
/// parameters of the root document URL.
/// </summary>
[TestClass]
[DoNotParallelize]
public class QueryCredentialRedactionTests
{
    private const string Canary = "QueryCredentialCanary";

    private const string Spec =
        """
        {
          "openapi": "3.0.3",
          "info": { "title": "QueryCredentialProbe", "version": "1.0" },
          "paths": {
            "/probe": {
              "get": {
                "responses": {
                  "200": {
                    "description": "ok",
                    "content": {
                      "application/json": {
                        "schema": { "$ref": "http://127.0.0.1:1/blocked.json#/components/schemas/Payload" }
                      }
                    }
                  }
                }
              }
            }
          }
        }
        """;

    [TestMethod]
    [DataRow("X-Amz-Signature")]
    [DataRow("sig")]
    [DataRow("signature")]
    [DataRow("api_key")]
    [DataRow("api-key")]
    [DataRow("apikey")]
    [DataRow("access_token")]
    [DataRow("token")]
    [DataRow("password")]
    [DataRow("client_secret")]
    [DataRow("X-Amz-Credential")]
    public void Redacts_Credential_Query_Parameters(string name)
    {
        var text = $"Remote '$ref' in \"https://example.com/openapi.json?{name}={Canary}\" was blocked.";

        var redacted = UriCredentialRedactor.Redact(text);

        redacted.Should().NotContain(Canary);
        redacted.Should().Contain(name);
    }

    [TestMethod]
    public void Keeps_Non_Sensitive_Query_Parameters()
    {
        var text = "https://example.com/openapi.json?api-version=1.0&page=2";

        UriCredentialRedactor.Redact(text).Should().BeSameAs(text);
    }

    [TestMethod]
    public void Redacts_Only_The_Credential_Parameter()
    {
        var text = "https://example.com/openapi.json?api-version=1.0&X-Amz-Signature=" + Canary + "&page=2";

        var redacted = UriCredentialRedactor.Redact(text);

        redacted.Should().Contain("api-version=1.0").And.Contain("page=2");
        redacted.Should().NotContain(Canary);
    }

    [TestMethod]
    public void Redacts_User_Info_And_Query_Credentials_Together()
    {
        var text = "https://user:PassCanary@example.com/openapi.json?X-Amz-Signature=" + Canary;

        var redacted = UriCredentialRedactor.Redact(text);

        redacted.Should().NotContain("PassCanary").And.NotContain(Canary);
        redacted.Should().Contain("***@example.com");
    }

    [TestMethod]
    public async Task Blocked_Reference_Error_Does_Not_Contain_Root_Query_Credentials()
    {
        await using var server = new LocalHttpServer(Spec);
        var url = server.Url + "?X-Amz-Signature=" + Canary;

        Func<Task> act = () => OpenApiDocumentFactory.CreateAsync(url, allowRemoteReferences: false);

        var exception = (await act.Should().ThrowAsync<ReferenceResolutionException>()).Which;
        exception.Message.Should().Contain("was blocked");
        exception.ToString().Should().NotContain(Canary);
    }
}
