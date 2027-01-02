using System.Reflection;
using AwesomeAssertions;
using Refitter.Core;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests.Scenarios;

[TestClass]
public class ReadOnlyWriteOnlyRefitSerializationTests
{
    private const string ReflectionOnlySpec = """
        openapi: '3.0.1'
        info: { title: FormQuery, version: '1' }
        paths:
          /token:
            post:
              operationId: PostToken
              requestBody:
                required: true
                content:
                  application/x-www-form-urlencoded:
                    schema: { $ref: '#/components/schemas/Credentials' }
              responses: { '204': { description: ok } }
          /search:
            get:
              operationId: Search
              parameters:
                - name: filter
                  in: query
                  style: deepObject
                  explode: true
                  required: true
                  schema: { $ref: '#/components/schemas/Filter' }
              responses: { '204': { description: ok } }
        components:
          schemas:
            Credentials:
              type: object
              properties:
                client_secret: { type: string, writeOnly: true }
                grant_type: { type: string }
                id: { type: integer, readOnly: true }
            Filter:
              type: object
              properties:
                api_key: { type: string }
                status: { type: string }
                client_secret: { type: string, writeOnly: true }
                id: { type: integer, readOnly: true }
        """;

    private const string TextJsonSharedSpec = """
        openapi: '3.0.1'
        info: { title: FormTextJson, version: '1' }
        paths:
          /token:
            post:
              operationId: PostToken
              requestBody:
                required: true
                content:
                  application/x-www-form-urlencoded:
                    schema: { $ref: '#/components/schemas/Credentials' }
              responses: { '204': { description: ok } }
          /tokenText:
            post:
              operationId: PostTokenText
              requestBody:
                required: true
                content:
                  text/json:
                    schema: { $ref: '#/components/schemas/Credentials' }
              responses: { '204': { description: ok } }
        components:
          schemas:
            Credentials:
              type: object
              properties:
                client_secret: { type: string, writeOnly: true }
                grant_type: { type: string }
                id: { type: integer, readOnly: true }
        """;

    private const string SharedSpec = """
        openapi: '3.0.1'
        info: { title: FormJsonShared, version: '1' }
        paths:
          /token:
            post:
              operationId: PostToken
              requestBody:
                required: true
                content:
                  application/x-www-form-urlencoded:
                    schema: { $ref: '#/components/schemas/Credentials' }
              responses: { '204': { description: ok } }
          /credentials:
            post:
              operationId: PostCredentialsJson
              requestBody:
                required: true
                content:
                  application/json:
                    schema: { $ref: '#/components/schemas/Credentials' }
              responses: { '204': { description: ok } }
          /search:
            get:
              operationId: Search
              parameters:
                - name: filter
                  in: query
                  style: deepObject
                  explode: true
                  required: true
                  schema: { $ref: '#/components/schemas/Filter' }
              responses: { '204': { description: ok } }
          /searchJson:
            post:
              operationId: SearchJson
              requestBody:
                required: true
                content:
                  application/json:
                    schema: { $ref: '#/components/schemas/Filter' }
              responses: { '204': { description: ok } }
        components:
          schemas:
            Credentials:
              type: object
              properties:
                client_secret: { type: string, writeOnly: true }
                grant_type: { type: string }
                id: { type: integer, readOnly: true }
            Filter:
              type: object
              properties:
                api_key: { type: string }
                status: { type: string }
                client_secret: { type: string, writeOnly: true }
                id: { type: integer, readOnly: true }
        """;

    [TestMethod]
    [DataRow(RefitClient.Reflection)]
    [DataRow(RefitClient.Generated)]
    public async Task Form_Body_And_DeepObject_Query_Preserve_Directional_Wire_Names(RefitClient client)
    {
        var generatedCode = await GenerateCode(ReflectionOnlySpec);

        var formCall = await RefitRequestCapture.SendWithContentAsync(
            client,
            generatedCode,
            "IFormQuery",
            "PostToken",
            assembly => [Create(assembly, "Credentials", ("ClientSecret", "shh"), ("GrantType", "client"), ("Id", 5))]);
        var formBody = formCall.Body!;
        formBody.Should().Contain("client_secret=shh");
        formBody.Should().Contain("grant_type=client");
        formBody.Should().Contain("id=5");

        var queryRequest = await RefitRequestCapture.SendAsync(
            client,
            generatedCode,
            "IFormQuery",
            "Search",
            assembly => [Create(assembly, "Filter", ("ApiKey", "key"), ("Status", "ok"), ("ClientSecret", "sec"), ("Id", 3))]);
        var query = Uri.UnescapeDataString(queryRequest.RequestUri!.Query);
        query.Should().Contain("api_key=key");
        query.Should().Contain("status=ok");
        query.Should().Contain("client_secret=sec");
        query.Should().Contain("id=3");
    }

    [TestMethod]
    [DataRow(RefitClient.Reflection)]
    [DataRow(RefitClient.Generated)]
    public async Task Text_Json_Body_Keeps_Direction_When_Shared_With_Form_Body(RefitClient client)
    {
        var generatedCode = await GenerateCode(TextJsonSharedSpec);

        var formCall = await RefitRequestCapture.SendWithContentAsync(
            client,
            generatedCode,
            "IFormTextJson",
            "PostToken",
            assembly => [Create(assembly, "Credentials", ("ClientSecret", "shh"), ("GrantType", "client"), ("Id", 5))]);
        formCall.Body!.Should().Contain("client_secret=shh");
        formCall.Body!.Should().Contain("grant_type=client");

        var textCall = await RefitRequestCapture.SendWithContentAsync(
            client,
            generatedCode,
            "IFormTextJson",
            "PostTokenText",
            assembly => [Create(assembly, "Credentials", ("ClientSecret", "shh"), ("GrantType", "client"), ("Id", 5))]);
        textCall.Body!.Should().Contain("\"client_secret\":\"shh\"");
        textCall.Body!.Should().Contain("\"grant_type\":\"client\"");
        textCall.Body!.Should().NotContain("\"id\"");
    }

    [TestMethod]
    [DataRow(RefitClient.Reflection)]
    [DataRow(RefitClient.Generated)]
    public async Task Shared_Json_And_Reflection_Serialized_Types_Preserve_Both_Behaviors(RefitClient client)
    {
        var generatedCode = await GenerateCode(SharedSpec);

        var formCall = await RefitRequestCapture.SendWithContentAsync(
            client,
            generatedCode,
            "IFormJsonShared",
            "PostToken",
            assembly => [Create(assembly, "Credentials", ("ClientSecret", "shh"), ("GrantType", "client"), ("Id", 5))]);
        var formBody = formCall.Body!;
        formBody.Should().Contain("client_secret=shh");
        formBody.Should().Contain("grant_type=client");
        formBody.Should().Contain("id=5");

        var queryRequest = await RefitRequestCapture.SendAsync(
            client,
            generatedCode,
            "IFormJsonShared",
            "Search",
            assembly => [Create(assembly, "Filter", ("ApiKey", "key"), ("Status", "ok"), ("ClientSecret", "sec"), ("Id", 3))]);
        var query = Uri.UnescapeDataString(queryRequest.RequestUri!.Query);
        query.Should().Contain("api_key=key");
        query.Should().Contain("status=ok");
        query.Should().Contain("client_secret=sec");
        query.Should().NotContain("id=3");

        var credentialsJsonCall = await RefitRequestCapture.SendWithContentAsync(
            client,
            generatedCode,
            "IFormJsonShared",
            "PostCredentialsJson",
            assembly => [Create(assembly, "Credentials", ("ClientSecret", "shh"), ("GrantType", "client"), ("Id", 5))]);
        var credentialsJson = credentialsJsonCall.Body!;
        credentialsJson.Should().Contain("\"client_secret\":\"shh\"");
        credentialsJson.Should().Contain("\"grant_type\":\"client\"");
        credentialsJson.Should().NotContain("\"id\"");

        var filterJsonCall = await RefitRequestCapture.SendWithContentAsync(
            client,
            generatedCode,
            "IFormJsonShared",
            "SearchJson",
            assembly => [Create(assembly, "Filter", ("ApiKey", "key"), ("Status", "ok"), ("ClientSecret", "sec"), ("Id", 3))]);
        var filterJson = filterJsonCall.Body!;
        filterJson.Should().Contain("\"api_key\":\"key\"");
        filterJson.Should().Contain("\"status\":\"ok\"");
        filterJson.Should().Contain("\"client_secret\":\"sec\"");
        filterJson.Should().NotContain("\"id\"");
    }

    private static object Create(
        Assembly assembly,
        string typeName,
        params (string Name, object? Value)[] properties)
    {
        var type = assembly.GetTypes().SingleOrDefault(candidate => candidate.Name == typeName)
                   ?? throw new InvalidOperationException($"Missing type {typeName}");
        var instance = Activator.CreateInstance(type)!;
        foreach (var (name, value) in properties)
        {
            var property = type.GetProperty(name) ?? throw new InvalidOperationException($"Missing property {name}");
            property.SetValue(instance, value);
        }

        return instance;
    }

    private static async Task<string> GenerateCode(string spec)
    {
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerFile(spec);
        var settings = new RefitGeneratorSettings
        {
            OpenApiPath = swaggerFile,
            CodeGeneratorSettings = new CodeGeneratorSettings { JsonLibraryVersion = 8.0m }
        };
        var generator = await RefitGenerator.CreateAsync(settings);
        return generator.Generate();
    }
}
