using AwesomeAssertions;
using Refitter.Core;
using Refitter.Tests.Build;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests.Scenarios;

/// <summary>
/// Required readOnly and writeOnly properties on a schema used for both request and response.
/// </summary>
[TestClass]
public class ReadOnlyWriteOnlyPropertyTests
{
    private const string OpenApiSpec = """
        openapi: 3.0.1
        info: { title: RW, version: v1 }
        paths:
          /u:
            post:
              operationId: CreateUser
              requestBody:
                required: true
                content:
                  application/json:
                    schema: { $ref: '#/components/schemas/User' }
              responses:
                '201':
                  description: Created
                  content:
                    application/json:
                      schema: { $ref: '#/components/schemas/User' }
        components:
          schemas:
            User:
              type: object
              required: [id, password]
              properties:
                id: { type: string, format: uuid, readOnly: true }
                password: { type: string, writeOnly: true }
                name: { type: string }
        """;

    private const string CollisionSpec = """
        openapi: 3.0.1
        info: { title: RW10, version: v1 }
        paths:
          /u:
            post:
              operationId: CreateUser
              requestBody:
                required: true
                content:
                  application/json:
                    schema: { $ref: '#/components/schemas/Child' }
              responses: { '204': { description: ok } }
        components:
          schemas:
            IdRefitterJson:
              type: object
              properties:
                id: { type: integer, readOnly: true }
            Base:
              type: object
              properties:
                id: { type: integer, readOnly: true }
            Child:
              allOf:
                - $ref: '#/components/schemas/Base'
                - type: object
                  properties:
                    id: { type: integer, readOnly: true }
                    idRefitterJson: { type: string }
        """;

    private const string SuffixCollisionSpec = """
        openapi: 3.0.1
        info: { title: RW11, version: v1 }
        paths:
          /u:
            post:
              operationId: CreateUser
              requestBody:
                required: true
                content:
                  application/json:
                    schema: { $ref: '#/components/schemas/Order' }
              responses: { '204': { description: ok } }
        components:
          schemas:
            Order:
              type: object
              properties:
                id: { type: integer, readOnly: true }
                secret: { type: string, writeOnly: true }
                idRef: { $ref: '#/components/schemas/Id' }
                secretRef: { $ref: '#/components/schemas/Secret' }
            Id:
              type: object
              properties:
                value: { type: string }
            Secret:
              type: object
              properties:
                value: { type: string }
        """;

    [TestMethod]
    public async Task Pre_10_Detects_Text_Json_Shared_With_Form_Body_As_Json_Used()
    {
        const string spec = """
            openapi: 3.0.1
            info: { title: RW13, version: v1 }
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
        var generatedCode = await GenerateCodeWithSpec(spec);

        generatedCode.Should().Contain("RefitterWriteOnlyJsonConverter<string>");
        generatedCode.Should().Contain("IdRefitterJson");
        generatedCode.Should().Contain("JsonIgnore");
        generatedCode.Should().NotContain("RefitterReadOnlyProperty");
        generatedCode.Should().NotContain("RefitterWriteOnlyProperty");
    }

    [TestMethod]
    public async Task Pre_10_Detects_Polymorphic_Json_Subtypes_Shared_With_DeepObject_Query()
    {
        const string spec = """
            openapi: 3.0.1
            info: { title: RW14, version: v1 }
            paths:
              /base:
                post:
                  operationId: PostBase
                  requestBody:
                    required: true
                    content:
                      application/json:
                        schema: { $ref: '#/components/schemas/Base' }
                  responses: { '204': { description: ok } }
              /mapped:
                get:
                  operationId: SearchMapped
                  parameters:
                    - name: filter
                      in: query
                      style: deepObject
                      explode: true
                      required: true
                      schema: { $ref: '#/components/schemas/ChildMapped' }
                  responses: { '204': { description: ok } }
              /allOf:
                get:
                  operationId: SearchAllOf
                  parameters:
                    - name: filter
                      in: query
                      style: deepObject
                      explode: true
                      required: true
                      schema: { $ref: '#/components/schemas/ChildAllOf' }
                  responses: { '204': { description: ok } }
            components:
              schemas:
                Base:
                  type: object
                  discriminator:
                    propertyName: kind
                    mapping:
                      mapped: '#/components/schemas/ChildMapped'
                  properties:
                    kind: { type: string }
                    id: { type: integer, readOnly: true }
                ChildMapped:
                  allOf:
                    - $ref: '#/components/schemas/Base'
                    - type: object
                      properties:
                        mappedOnly: { type: integer, readOnly: true }
                ChildAllOf:
                  allOf:
                    - $ref: '#/components/schemas/Base'
                    - type: object
                      properties:
                        allOfOnly: { type: integer, readOnly: true }
            """;
        var generatedCode = await GenerateCodeWithSpec(spec);

        generatedCode.Should().Contain("MappedOnlyRefitterJson");
        generatedCode.Should().Contain("AllOfOnlyRefitterJson");
        generatedCode.Should().Contain("IdRefitterJson");
        generatedCode.Should().NotContain("RefitterReadOnlyProperty");
    }

    [TestMethod]
    public async Task Pre_10_Reserves_Type_And_Descendant_Names_For_Shadow_Properties()
    {
        var generatedCode = await GenerateCodeWithSpec(CollisionSpec);

        generatedCode.Should().Contain("public class IdRefitterJson");
        generatedCode.Should().Contain("internal int IdRefitterJson2 { get => default!; set => this.Id = value; }");
        generatedCode.Should().NotContain("internal int IdRefitterJson { get => default!; set => this.Id = value; }");
        generatedCode.Should().Contain("public string IdRefitterJson { get; set; }");
        generatedCode.Should().Contain("internal new int IdRefitterJson2 { get => default!; set => this.Id = value; }");
    }

    [TestMethod]
    [TestCategory("Integration")]
    public async Task Pre_10_Shadow_Properties_Avoid_Type_And_Declared_Member_Collisions()
    {
        var generatedCode = await GenerateCodeWithSpec(CollisionSpec);

        BuildHelper.BuildCSharp(generatedCode).Should().BeTrue();
    }

    [TestMethod]
    public async Task Can_Generate_Code()
    {
        var generatedCode = await GenerateCode();
        generatedCode.Should().NotBeNullOrWhiteSpace();
    }

    [TestMethod]
    public async Task Uses_Same_Contract_For_Request_And_Response()
    {
        var generatedCode = await GenerateCode();
        generatedCode.Should().Contain("Task<User> CreateUser([Body] User body);");
        generatedCode.Should().Contain("public string Password { get; set; }");
    }

    [TestMethod]
    public async Task Marks_ReadOnly_Properties_As_Write_Ignored()
    {
        var generatedCode = await GenerateCode(
            settings => settings.CodeGeneratorSettings = new CodeGeneratorSettings { JsonLibraryVersion = 10.0m });

        generatedCode.Should().Contain(
            "[JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]");
    }

    [TestMethod]
    public async Task Marks_WriteOnly_Properties_As_Read_Ignored()
    {
        var generatedCode = await GenerateCode(
            settings => settings.CodeGeneratorSettings = new CodeGeneratorSettings { JsonLibraryVersion = 10.0m });

        generatedCode.Should().Contain(
            "[JsonIgnore(Condition = JsonIgnoreCondition.WhenReading)]");
    }

    [TestMethod]
    public async Task Uses_Shadow_Properties_Before_System_Text_Json_10()
    {
        var generatedCode = await GenerateCode();

        generatedCode.Should().NotContain("JsonIgnoreCondition.WhenWriting)");
        generatedCode.Should().NotContain("WhenReading");
        generatedCode.Should().NotContain("RefitterReadOnlyJsonConverter");
        generatedCode.Should().NotContain("default(T)");
        generatedCode.Should().Contain("RefitterWriteOnlyJsonConverter<string>");
        generatedCode.Should().Contain("JsonInclude");
        generatedCode.Should().Contain("JsonIgnoreCondition.WhenWritingDefault");
        generatedCode.Should().NotContain("RefitterReadOnlyProperty");
        generatedCode.Should().NotContain("RefitterWriteOnlyProperty");
    }

    [TestMethod]
    public async Task Pre_10_Preserves_Nullable_Value_Types_On_Directional_Converters()
    {
        const string spec = """
            openapi: 3.0.1
            info: { title: RW4, version: v1 }
            paths:
              /u:
                post:
                  operationId: CreateUser
                  requestBody:
                    required: true
                    content:
                      application/json:
                        schema: { $ref: '#/components/schemas/User' }
                  responses: { '204': { description: ok } }
            components:
              schemas:
                User:
                  type: object
                  properties:
                    count: { type: integer, nullable: true, readOnly: true }
                    pin: { type: integer, nullable: true, writeOnly: true }
                    enabled: { type: boolean, nullable: true, writeOnly: true }
                    created: { type: string, format: date-time, nullable: true, readOnly: true }
            """;
        var generatedCode = await GenerateCodeWithSpec(spec);

        generatedCode.Should().Contain("RefitterWriteOnlyJsonConverter<int?>");
        generatedCode.Should().Contain("RefitterWriteOnlyJsonConverter<bool?>");
        generatedCode.Should().Contain("internal int? CountRefitterJson");
        generatedCode.Should().Contain("internal System.DateTimeOffset? CreatedRefitterJson");
        generatedCode.Should().NotContain("RefitterReadOnlyJsonConverter<int>");
        generatedCode.Should().NotContain("RefitterReadOnlyJsonConverter<System.DateTimeOffset>");
    }

    [TestMethod]
    public async Task Pre_10_Does_Not_Emit_Unused_Converter_Classes()
    {
        const string readOnlySpec = """
            openapi: 3.0.1
            info: { title: RO, version: v1 }
            paths:
              /u:
                post:
                  operationId: CreateUser
                  requestBody:
                    required: true
                    content:
                      application/json:
                        schema: { $ref: '#/components/schemas/User' }
                  responses: { '204': { description: ok } }
            components:
              schemas:
                User:
                  type: object
                  properties:
                    id: { type: string, readOnly: true }
                    day: { type: string, format: date, readOnly: true }
            """;
        var readOnlyCode = await GenerateCodeWithSpec(readOnlySpec);

        readOnlyCode.Should().Contain("JsonInclude");
        readOnlyCode.Should().NotContain("RefitterReadOnlyJsonConverter");
        readOnlyCode.Should().NotContain("RefitterWriteOnlyJsonConverter");
        readOnlyCode.Should().NotContain("RefitterWriteOnlyDateFormatConverter");
    }

    [TestMethod]
    public async Task Pre_10_Emits_Only_The_Referenced_WriteOnly_Converters()
    {
        const string writeOnlySpec = """
            openapi: 3.0.1
            info: { title: WO, version: v1 }
            paths:
              /u:
                post:
                  operationId: CreateUser
                  requestBody:
                    required: true
                    content:
                      application/json:
                        schema: { $ref: '#/components/schemas/User' }
                  responses: { '204': { description: ok } }
            components:
              schemas:
                User:
                  type: object
                  properties:
                    password: { type: string, writeOnly: true }
                    day: { type: string, format: date, writeOnly: true }
            """;
        var writeOnlyCode = await GenerateCodeWithSpec(writeOnlySpec);

        writeOnlyCode.Should().Contain("RefitterWriteOnlyJsonConverter<string>");
        writeOnlyCode.Should().Contain("RefitterWriteOnlyDateFormatConverter");
        writeOnlyCode.Should().NotContain("RefitterReadOnlyJsonConverter");
        writeOnlyCode.Should().Contain("internal string PasswordRefitterJson { get => this.Password; set { } }");
        writeOnlyCode.Should().Contain("internal System.DateTimeOffset DayRefitterJson { get => this.Day; set { } }");
    }

    [TestMethod]
    public async Task Pre_10_Date_Only_WriteOnly_Does_Not_Emit_Generic_Converter()
    {
        const string spec = """
            openapi: 3.0.1
            info: { title: WOD, version: v1 }
            paths:
              /u:
                post:
                  operationId: CreateUser
                  requestBody:
                    required: true
                    content:
                      application/json:
                        schema: { $ref: '#/components/schemas/User' }
                  responses: { '204': { description: ok } }
            components:
              schemas:
                User:
                  type: object
                  properties:
                    day: { type: string, format: date, writeOnly: true }
            """;
        var generatedCode = await GenerateCodeWithSpec(spec);

        generatedCode.Should().Contain("RefitterWriteOnlyDateFormatConverter");
        generatedCode.Should().NotContain("RefitterWriteOnlyJsonConverter<");
        generatedCode.Should().NotContain("RefitterReadOnlyJsonConverter");
    }

    [TestMethod]
    public async Task Pre_10_Handles_Immutable_Records_With_Shadow_Properties()
    {
        var generatedCode = await GenerateCode(settings => settings.ImmutableRecords = true);

        generatedCode.Should().Contain("internal System.Guid IdRefitterJson { get => default!; init => this.Id = value; }");
        generatedCode.Should().Contain("internal string PasswordRefitterJson { get => this.Password; set { } }");
        generatedCode.Should().Contain("JsonConstructor");
        generatedCode.Should().Contain("internal User()");
        generatedCode.Should().Contain(": this(default(System.Guid)!");
        generatedCode.Should().NotContain(": this(default!");
    }

    [TestMethod]
    [TestCategory("Integration")]
    public async Task Pre_10_Immutable_Single_Property_Records_Compile_With_Typed_Defaults()
    {
        const string spec = """
            openapi: 3.0.1
            info: { title: RW12, version: v1 }
            paths:
              /single:
                post:
                  operationId: CreateSingle
                  requestBody:
                    required: true
                    content:
                      application/json:
                        schema: { $ref: '#/components/schemas/SingleInt' }
                  responses: { '204': { description: ok } }
            components:
              schemas:
                SingleInt:
                  type: object
                  required: [id]
                  properties:
                    id: { type: integer, readOnly: true }
                SingleString:
                  type: object
                  required: [secret]
                  properties:
                    secret: { type: string, readOnly: true }
            """;
        var generatedCode = await GenerateCodeWithSpec(
            spec,
            settings => settings.ImmutableRecords = true);

        generatedCode.Should().Contain("internal SingleInt()");
        generatedCode.Should().Contain(": this(default(int)!)");
        generatedCode.Should().Contain("internal SingleString()");
        generatedCode.Should().Contain(": this(default(string)!)");
        generatedCode.Should().NotContain(": this(default!)");
        BuildHelper.BuildCSharp(generatedCode).Should().BeTrue();
    }

    [TestMethod]
    public async Task Pre_10_Contract_Suffix_Preserves_Shadow_Member_Accesses()
    {
        var generatedCode = await GenerateCodeWithSpec(
            SuffixCollisionSpec,
            settings => settings.ContractTypeSuffix = "Dto");

        generatedCode.Should().Contain("public class OrderDto");
        generatedCode.Should().Contain("public class IdDto");
        generatedCode.Should().Contain("public class SecretDto");
        generatedCode.Should().Contain("set => this.Id = value;");
        generatedCode.Should().Contain("get => this.Secret;");
        generatedCode.Should().NotContain("this.IdDto");
        generatedCode.Should().NotContain("this.SecretDto");
    }

    [TestMethod]
    [TestCategory("Integration")]
    public async Task Pre_10_Contract_Suffix_Preserves_Shadow_Member_Accesses_Compiles()
    {
        var generatedCode = await GenerateCodeWithSpec(
            SuffixCollisionSpec,
            settings => settings.ContractTypeSuffix = "Dto");

        BuildHelper.BuildCSharp(generatedCode).Should().BeTrue();
    }

    [TestMethod]
    public async Task Pre_10_Combined_ReadOnly_And_WriteOnly_Uses_Unconditional_Ignore()
    {
        const string spec = """
            openapi: 3.0.1
            info: { title: RW9, version: v1 }
            paths:
              /u:
                post:
                  operationId: CreateUser
                  requestBody:
                    required: true
                    content:
                      application/json:
                        schema: { $ref: '#/components/schemas/User' }
                  responses: { '204': { description: ok } }
            components:
              schemas:
                User:
                  type: object
                  properties:
                    secret: { type: string, readOnly: true, writeOnly: true }
            """;
        var generatedCode = await GenerateCodeWithSpec(spec);

        generatedCode.Should().Contain("JsonIgnore]");
        generatedCode.Should().NotContain("RefitterIgnoreProperty");
        generatedCode.Should().NotContain("SecretRefitterJson");
    }

    [TestMethod]
    public async Task Pre_10_Qualifies_Target_Property_Named_Value()
    {
        const string spec = """
            openapi: 3.0.1
            info: { title: RW6, version: v1 }
            paths:
              /u:
                post:
                  operationId: CreateUser
                  requestBody:
                    required: true
                    content:
                      application/json:
                        schema: { $ref: '#/components/schemas/User' }
                  responses: { '204': { description: ok } }
            components:
              schemas:
                User:
                  type: object
                  properties:
                    value: { type: integer, readOnly: true }
            """;
        var generatedCode = await GenerateCodeWithSpec(
            spec,
            settings => settings.PropertyNamingPolicy = PropertyNamingPolicy.PreserveOriginal);

        generatedCode.Should().Contain("internal int valueRefitterJson { get => default!; set => this.value = value; }");
        generatedCode.Should().NotContain("set => value = value;");
    }

    [TestMethod]
    public async Task Pre_10_Makes_ReadOnly_Immutable_Collections_Writable_Through_Shadow_Setter()
    {
        const string spec = """
            openapi: 3.0.1
            info: { title: RW7, version: v1 }
            paths:
              /u:
                post:
                  operationId: CreateUser
                  requestBody:
                    required: true
                    content:
                      application/json:
                        schema: { $ref: '#/components/schemas/User' }
                  responses: { '204': { description: ok } }
            components:
              schemas:
                User:
                  type: object
                  properties:
                    items:
                      type: array
                      readOnly: true
                      items: { type: string }
                    map:
                      type: object
                      additionalProperties: { type: string }
                      readOnly: true
                    writeItems:
                      type: array
                      writeOnly: true
                      items: { type: string }
            """;
        var generatedCode = await GenerateCodeWithSpec(
            spec,
            settings =>
            {
                settings.CodeGeneratorSettings ??= new CodeGeneratorSettings();
                settings.CodeGeneratorSettings.GenerateImmutableArrayProperties = true;
                settings.CodeGeneratorSettings.GenerateImmutableDictionaryProperties = true;
            });

        generatedCode.Should().Contain("ICollection<string> Items { get; private set; }");
        generatedCode.Should().Contain("IDictionary<string, string> Map { get; private set; }");
        generatedCode.Should().Contain(
            "internal ICollection<string> ItemsRefitterJson { get => default!; set => this.Items = value; }");
        generatedCode.Should().Contain(
            "internal IDictionary<string, string> MapRefitterJson { get => default!; set => this.Map = value; }");
        generatedCode.Should().Contain("ICollection<string> WriteItems { get; }");
        generatedCode.Should().Contain(
            "internal ICollection<string> WriteItemsRefitterJson { get => this.WriteItems; set { } }");
    }

    [TestMethod]
    public async Task Pre_10_Reuses_Base_Shadow_Names_In_Restated_Derived_Properties()
    {
        const string spec = """
            openapi: 3.0.1
            info: { title: RW8, version: v1 }
            paths:
              /u:
                post:
                  operationId: CreateUser
                  requestBody:
                    required: true
                    content:
                      application/json:
                        schema: { $ref: '#/components/schemas/Child' }
                  responses: { '204': { description: ok } }
            components:
              schemas:
                Base:
                  type: object
                  properties:
                    id: { type: integer, readOnly: true }
                    secret: { type: string, writeOnly: true }
                    name: { type: string }
                Child:
                  allOf:
                    - $ref: '#/components/schemas/Base'
                    - type: object
                      properties:
                        id: { type: integer, readOnly: true }
                ChildNormal:
                  allOf:
                    - $ref: '#/components/schemas/Base'
                    - type: object
                      properties:
                        id: { type: integer }
                        secret: { type: string }
            """;
        var generatedCode = await GenerateCodeWithSpec(spec);

        generatedCode.Should().NotContain("IdRefitterJson2");
        generatedCode.Should().Contain(
            "internal new int IdRefitterJson { get => default!; set => this.Id = value; }");
        generatedCode.Should().Contain(
            "internal new int IdRefitterJson { get => this.Id; set => this.Id = value; }");
        generatedCode.Should().Contain(
            "internal new string SecretRefitterJson { get => this.Secret; set => this.Secret = value; }");
    }

    [TestMethod]
    public async Task Pre_10_DateFormat_Converter_Matches_Contract_Type_Suffix()
    {
        const string spec = """
            openapi: 3.0.1
            info: { title: RW5, version: v1 }
            paths:
              /u:
                post:
                  operationId: CreateUser
                  requestBody:
                    required: true
                    content:
                      application/json:
                        schema: { $ref: '#/components/schemas/User' }
                  responses: { '204': { description: ok } }
            components:
              schemas:
                User:
                  type: object
                  properties:
                    day: { type: string, format: date, writeOnly: true }
            """;
        var generatedCode = await GenerateCodeWithSpec(
            spec,
            settings => settings.ContractTypeSuffix = "Dto");

        generatedCode.Should().Contain("class RefitterWriteOnlyDateFormatConverter : DateFormatConverterDto");
        generatedCode.Should().Contain("RefitterWriteOnlyDateFormatConverter");
    }

    [TestMethod]
    public async Task Preserves_Direction_Flags_Through_Primitive_AllOf()
    {
        const string spec = """
            openapi: 3.0.1
            info: { title: RW2, version: v1 }
            paths:
              /u:
                post:
                  operationId: CreateUser
                  requestBody:
                    required: true
                    content:
                      application/json:
                        schema: { $ref: '#/components/schemas/User' }
                  responses: { '204': { description: ok } }
            components:
              schemas:
                User:
                  type: object
                  properties:
                    password:
                      allOf:
                        - { type: string, writeOnly: true }
            """;
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerFile(spec);
        var settings = new RefitGeneratorSettings
        {
            OpenApiPath = swaggerFile,
            CodeGeneratorSettings = new CodeGeneratorSettings { JsonLibraryVersion = 10.0m }
        };
        var generator = await RefitGenerator.CreateAsync(settings);

        var generatedCode = generator.Generate();

        generatedCode.Should().Contain("[JsonIgnore(Condition = JsonIgnoreCondition.WhenReading)]");
    }

    [TestMethod]
    public async Task Combined_ReadOnly_And_WriteOnly_Emits_A_Single_Unconditional_Ignore()
    {
        const string spec = """
            openapi: 3.0.1
            info: { title: RW3, version: v1 }
            paths:
              /u:
                post:
                  operationId: CreateUser
                  requestBody:
                    required: true
                    content:
                      application/json:
                        schema: { $ref: '#/components/schemas/User' }
                  responses: { '204': { description: ok } }
            components:
              schemas:
                User:
                  type: object
                  properties:
                    secret: { type: string, readOnly: true, writeOnly: true }
            """;
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerFile(spec);
        var settings = new RefitGeneratorSettings
        {
            OpenApiPath = swaggerFile,
            CodeGeneratorSettings = new CodeGeneratorSettings { JsonLibraryVersion = 10.0m }
        };
        var generator = await RefitGenerator.CreateAsync(settings);

        var generatedCode = generator.Generate();

        generatedCode.Should().Contain("[JsonIgnore]");
        generatedCode.Should().NotContain("WhenWriting");
        generatedCode.Should().NotContain("WhenReading");
    }

    [TestMethod]
    [TestCategory("Integration")]
    public async Task Can_Build_Generated_Code()
    {
        var generatedCode = await GenerateCode();
        BuildHelper.BuildCSharp(generatedCode).Should().BeTrue();
    }

    [TestMethod]
    [TestCategory("Integration")]
    public async Task Can_Build_Generated_Code_With_Immutable_Records()
    {
        var generatedCode = await GenerateCode(settings => settings.ImmutableRecords = true);
        BuildHelper.BuildCSharp(generatedCode).Should().BeTrue();
    }

    private static Task<string> GenerateCode(Action<RefitGeneratorSettings>? configure = null) =>
        GenerateCodeWithSpec(OpenApiSpec, configure);

    private static async Task<string> GenerateCodeWithSpec(
        string spec,
        Action<RefitGeneratorSettings>? configure = null)
    {
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerFile(spec);
        var settings = new RefitGeneratorSettings { OpenApiPath = swaggerFile };
        configure?.Invoke(settings);

        var sut = await RefitGenerator.CreateAsync(settings);
        return sut.Generate();
    }
}
