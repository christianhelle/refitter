using AwesomeAssertions;
using Refitter.Core;
using Refitter.Tests.Build;
using Refitter.Tests.TestUtilities;

namespace Refitter.Tests.Scenarios;

/// <summary>
/// With UseMultipartFormObject the non-file fields of a multipart body are wrapped in a
/// [FormObject] model, so Refit writes each as a plain text part instead of a JSON part (#1346).
/// </summary>
[TestClass]
public class MultipartFormObjectTests
{
    private const string SwaggerSpec = """
        swagger: '2.0'
        info: { title: MultipartFormObjectSwagger, version: v1 }
        paths:
          /pets/{petId}/image:
            post:
              operationId: UploadImage
              consumes: [multipart/form-data]
              parameters:
                - { name: petId, in: path, required: true, type: integer, format: int64 }
                - { name: caption, in: formData, required: true, type: string }
                - { name: category, in: formData, type: string, enum: [CAT, DOG] }
                - { name: image, in: formData, type: file }
              responses: { '204': { description: ok } }
        """;

    private const string ContractNameClashSpec = """
        openapi: 3.0.1
        info: { title: MultipartFormObjectClash, version: v1 }
        paths:
          /api/v1/uploads:
            post:
              operationId: Upload
              requestBody:
                content:
                  multipart/form-data:
                    schema:
                      type: object
                      properties:
                        caption: { type: string }
                        file: { type: string, format: binary }
              responses:
                '200':
                  description: ok
                  content:
                    application/json:
                      schema: { $ref: '#/components/schemas/UploadFormData' }
        components:
          schemas:
            UploadFormData:
              type: object
              properties:
                id: { type: string }
        """;

    private const string OpenApiSpec = """
        openapi: 3.0.1
        info: { title: MultipartFormObject, version: v1 }
        paths:
          /api/v1/messages:
            post:
              operationId: SendMessage
              requestBody:
                content:
                  multipart/form-data:
                    schema:
                      type: object
                      required: [message]
                      properties:
                        message: { type: string, description: The text of the message }
                        messageType: { $ref: '#/components/schemas/MessageType' }
                        attachments: { type: array, items: { type: string, format: binary } }
              responses: { '204': { description: ok } }
          /api/v1/files:
            post:
              operationId: UploadFile
              requestBody:
                content:
                  multipart/form-data:
                    schema:
                      type: object
                      properties:
                        file: { type: string, format: binary }
              responses: { '204': { description: ok } }
          /api/v1/notes:
            post:
              operationId: CreateNote
              requestBody:
                content:
                  multipart/form-data:
                    schema:
                      type: object
                      required: [title, body]
                      properties:
                        title: { type: string }
                        body: { type: string }
                        tags: { type: array, items: { type: string } }
                        kind: { $ref: '#/components/schemas/StreamPartKind' }
                        clone: { type: string }
                        attachment: { type: string, format: binary }
              responses: { '204': { description: ok } }
          /api/v1/uploads:
            post:
              operationId: Upload
              requestBody:
                content:
                  multipart/form-data:
                    schema:
                      type: object
                      properties:
                        uploadFormData: { type: string }
                        file: { type: string, format: binary }
              responses: { '204': { description: ok } }
          /api/v1/profiles:
            post:
              operationId: UpdateProfile
              requestBody:
                content:
                  multipart/form-data:
                    schema:
                      type: object
                      properties:
                        name: { type: string }
                        address: { $ref: '#/components/schemas/Address' }
                        previousAddresses: { type: array, items: { $ref: '#/components/schemas/Address' } }
                        photo: { type: string, format: binary }
              responses: { '204': { description: ok } }
        components:
          schemas:
            Address:
              type: object
              properties:
                city: { type: string }
            MessageType:
              type: string
              enum: [CHAT, SYSTEM]
            StreamPartKind:
              type: string
              enum: [NOTE, MEMO]
        """;

    [TestMethod]
    public async Task Wraps_Non_File_Fields_In_FormObject_Parameter()
    {
        var generatedCode = await GenerateCode();
        generatedCode.Should().Contain("Task SendMessage([FormObject] SendMessageFormData formData, IEnumerable<StreamPart> attachments);");
    }

    [TestMethod]
    public async Task Generates_FormObject_Type_With_Aliased_Properties()
    {
        var generatedCode = await GenerateCode();
        generatedCode.Should().Contain("public sealed class SendMessageFormData");
        generatedCode.Should().Contain("[AliasAs(\"messageType\")]");
        generatedCode.Should().Contain("public MessageType? MessageType { get; set; }");
    }

    [TestMethod]
    public async Task Initializes_Required_Fields_Through_Constructor()
    {
        var generatedCode = await GenerateCode();
        generatedCode.Should().Contain("public SendMessageFormData(string message)");
        generatedCode.Should().Contain("this.Message = message;");
    }

    [TestMethod]
    public async Task Injects_Every_Required_Field_Through_Constructor()
    {
        var generatedCode = await GenerateCode();
        generatedCode.Should().Contain("public CreateNoteFormData(string title, string body)");
    }

    [TestMethod]
    public async Task Keeps_Fields_Whose_Type_Name_Contains_StreamPart_In_FormObject()
    {
        var generatedCode = await GenerateCode();
        generatedCode.Should().Contain("Task CreateNote([FormObject] CreateNoteFormData formData, StreamPart attachment);");
        generatedCode.Should().Contain("public StreamPartKind? Kind { get; set; }");
    }

    [TestMethod]
    public async Task Keeps_Nullable_File_Fields_Separate_With_Optional_Parameters()
    {
        var generatedCode = await GenerateCode(configure: settings => settings.OptionalParameters = true);
        generatedCode.Should().Contain("[FormObject] SendMessageFormData formData");
        generatedCode.Should().Contain("IEnumerable<StreamPart>? attachments");
        generatedCode.Should().NotContain("StreamPart? Attachments");
    }

    [TestMethod]
    public async Task Keeps_FormObject_Properties_Public_For_Internal_Types()
    {
        // Refit only reads the public properties of a [FormObject]
        var generatedCode = await GenerateCode(configure: settings => settings.TypeAccessibility = TypeAccessibility.Internal);
        generatedCode.Should().Contain("internal sealed class SendMessageFormData");
        generatedCode.Should().Contain("public MessageType? MessageType { get; set; }");
    }

    [TestMethod]
    public async Task Sends_Collection_Fields_As_Repeated_Parts()
    {
        // Without CollectionFormat.Multi, Refit joins a [FormObject] collection into one comma-separated part
        var generatedCode = await GenerateCode();
        generatedCode.Should().Contain("[AliasAs(\"tags\"), Query(CollectionFormat.Multi)]");
        generatedCode.Should().Contain("public IEnumerable<string> Tags { get; set; }");
    }

    [TestMethod]
    public async Task Does_Not_Name_A_Property_After_Its_FormObject_Type()
    {
        // A member cannot share its enclosing type's name (CS0542)
        var generatedCode = await GenerateCode();
        generatedCode.Should().Contain("Task Upload([FormObject] UploadFormData formData, StreamPart file);");
        generatedCode.Should().Contain("[AliasAs(\"uploadFormData\")]");
        generatedCode.Should().Contain("public string UploadFormData2 { get; set; }");
    }

    [TestMethod]
    public async Task Does_Not_Reuse_A_Contract_Type_Name_For_The_FormObject_Type()
    {
        var generatedCode = await GenerateCode(ContractNameClashSpec);
        generatedCode.Should().Contain("Task<UploadFormData> Upload([FormObject] UploadFormData2 formData, StreamPart file);");
        generatedCode.Should().Contain("public sealed class UploadFormData2");
    }

    [TestMethod]
    public async Task Keeps_Object_Fields_As_Separate_Json_Parts()
    {
        // Refit flattens [FormObject] object properties into nested text parts, while OpenAPI sends them as JSON parts
        var generatedCode = await GenerateCode();
        generatedCode.Should().Contain("Task UpdateProfile([FormObject] UpdateProfileFormData formData, Address address, IEnumerable<Address> previousAddresses, StreamPart photo);");
        generatedCode.Should().NotContain("public Address Address { get; set; }");
    }

    [TestMethod]
    public async Task Generates_Record_With_Init_Setters_For_Immutable_Records()
    {
        var generatedCode = await GenerateCode(configure: settings => settings.ImmutableRecords = true);
        generatedCode.Should().Contain("public sealed record SendMessageFormData");
        generatedCode.Should().Contain("public MessageType? MessageType { get; init; }");
    }

    [TestMethod]
    public async Task Does_Not_Name_A_Record_Property_After_A_Synthesized_Record_Member()
    {
        // A record cannot declare a member named Clone (CS8859)
        var generatedCode = await GenerateCode(configure: settings => settings.ImmutableRecords = true);
        generatedCode.Should().Contain("[AliasAs(\"clone\")]");
        generatedCode.Should().Contain("public string Clone2 { get; init; }");
    }

    [TestMethod]
    public async Task Generates_Record_For_Native_Records()
    {
        var generatedCode = await GenerateCode(
            configure: settings => settings.CodeGeneratorSettings = new CodeGeneratorSettings { GenerateNativeRecords = true });
        generatedCode.Should().Contain("public sealed record SendMessageFormData");
    }

    [TestMethod]
    public async Task Wraps_Swagger2_FormData_Parameters()
    {
        var generatedCode = await GenerateCode(SwaggerSpec);
        generatedCode.Should().Contain("Task UploadImage(long petId, [FormObject] UploadImageFormData formData, StreamPart image);");
        generatedCode.Should().Contain("public UploadImageFormData(string caption)");
    }

    [TestMethod]
    public async Task Seals_FormObject_Types_For_OpenApi_And_Swagger2()
    {
        var openApiCode = await GenerateCode();
        var swaggerCode = await GenerateCode(SwaggerSpec);

        openApiCode.Should().Contain("public sealed class SendMessageFormData");
        swaggerCode.Should().Contain("public sealed class UploadImageFormData");
    }

    [TestMethod]
    public async Task Documents_FormObject_Properties_With_Field_Descriptions()
    {
        var generatedCode = await GenerateCode();
        generatedCode.Should().Contain("/// The text of the message");
    }

    [TestMethod]
    public async Task Keeps_Separate_Parameters_When_Disabled()
    {
        var generatedCode = await GenerateCode(useMultipartFormObject: false);
        generatedCode.Should().Contain("Task SendMessage(string message, MessageType? messageType, IEnumerable<StreamPart> attachments);");
        generatedCode.Should().NotContain("[FormObject]");
    }

    [TestMethod]
    public async Task Does_Not_Wrap_Multipart_Body_With_Only_Files()
    {
        var generatedCode = await GenerateCode();
        generatedCode.Should().Contain("Task UploadFile(StreamPart file);");
        generatedCode.Should().NotContain("UploadFileFormData");
    }

    [TestMethod]
    public async Task Names_FormObject_Type_After_Endpoint_Interface()
    {
        var generatedCode = await GenerateCode(multipleInterfaces: MultipleInterfaces.ByEndpoint);
        generatedCode.Should().Contain("Task Execute([FormObject] SendMessageFormData formData, IEnumerable<StreamPart> attachments);");
        generatedCode.Should().Contain("public sealed class SendMessageFormData");
    }

    [TestMethod]
    [DataRow(MultipleInterfaces.ByEndpoint)]
    [DataRow(MultipleInterfaces.ByTag)]
    public async Task Registers_Only_Interfaces_With_Dependency_Injection(MultipleInterfaces multipleInterfaces)
    {
        var generatedCode = await GenerateCode(
            multipleInterfaces: multipleInterfaces,
            configure: settings => settings.DependencyInjectionSettings = new DependencyInjectionSettings
            {
                BaseUrl = "https://example.com/api/v1",
            });
        generatedCode.Should().Contain(".AddRefitClient<I");
        generatedCode.Should().NotContain("FormData>(settings)");
    }

    [TestMethod]
    public async Task Emits_FormObject_Type_As_Separate_File()
    {
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerFile(OpenApiSpec);
        var sut = await RefitGenerator.CreateAsync(new RefitGeneratorSettings
        {
            OpenApiPath = swaggerFile,
            UseMultipartFormObject = true,
            MultipleInterfaces = MultipleInterfaces.ByTag,
            GenerateMultipleFiles = true,
        });

        var generatedFiles = sut.GenerateMultipleFiles().Files;
        generatedFiles.Should().Contain(f => f.Filename == "MultipartFormObjectSendMessageFormData.cs" && f.Content.Contains("public sealed class MultipartFormObjectSendMessageFormData"));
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
    [DataRow(MultipleInterfaces.ByEndpoint)]
    [DataRow(MultipleInterfaces.ByTag)]
    public async Task Can_Build_Generated_Code_With_Multiple_Interfaces(MultipleInterfaces multipleInterfaces)
    {
        var generatedCode = await GenerateCode(multipleInterfaces: multipleInterfaces);
        BuildHelper.BuildCSharp(generatedCode).Should().BeTrue();
    }

    [TestMethod]
    [TestCategory("Integration")]
    public async Task Can_Build_Generated_Code_With_Immutable_Records()
    {
        var generatedCode = await GenerateCode(configure: settings => settings.ImmutableRecords = true);
        BuildHelper.BuildCSharp(generatedCode).Should().BeTrue();
    }

    [TestMethod]
    [TestCategory("Integration")]
    public async Task Can_Build_Generated_Code_With_Dependency_Injection()
    {
        var generatedCode = await GenerateCode(
            multipleInterfaces: MultipleInterfaces.ByTag,
            configure: settings => settings.DependencyInjectionSettings = new DependencyInjectionSettings
            {
                BaseUrl = "https://example.com/api/v1",
            });
        BuildHelper.BuildCSharp(generatedCode).Should().BeTrue();
    }

    [TestMethod]
    [TestCategory("Integration")]
    public async Task Can_Build_Generated_Code_From_Swagger2()
    {
        var generatedCode = await GenerateCode(SwaggerSpec);
        BuildHelper.BuildCSharp(generatedCode).Should().BeTrue();
    }

    [TestMethod]
    [TestCategory("Integration")]
    public async Task Can_Build_Generated_Code_When_A_Contract_Has_The_FormObject_Type_Name()
    {
        var generatedCode = await GenerateCode(ContractNameClashSpec);
        BuildHelper.BuildCSharp(generatedCode).Should().BeTrue();
    }

    private static async Task<string> GenerateCode(
        string openApiSpec = OpenApiSpec,
        bool useMultipartFormObject = true,
        MultipleInterfaces multipleInterfaces = MultipleInterfaces.Unset,
        Action<RefitGeneratorSettings>? configure = null)
    {
        var swaggerFile = await SwaggerFileHelper.CreateSwaggerFile(openApiSpec);
        var settings = new RefitGeneratorSettings
        {
            OpenApiPath = swaggerFile,
            UseMultipartFormObject = useMultipartFormObject,
            MultipleInterfaces = multipleInterfaces,
        };
        configure?.Invoke(settings);
        var sut = await RefitGenerator.CreateAsync(settings);
        return sut.Generate();
    }
}
