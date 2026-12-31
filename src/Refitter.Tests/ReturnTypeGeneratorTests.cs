using AwesomeAssertions;
using NSwag;
using Refitter.Core;

namespace Refitter.Tests;


[TestClass]
public class ReturnTypeGeneratorTests
{
    [TestMethod]
    public async Task Generate_Returns_Task_For_Void_Response()
    {
        var spec = """
            {
              "openapi": "3.0.0",
              "info": { "title": "Test", "version": "1.0" },
              "paths": {
                "/test": {
                  "get": {
                    "operationId": "getTest",
                    "responses": {
                      "204": { "description": "No Content" }
                    }
                  }
                }
              }
            }
            """;

        var document = await OpenApiDocument.FromJsonAsync(spec);
        var settings = new RefitGeneratorSettings();
        var generator = new CSharpClientGeneratorFactory(settings, document).Create();
        var sut = new ReturnTypeGenerator(settings, generator);

        var operation = document.Paths["/test"]["get"];
        var result = sut.Generate(operation);

        result.Should().Be("Task");
    }

    [TestMethod]
    public async Task Generate_Returns_Task_Of_Type_For_Success_Response()
    {
        var spec = """
            {
              "openapi": "3.0.0",
              "info": { "title": "Test", "version": "1.0" },
              "paths": {
                "/test": {
                  "get": {
                    "operationId": "getTest",
                    "responses": {
                      "200": {
                        "description": "Success",
                        "content": {
                          "application/json": {
                            "schema": {
                              "type": "string"
                            }
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
            """;

        var document = await OpenApiDocument.FromJsonAsync(spec);
        var settings = new RefitGeneratorSettings();
        var generator = new CSharpClientGeneratorFactory(settings, document).Create();
        var sut = new ReturnTypeGenerator(settings, generator);

        var operation = document.Paths["/test"]["get"];
        var result = sut.Generate(operation);

        result.Should().Be("Task<string>");
    }

    [TestMethod]
    public async Task Generate_Returns_IApiResponse_When_Wrapping_Enabled()
    {
        var spec = """
            {
              "openapi": "3.0.0",
              "info": { "title": "Test", "version": "1.0" },
              "paths": {
                "/test": {
                  "get": {
                    "operationId": "getTest",
                    "responses": {
                      "200": {
                        "description": "Success",
                        "content": {
                          "application/json": {
                            "schema": {
                              "type": "string"
                            }
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
            """;

        var document = await OpenApiDocument.FromJsonAsync(spec);
        var settings = new RefitGeneratorSettings { ReturnIApiResponse = true };
        var generator = new CSharpClientGeneratorFactory(settings, document).Create();
        var sut = new ReturnTypeGenerator(settings, generator);

        var operation = document.Paths["/test"]["get"];
        var result = sut.Generate(operation);

        result.Should().Be("Task<IApiResponse<string>>");
    }

    [TestMethod]
    public async Task Generate_Returns_IObservable_When_Observable_Enabled()
    {
        var spec = """
            {
              "openapi": "3.0.0",
              "info": { "title": "Test", "version": "1.0" },
              "paths": {
                "/test": {
                  "get": {
                    "operationId": "getTest",
                    "responses": {
                      "200": {
                        "description": "Success",
                        "content": {
                          "application/json": {
                            "schema": {
                              "type": "string"
                            }
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
            """;

        var document = await OpenApiDocument.FromJsonAsync(spec);
        var settings = new RefitGeneratorSettings { ReturnIObservable = true };
        var generator = new CSharpClientGeneratorFactory(settings, document).Create();
        var sut = new ReturnTypeGenerator(settings, generator);

        var operation = document.Paths["/test"]["get"];
        var result = sut.Generate(operation);

        result.Should().Be("IObservable<string>");
    }

    [TestMethod]
    public async Task IsFileStreamResponse_Returns_True_For_Binary_Content()
    {
        var spec = """
            {
              "openapi": "3.0.0",
              "info": { "title": "Test", "version": "1.0" },
              "paths": {
                "/test": {
                  "get": {
                    "operationId": "getFile",
                    "responses": {
                      "200": {
                        "description": "File",
                        "content": {
                          "application/octet-stream": {
                            "schema": {
                              "type": "string",
                              "format": "binary"
                            }
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
            """;

        var document = await OpenApiDocument.FromJsonAsync(spec);

        var operation = document.Paths["/test"]["get"];
        var result = ReturnTypeGenerator.IsFileStreamResponse(operation);

        result.Should().BeTrue();
    }

    [TestMethod]
    public void IsFileStreamResponse_Returns_True_For_File_Typed_Schema()
    {
        var operation = CreateOperationWithContent(
            "application/octet-stream",
            new OpenApiMediaType { Schema = new NJsonSchema.JsonSchema { Type = NJsonSchema.JsonObjectType.File } });

        ReturnTypeGenerator.IsFileStreamResponse(operation).Should().BeTrue();
    }

    [TestMethod]
    public void IsFileStreamResponse_Returns_False_For_File_Content_Without_Schema()
    {
        var operation = CreateOperationWithContent("application/octet-stream", new OpenApiMediaType());

        ReturnTypeGenerator.IsFileStreamResponse(operation).Should().BeFalse();
    }

    [TestMethod]
    public void IsFileStreamResponse_Returns_False_For_File_Content_Without_Media_Type()
    {
        var operation = CreateOperationWithContent("application/pdf", null);

        ReturnTypeGenerator.IsFileStreamResponse(operation).Should().BeFalse();
    }

    private static OpenApiOperation CreateOperationWithContent(string contentType, OpenApiMediaType? mediaType)
    {
        var response = new OpenApiResponse();
        response.Content[contentType] = mediaType!;

        var operation = new OpenApiOperation();
        operation.Responses["200"] = response;
        return operation;
    }

    [TestMethod]
    public async Task IsFileStreamResponse_Returns_False_For_Json_Content()
    {
        var spec = """
            {
              "openapi": "3.0.0",
              "info": { "title": "Test", "version": "1.0" },
              "paths": {
                "/test": {
                  "get": {
                    "operationId": "getTest",
                    "responses": {
                      "200": {
                        "description": "Success",
                        "content": {
                          "application/json": {
                            "schema": {
                              "type": "string"
                            }
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
            """;

        var document = await OpenApiDocument.FromJsonAsync(spec);

        var operation = document.Paths["/test"]["get"];
        var result = ReturnTypeGenerator.IsFileStreamResponse(operation);

        result.Should().BeFalse();
    }

    [TestMethod]
    public async Task Generate_Returns_FileStream_Response_Type()
    {
        var spec = """
            {
              "openapi": "3.0.0",
              "info": { "title": "Test", "version": "1.0" },
              "paths": {
                "/test": {
                  "get": {
                    "operationId": "getFile",
                    "responses": {
                      "200": {
                        "description": "File",
                        "content": {
                          "application/pdf": {
                            "schema": {
                              "type": "string",
                              "format": "binary"
                            }
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
            """;

        var document = await OpenApiDocument.FromJsonAsync(spec);
        var settings = new RefitGeneratorSettings();
        var generator = new CSharpClientGeneratorFactory(settings, document).Create();
        var sut = new ReturnTypeGenerator(settings, generator);

        var operation = document.Paths["/test"]["get"];
        var result = sut.Generate(operation);

        result.Should().Be("Task<global::System.IO.Stream>");
    }

    [TestMethod]
    public async Task IsApiResponseType_Detects_Task_Of_HttpResponseMessage()
    {
        var settings = new RefitGeneratorSettings();
        var generator = new CSharpClientGeneratorFactory(
            settings,
            await OpenApiDocument.FromJsonAsync("""
                { "openapi": "3.0.0", "info": { "title": "Test", "version": "1.0" }, "paths": {} }
                """))
            .Create();
        var sut = new ReturnTypeGenerator(settings, generator);

        sut.IsApiResponseType("Task<HttpResponseMessage>").Should().BeTrue();
        sut.IsApiResponseType("IObservable<HttpResponseMessage>").Should().BeTrue();
        sut.IsApiResponseType("Task<string>").Should().BeFalse();
        sut.IsApiResponseType("Task<IApiResponse>").Should().BeTrue();
        sut.IsApiResponseType("Task<IApiResponse<string>>").Should().BeTrue();
    }

    [TestMethod]
    public async Task Generate_With_ResponseTypeOverride_Uses_Custom_Type()
    {
        var spec = """
            {
              "openapi": "3.0.0",
              "info": { "title": "Test", "version": "1.0" },
              "paths": {
                "/test": {
                  "get": {
                    "operationId": "customOp",
                    "responses": {
                      "200": {
                        "description": "Success",
                        "content": {
                          "application/json": {
                            "schema": { "type": "string" }
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
            """;

        var document = await OpenApiDocument.FromJsonAsync(spec);
        var settings = new RefitGeneratorSettings();
        settings.ResponseTypeOverride["customOp"] = "MyCustomType";
        var generator = new CSharpClientGeneratorFactory(settings, document).Create();
        var sut = new ReturnTypeGenerator(settings, generator);

        var operation = document.Paths["/test"]["get"];
        var result = sut.Generate(operation);

        result.Should().Be("Task<MyCustomType>");
    }

    [TestMethod]
    [DataRow("application/x-ndjson")]
    [DataRow("application/jsonl")]
    [DataRow("application/x-jsonlines")]
    [DataRow("text/event-stream")]
    public async Task Generate_Returns_IAsyncEnumerable_For_Streaming_Array_Response(
        string contentType)
    {
        var spec = $$"""
            {
              "openapi": "3.0.0",
              "info": { "title": "Test", "version": "1.0" },
              "paths": {
                "/test": {
                  "get": {
                    "operationId": "getTest",
                    "responses": {
                      "200": {
                        "description": "Success",
                        "content": {
                          "{{contentType}}": {
                            "schema": {
                              "type": "array",
                              "items": { "type": "string" }
                            }
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
            """;

        var document = await OpenApiDocument.FromJsonAsync(spec);
        var settings = new RefitGeneratorSettings();
        var generator = new CSharpClientGeneratorFactory(settings, document).Create();
        var sut = new ReturnTypeGenerator(settings, generator);

        var operation = document.Paths["/test"]["get"];
        var result = sut.Generate(operation);

        result.Should().Be("IAsyncEnumerable<string>");
    }

    [TestMethod]
    public async Task Generate_Returns_IAsyncEnumerable_For_Non_Array_Schema_Streaming_Response()
    {
        var spec = """
            {
              "openapi": "3.0.0",
              "info": { "title": "Test", "version": "1.0" },
              "paths": {
                "/test": {
                  "get": {
                    "operationId": "getTest",
                    "responses": {
                      "200": {
                        "description": "Success",
                        "content": {
                          "application/x-ndjson": {
                            "schema": {
                              "type": "object",
                              "properties": {
                                "id": { "type": "string" }
                              }
                            }
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
            """;

        var document = await OpenApiDocument.FromJsonAsync(spec);
        var settings = new RefitGeneratorSettings();
        var generator = new CSharpClientGeneratorFactory(settings, document).Create();
        var sut = new ReturnTypeGenerator(settings, generator);

        var operation = document.Paths["/test"]["get"];
        var result = sut.Generate(operation);

        result.Should().Be("IAsyncEnumerable<Anonymous>");
    }

    [TestMethod]
    public async Task Generate_Returns_IAsyncEnumerable_For_Streaming_Response_When_ApiResponse_Enabled()
    {
        var spec = """
            {
              "openapi": "3.0.0",
              "info": { "title": "Test", "version": "1.0" },
              "paths": {
                "/test": {
                  "get": {
                    "operationId": "getTest",
                    "responses": {
                      "200": {
                        "description": "Success",
                        "content": {
                          "application/x-ndjson": {
                            "schema": {
                              "type": "array",
                              "items": { "type": "string" }
                            }
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
            """;

        var document = await OpenApiDocument.FromJsonAsync(spec);
        var settings = new RefitGeneratorSettings
        {
            ReturnIApiResponse = true
        };
        var generator = new CSharpClientGeneratorFactory(settings, document).Create();
        var sut = new ReturnTypeGenerator(settings, generator);

        var operation = document.Paths["/test"]["get"];
        var result = sut.Generate(operation);

        result.Should().Be("IAsyncEnumerable<string>");
    }

    [TestMethod]
    public async Task Generate_With_ResponseTypeOverride_Still_Overrides_Streaming()
    {
        var spec = """
            {
              "openapi": "3.0.0",
              "info": { "title": "Test", "version": "1.0" },
              "paths": {
                "/test": {
                  "get": {
                    "operationId": "customOp",
                    "responses": {
                      "200": {
                        "description": "Success",
                        "content": {
                          "application/x-ndjson": {
                            "schema": {
                              "type": "array",
                              "items": { "type": "string" }
                            }
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
            """;

        var document = await OpenApiDocument.FromJsonAsync(spec);
        var settings = new RefitGeneratorSettings();
        settings.ResponseTypeOverride["customOp"] = "MyCustomType";
        var generator = new CSharpClientGeneratorFactory(settings, document).Create();
        var sut = new ReturnTypeGenerator(settings, generator);

        var operation = document.Paths["/test"]["get"];
        var result = sut.Generate(operation);

        result.Should().Be("Task<MyCustomType>");
    }

    [TestMethod]
    public async Task Generate_Returns_IAsyncEnumerable_For_Streaming_Response_When_Observable_Enabled()
    {
        var spec = """
            {
              "openapi": "3.0.0",
              "info": { "title": "Test", "version": "1.0" },
              "paths": {
                "/test": {
                  "get": {
                    "operationId": "getTest",
                    "responses": {
                      "200": {
                        "description": "Success",
                        "content": {
                          "application/x-ndjson": {
                            "schema": {
                              "type": "array",
                              "items": { "type": "string" }
                            }
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
            """;

        var document = await OpenApiDocument.FromJsonAsync(spec);
        var settings = new RefitGeneratorSettings
        {
            ReturnIObservable = true
        };
        var generator = new CSharpClientGeneratorFactory(settings, document).Create();
        var sut = new ReturnTypeGenerator(settings, generator);

        var operation = document.Paths["/test"]["get"];
        var result = sut.Generate(operation);

        result.Should().Be("IAsyncEnumerable<string>");
    }

    [TestMethod]
    public async Task Generate_Returns_IAsyncEnumerable_For_Streaming_Response_With_Parameterized_Content_Type()
    {
        var spec = """
            {
              "openapi": "3.0.0",
              "info": { "title": "Test", "version": "1.0" },
              "paths": {
                "/test": {
                  "get": {
                    "operationId": "getTest",
                    "responses": {
                      "200": {
                        "description": "Success",
                        "content": {
                          "text/event-stream; charset=utf-8": {
                            "schema": {
                              "type": "array",
                              "items": { "type": "string" }
                            }
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
            """;

        var document = await OpenApiDocument.FromJsonAsync(spec);
        var settings = new RefitGeneratorSettings();
        var generator = new CSharpClientGeneratorFactory(settings, document).Create();
        var sut = new ReturnTypeGenerator(settings, generator);

        var operation = document.Paths["/test"]["get"];
        var result = sut.Generate(operation);

        result.Should().Be("IAsyncEnumerable<string>");
    }

    [TestMethod]
    public async Task Generate_Returns_IAsyncEnumerable_For_Default_Streaming_Response_With_SchemaLess_200()
    {
        var spec = """
            {
              "openapi": "3.0.0",
              "info": { "title": "Test", "version": "1.0" },
              "paths": {
                "/test": {
                  "get": {
                    "operationId": "getTest",
                    "responses": {
                      "200": {
                        "description": "Success",
                        "content": {
                          "application/json": {}
                        }
                      },
                      "default": {
                        "description": "Stream",
                        "content": {
                          "text/event-stream": {
                            "schema": {
                              "type": "array",
                              "items": { "type": "string" }
                            }
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
            """;

        var document = await OpenApiDocument.FromJsonAsync(spec);
        var settings = new RefitGeneratorSettings();
        var generator = new CSharpClientGeneratorFactory(settings, document).Create();
        var sut = new ReturnTypeGenerator(settings, generator);

        var operation = document.Paths["/test"]["get"];
        var result = sut.Generate(operation);

        result.Should().Be("IAsyncEnumerable<string>");
    }

    [TestMethod]
    public async Task Generate_Returns_IAsyncEnumerable_Of_Object_For_Streaming_Response_With_No_Schema()
    {
        var spec = """
            {
              "openapi": "3.0.0",
              "info": { "title": "Test", "version": "1.0" },
              "paths": {
                "/test": {
                  "get": {
                    "operationId": "getTest",
                    "responses": {
                      "200": {
                        "description": "Success",
                        "content": {
                          "text/event-stream": {}
                        }
                      }
                    }
                  }
                }
              }
            }
            """;

        var document = await OpenApiDocument.FromJsonAsync(spec);
        var settings = new RefitGeneratorSettings();
        var generator = new CSharpClientGeneratorFactory(settings, document).Create();
        var sut = new ReturnTypeGenerator(settings, generator);

        var operation = document.Paths["/test"]["get"];
        var result = sut.Generate(operation);

        result.Should().Be("IAsyncEnumerable<object>");
    }

    [TestMethod]
    public async Task Generate_Returns_IAsyncEnumerable_Of_Object_For_Streaming_Response_With_Null_Media_Type()
    {
        var spec = """
            {
              "openapi": "3.0.0",
              "info": { "title": "Test", "version": "1.0" },
              "paths": {
                "/test": {
                  "get": {
                    "operationId": "getTest",
                    "responses": {
                      "200": {
                        "description": "Success",
                        "content": {
                          "text/event-stream": {
                            "schema": {
                              "type": "array",
                              "items": { "type": "string" }
                            }
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
            """;

        var document = await OpenApiDocument.FromJsonAsync(spec);
        var settings = new RefitGeneratorSettings();
        var generator = new CSharpClientGeneratorFactory(settings, document).Create();
        document.Paths["/test"]["get"].Responses["200"].ActualResponse.Content["text/event-stream"] = null;
        var sut = new ReturnTypeGenerator(settings, generator);

        var operation = document.Paths["/test"]["get"];
        var result = sut.Generate(operation);

        result.Should().Be("IAsyncEnumerable<object>");
    }

    [TestMethod]
    [DataRow("string", "Task<string>")]
    [DataRow("number", "Task<double>")]
    [DataRow("integer", "Task<int>")]
    [DataRow("boolean", "Task<bool>")]
    public async Task Generate_Returns_Task_For_Streaming_Response_With_Primitive_Schema(
        string schemaType,
        string expectedReturnType)
    {
        var spec = $$"""
            {
              "openapi": "3.0.0",
              "info": { "title": "Test", "version": "1.0" },
              "paths": {
                "/test": {
                  "get": {
                    "operationId": "getTest",
                    "responses": {
                      "200": {
                        "description": "Success",
                        "content": {
                          "application/x-ndjson": {
                            "schema": {
                              "type": "{{schemaType}}"
                            }
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
            """;

        var document = await OpenApiDocument.FromJsonAsync(spec);
        var settings = new RefitGeneratorSettings();
        var generator = new CSharpClientGeneratorFactory(settings, document).Create();
        var sut = new ReturnTypeGenerator(settings, generator);

        var operation = document.Paths["/test"]["get"];
        var result = sut.Generate(operation);

        result.Should().Be(expectedReturnType);
    }

    [TestMethod]
    public async Task Generate_Returns_Json_Schema_Type_When_Streaming_Schema_Is_Primitive()
    {
        var spec = """
            {
              "openapi": "3.0.0",
              "info": { "title": "Test", "version": "1.0" },
              "paths": {
                "/test": {
                  "get": {
                    "operationId": "getTest",
                    "responses": {
                      "200": {
                        "description": "Success",
                        "content": {
                          "application/json": {
                            "schema": {
                              "type": "object",
                              "properties": {
                                "content": { "type": "string" }
                              }
                            }
                          },
                          "application/x-ndjson": {
                            "schema": {
                              "type": "string",
                              "example": "{\"content\": \"content\"}\\n{\"content\": \"content\"}\\n"
                            }
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
            """;

        var document = await OpenApiDocument.FromJsonAsync(spec);
        var settings = new RefitGeneratorSettings();
        var generator = new CSharpClientGeneratorFactory(settings, document).Create();
        var sut = new ReturnTypeGenerator(settings, generator);

        var operation = document.Paths["/test"]["get"];
        var result = sut.Generate(operation);

        result.Should().Be("Task<Anonymous>");
    }

    [TestMethod]
    public async Task Generate_Prefers_Json_Schema_When_Primitive_Ndjson_Is_Listed_First()
    {
        var spec = """
            {
              "openapi": "3.0.0",
              "info": { "title": "Test", "version": "1.0" },
              "paths": {
                "/test": {
                  "get": {
                    "operationId": "getTest",
                    "responses": {
                      "200": {
                        "description": "Success",
                        "content": {
                          "application/x-ndjson": {
                            "schema": {
                              "type": "string"
                            }
                          },
                          "application/json": {
                            "schema": {
                              "type": "object",
                              "properties": {
                                "content": { "type": "string" }
                              }
                            }
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
            """;

        var document = await OpenApiDocument.FromJsonAsync(spec);
        var settings = new RefitGeneratorSettings();
        var generator = new CSharpClientGeneratorFactory(settings, document).Create();
        var sut = new ReturnTypeGenerator(settings, generator);

        var operation = document.Paths["/test"]["get"];
        var result = sut.Generate(operation);

        result.Should().Be("Task<Anonymous>");
    }

    [TestMethod]
    public async Task Generate_Returns_Task_Of_String_For_Nullable_Streaming_String_Schema()
    {
        var spec = """
            {
              "openapi": "3.0.0",
              "info": { "title": "Test", "version": "1.0" },
              "paths": {
                "/test": {
                  "get": {
                    "operationId": "getTest",
                    "responses": {
                      "200": {
                        "description": "Success",
                        "content": {
                          "application/x-ndjson": {
                            "schema": {
                              "type": "string",
                              "nullable": true
                            }
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
            """;

        var document = await OpenApiDocument.FromJsonAsync(spec);
        var settings = new RefitGeneratorSettings();
        var generator = new CSharpClientGeneratorFactory(settings, document).Create();
        var sut = new ReturnTypeGenerator(settings, generator);

        var operation = document.Paths["/test"]["get"];
        var result = sut.Generate(operation);

        result.Should().Be("Task<string>");
    }

    [TestMethod]
    public async Task Generate_Returns_Task_Of_String_For_Streaming_Schema_Referenced_As_String()
    {
        var spec = """
            {
              "openapi": "3.0.0",
              "info": { "title": "Test", "version": "1.0" },
              "paths": {
                "/test": {
                  "get": {
                    "operationId": "getTest",
                    "responses": {
                      "200": {
                        "description": "Success",
                        "content": {
                          "application/x-ndjson": {
                            "schema": {
                              "$ref": "#/components/schemas/LogStream"
                            }
                          }
                        }
                      }
                    }
                  }
                }
              },
              "components": {
                "schemas": {
                  "LogStream": {
                    "type": "string"
                  }
                }
              }
            }
            """;

        var document = await OpenApiDocument.FromJsonAsync(spec);
        var settings = new RefitGeneratorSettings();
        var generator = new CSharpClientGeneratorFactory(settings, document).Create();
        var sut = new ReturnTypeGenerator(settings, generator);

        var operation = document.Paths["/test"]["get"];
        var result = sut.Generate(operation);

        result.Should().Be("Task<string>");
    }

    [TestMethod]
    public async Task Generate_Returns_Task_When_ReturnIAsyncEnumerable_Is_Disabled()
    {
        var spec = """
            {
              "openapi": "3.0.0",
              "info": { "title": "Test", "version": "1.0" },
              "paths": {
                "/test": {
                  "get": {
                    "operationId": "getTest",
                    "responses": {
                      "200": {
                        "description": "Success",
                        "content": {
                          "application/x-ndjson": {
                            "schema": {
                              "type": "array",
                              "items": { "type": "string" }
                            }
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
            """;

        var document = await OpenApiDocument.FromJsonAsync(spec);
        var settings = new RefitGeneratorSettings
        {
            ReturnIAsyncEnumerable = false
        };
        var generator = new CSharpClientGeneratorFactory(settings, document).Create();
        var sut = new ReturnTypeGenerator(settings, generator);

        var operation = document.Paths["/test"]["get"];
        var result = sut.Generate(operation);

        result.Should().Be("Task<ICollection<string>>");
    }

    [TestMethod]
    public async Task Generate_Returns_Task_For_Swagger2_Streaming_Response_With_Primitive_Schema()
    {
        var spec = """
            swagger: '2.0'
            info:
              title: Test
              version: 1.0.0
            paths:
              '/test':
                get:
                  operationId: getTest
                  produces:
                    - application/x-ndjson
                  responses:
                    '200':
                      description: Success
                      schema:
                        type: string
            """;

        var document = await OpenApiYamlDocument.FromYamlAsync(spec);
        var settings = new RefitGeneratorSettings();
        var generator = new CSharpClientGeneratorFactory(settings, document).Create();
        var sut = new ReturnTypeGenerator(settings, generator);

        var operation = document.Paths["/test"]["get"];
        var result = sut.Generate(operation);

        result.Should().Be("Task<string>");
    }

    [TestMethod]
    public async Task Generate_Does_Not_Return_IAsyncEnumerable_For_Non_Streaming_Swagger2_Produces()
    {
        var spec = """
            swagger: '2.0'
            info:
              title: Test
              version: 1.0.0
            paths:
              '/test':
                get:
                  operationId: getTest
                  produces:
                    - application/json
                  responses:
                    '200':
                      description: Success
                      schema:
                        type: array
                        items:
                          type: string
            """;

        var document = await OpenApiYamlDocument.FromYamlAsync(spec);
        var settings = new RefitGeneratorSettings();
        var generator = new CSharpClientGeneratorFactory(settings, document).Create();
        var sut = new ReturnTypeGenerator(settings, generator);

        var operation = document.Paths["/test"]["get"];
        var result = sut.Generate(operation);

        result.Should().Be("Task<ICollection<string>>");
    }

    [TestMethod]
    public async Task Generate_With_ResponseTypeOverride_Void_Returns_Task()
    {
        var spec = """
            {
              "openapi": "3.0.0",
              "info": { "title": "Test", "version": "1.0" },
              "paths": {
                "/test": {
                  "get": {
                    "operationId": "customOp",
                    "responses": {
                      "200": {
                        "description": "Success",
                        "content": {
                          "application/json": {
                            "schema": { "type": "string" }
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
            """;

        var document = await OpenApiDocument.FromJsonAsync(spec);
        var settings = new RefitGeneratorSettings();
        settings.ResponseTypeOverride["customOp"] = "void";
        var generator = new CSharpClientGeneratorFactory(settings, document).Create();
        var sut = new ReturnTypeGenerator(settings, generator);

        var operation = document.Paths["/test"]["get"];
        var result = sut.Generate(operation);

        result.Should().Be("Task");
    }

    [TestMethod]
    public async Task Generate_Does_Not_Return_IAsyncEnumerable_For_Mixed_Swagger2_Produces()
    {
        var spec = """
            swagger: '2.0'
            info:
              title: Test
              version: 1.0.0
            paths:
              '/test':
                get:
                  operationId: getTest
                  produces:
                    - application/json
                    - text/event-stream
                  responses:
                    '200':
                      description: Success
                      schema:
                        type: array
                        items:
                          type: string
            """;

        var document = await OpenApiYamlDocument.FromYamlAsync(spec);
        var settings = new RefitGeneratorSettings();
        var generator = new CSharpClientGeneratorFactory(settings, document).Create();
        var sut = new ReturnTypeGenerator(settings, generator);

        var operation = document.Paths["/test"]["get"];
        var result = sut.Generate(operation);

        result.Should().Be("Task<ICollection<string>>");
    }

    [TestMethod]
    public async Task Generate_Does_Not_Return_IAsyncEnumerable_For_Mixed_Document_Level_Swagger2_Produces()
    {
        var spec = """
            swagger: '2.0'
            info:
              title: Test
              version: 1.0.0
            produces:
              - application/json
              - text/event-stream
            paths:
              '/test':
                get:
                  operationId: getTest
                  responses:
                    '200':
                      description: Success
                      schema:
                        type: array
                        items:
                          type: string
            """;

        var document = await OpenApiYamlDocument.FromYamlAsync(spec);
        var settings = new RefitGeneratorSettings();
        var generator = new CSharpClientGeneratorFactory(settings, document).Create();
        var sut = new ReturnTypeGenerator(settings, generator);

        var operation = document.Paths["/test"]["get"];
        var result = sut.Generate(operation);

        result.Should().Be("Task<ICollection<string>>");
    }

    [TestMethod]
    [DataRow("application/x-ndjson")]
    [DataRow("application/jsonl")]
    [DataRow("application/x-jsonlines")]
    [DataRow("text/event-stream")]
    public async Task Generate_Returns_Task_For_Primitive_String_Across_Streaming_Media_Types(
        string contentType)
    {
        string spec = $$"""
            {
              "openapi": "3.0.0",
              "info": { "title": "Test", "version": "1.0" },
              "paths": {
                "/test": {
                  "get": {
                    "operationId": "getTest",
                    "responses": {
                      "200": {
                        "description": "Success",
                        "content": {
                          "{{contentType}}": {
                            "schema": { "type": "string" }
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
            """;

        OpenApiDocument document = await OpenApiDocument.FromJsonAsync(spec);
        RefitGeneratorSettings settings = new RefitGeneratorSettings();
        CustomCSharpClientGenerator generator = new CSharpClientGeneratorFactory(settings, document).Create();
        ReturnTypeGenerator sut = new ReturnTypeGenerator(settings, generator);

        OpenApiOperation operation = document.Paths["/test"]["get"];
        string result = sut.Generate(operation);

        result.Should().Be("Task<string>");
    }

    [TestMethod]
    public async Task Generate_Returns_IAsyncEnumerable_For_Mixed_Json_And_Array_Streaming_Response()
    {
        // Documents the current behavior: a mixed response still streams when the
        // streaming schema is not primitive. Change deliberately, not accidentally.
        string spec = """
            {
              "openapi": "3.0.0",
              "info": { "title": "Test", "version": "1.0" },
              "paths": {
                "/test": {
                  "get": {
                    "operationId": "getTest",
                    "responses": {
                      "200": {
                        "description": "Success",
                        "content": {
                          "application/json": {
                            "schema": {
                              "type": "object",
                              "properties": {
                                "content": { "type": "string" }
                              }
                            }
                          },
                          "application/x-ndjson": {
                            "schema": {
                              "type": "array",
                              "items": { "type": "string" }
                            }
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
            """;

        OpenApiDocument document = await OpenApiDocument.FromJsonAsync(spec);
        RefitGeneratorSettings settings = new RefitGeneratorSettings();
        CustomCSharpClientGenerator generator = new CSharpClientGeneratorFactory(settings, document).Create();
        ReturnTypeGenerator sut = new ReturnTypeGenerator(settings, generator);

        OpenApiOperation operation = document.Paths["/test"]["get"];
        string result = sut.Generate(operation);

        result.Should().Be("IAsyncEnumerable<string>");
    }

    [TestMethod]
    public async Task Generate_Returns_Streaming_Type_When_Later_Status_Code_Streams()
    {
        string spec = """
            {
              "openapi": "3.0.0",
              "info": { "title": "Test", "version": "1.0" },
              "paths": {
                "/test": {
                  "get": {
                    "operationId": "getTest",
                    "responses": {
                      "200": {
                        "description": "Success",
                        "content": {
                          "application/json": {
                            "schema": { "type": "string" }
                          }
                        }
                      },
                      "206": {
                        "description": "Partial Content",
                        "content": {
                          "application/x-ndjson": {
                            "schema": {
                              "type": "array",
                              "items": { "type": "string" }
                            }
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
            """;

        OpenApiDocument document = await OpenApiDocument.FromJsonAsync(spec);
        RefitGeneratorSettings settings = new RefitGeneratorSettings();
        CustomCSharpClientGenerator generator = new CSharpClientGeneratorFactory(settings, document).Create();
        ReturnTypeGenerator sut = new ReturnTypeGenerator(settings, generator);

        OpenApiOperation operation = document.Paths["/test"]["get"];
        string result = sut.Generate(operation);

        result.Should().Be("IAsyncEnumerable<string>");
    }

    [TestMethod]
    public async Task Generate_Returns_Task_For_Mixed_Swagger2_Produces_With_Primitive_Schema()
    {
        string spec = """
            swagger: '2.0'
            info:
              title: Test
              version: 1.0.0
            paths:
              '/test':
                get:
                  operationId: getTest
                  produces:
                    - application/json
                    - application/x-ndjson
                  responses:
                    '200':
                      description: Success
                      schema:
                        type: string
            """;

        OpenApiDocument document = await OpenApiYamlDocument.FromYamlAsync(spec);
        RefitGeneratorSettings settings = new RefitGeneratorSettings();
        CustomCSharpClientGenerator generator = new CSharpClientGeneratorFactory(settings, document).Create();
        ReturnTypeGenerator sut = new ReturnTypeGenerator(settings, generator);

        OpenApiOperation operation = document.Paths["/test"]["get"];
        string result = sut.Generate(operation);

        result.Should().Be("Task<string>");
    }

    [TestMethod]
    public async Task IsFileStreamResponse_Detects_Swagger2_File_Type_Responses()
    {
        var spec = """
            {
              "swagger": "2.0",
              "info": { "title": "Test", "version": "1.0" },
              "paths": {
                "/download": {
                  "get": {
                    "operationId": "download",
                    "produces": [ "application/octet-stream" ],
                    "responses": {
                      "200": { "description": "ok", "schema": { "type": "file" } }
                    }
                  }
                }
              }
            }
            """;

        var document = await OpenApiDocument.FromJsonAsync(spec);

        ReturnTypeGenerator.IsFileStreamResponse(document.Paths["/download"]["get"]).Should().BeTrue();
    }

    [TestMethod]
    public async Task Generate_Uses_IAsyncEnumerable_For_Non_RefitGeneratorSettings_Configuration()
    {
        var spec = """
            {
              "openapi": "3.0.0",
              "info": { "title": "Test", "version": "1.0" },
              "paths": {
                "/stream": {
                  "get": {
                    "operationId": "stream",
                    "responses": {
                      "200": {
                        "description": "ok",
                        "content": {
                          "application/x-ndjson": {
                            "schema": { "type": "array", "items": { "type": "string" } }
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
            """;

        var document = await OpenApiDocument.FromJsonAsync(spec);
        var settings = new RefitGeneratorSettings();
        var generator = new CSharpClientGeneratorFactory(settings, document).Create();
        var sut = new ReturnTypeGenerator(new StubCodeGenerationConfiguration(), generator);

        sut.Generate(document.Paths["/stream"]["get"])
            .Should().Be("IAsyncEnumerable<string>");
    }

    /// <summary>
    /// A configuration that is not a <see cref="RefitGeneratorSettings"/>, so the generator
    /// falls back to its default streaming behaviour.
    /// </summary>
    private sealed class StubCodeGenerationConfiguration : ICodeGenerationConfiguration
    {
        private readonly RefitGeneratorSettings inner = new();

        public CodeGeneratorSettings? CodeGeneratorSettings => inner.CodeGeneratorSettings;
        public bool ReturnIApiResponse => inner.ReturnIApiResponse;
        public bool ReturnIObservable => inner.ReturnIObservable;
        public Dictionary<string, string> ResponseTypeOverride => inner.ResponseTypeOverride;
        public bool GenerateContracts => inner.GenerateContracts;
        public bool GenerateClients => inner.GenerateClients;
        public bool GenerateJsonSerializerContext => inner.GenerateJsonSerializerContext;
        public bool GenerateXmlDocCodeComments => inner.GenerateXmlDocCodeComments;
        public bool GenerateStatusCodeComments => inner.GenerateStatusCodeComments;
        public TypeAccessibility TypeAccessibility => inner.TypeAccessibility;
        public bool ImmutableRecords => inner.ImmutableRecords;
        public string? CustomTemplateDirectory => inner.CustomTemplateDirectory;
        public NSwag.CodeGeneration.IParameterNameGenerator? ParameterNameGenerator => inner.ParameterNameGenerator;
        public bool UsePolymorphicSerialization => inner.UsePolymorphicSerialization;
        public bool UseCancellationTokens => inner.UseCancellationTokens;
    }
}
