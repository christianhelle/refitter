using AwesomeAssertions;
using Refitter.Core;

namespace Refitter.Tests;

[TestClass]
public class UriCredentialRedactorTests
{
    [TestMethod]
    [DataRow("http://user:secret@host/spec.json", "http://***@host/spec.json")]
    [DataRow("https://token@host:8443/spec.json", "https://***@host:8443/spec.json")]
    [DataRow("in \"http://user:p@ss@host/a.json\" was", "in \"http://***@host/a.json\" was")]
    [DataRow("'https://a:b@x/1' and 'http://c:d@y/2'", "'https://***@x/1' and 'http://***@y/2'")]
    [DataRow("HTTP://User:Secret@Host", "HTTP://***@Host")]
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
    public void Redact_Returns_Text_Without_User_Info_Unchanged(string text)
    {
        UriCredentialRedactor.Redact(text).Should().BeSameAs(text);
    }
}
