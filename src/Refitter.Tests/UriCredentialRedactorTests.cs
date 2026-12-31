using System.Text.RegularExpressions;
using AwesomeAssertions;
using Refitter.Core;

namespace Refitter.Tests;

[TestClass]
public class UriCredentialRedactorTests
{
    [TestMethod]
    [DataRow("http://user:secret@host/spec.json", "http://***@host/spec.json")]
    [DataRow("http://probe with-space:marker@127.0.0.1:8080/openapi.json", "http://***@127.0.0.1:8080/openapi.json")]
    [DataRow("http://probe\twith-space:marker@127.0.0.1:8080/openapi.json", "http://***@127.0.0.1:8080/openapi.json")]
    [DataRow("https://token@host:8443/spec.json", "https://***@host:8443/spec.json")]
    [DataRow("in \"http://user:p@ss@host/a.json\" was", "in \"http://***@host/a.json\" was")]
    [DataRow("'https://a:b@x/1' and 'http://c:d@y/2'", "'https://***@x/1' and 'http://***@y/2'")]
    [DataRow("HTTP://User:Secret@Host", "HTTP://***@Host")]
    [DataRow("http://user:it's@host/openapi", "http://***@host/openapi")]
    [DataRow("from 'http://user:it's@host/openapi': failed", "from 'http://***@host/openapi': failed")]
    [DataRow("'http://user:secret@host'", "'http://***@host'")]
    [DataRow("_http://u:p@h/x", "_http://***@h/x")]
    [DataRow(@"{""openApiPath"":""http:\/\/user:secret@host\/openapi""}", @"{""openApiPath"":""http:\/\/***@host\/openapi""}")]
    public void Redact_Removes_User_Info(string text, string expected)
    {
        UriCredentialRedactor.Redact(text).Should().Be(expected);
    }

    [TestMethod]
    [DataRow("http://host/spec.json")]
    [DataRow("http://host/path/user@example.com")]
    [DataRow("http://host/spec.json?mail=a@b.c")]
    [DataRow("contact user@example.com")]
    [DataRow("/local/path/spec.json")]
    [DataRow("Failed for http://localhost:5000 contact admin@example.com")]
    [DataRow(@"{""openApiPath"":""http:\/\/host\/path\/user@example.com""}")]
    public void Redact_Returns_Text_Without_User_Info_Unchanged(string text)
    {
        UriCredentialRedactor.Redact(text).Should().BeSameAs(text);
    }

    [TestMethod]
    public void Redact_Withholds_Text_When_Matching_Times_Out()
    {
        var text = string.Concat(Enumerable.Repeat("http://" + new string('a', 64), 50_000));
        var slow = new Regex(UriCredentialRedactor.Pattern, RegexOptions.CultureInvariant, TimeSpan.FromTicks(1));

        UriCredentialRedactor.Redact(text, slow).Should().Be(UriCredentialRedactor.TimedOutMessage);
    }
}
