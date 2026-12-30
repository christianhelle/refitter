using AwesomeAssertions;
using Refitter.Core;

namespace Refitter.Tests;

[TestClass]
public class ObsoleteContractAttributeRemoverTests
{
    private const string Contracts = """
        namespace TestNamespace
        {
            /// <summary>
            /// Used by the interface
            /// </summary>
            [System.CodeDom.Compiler.GeneratedCode("NJsonSchema", "14.7.1.0")]
            [System.Obsolete("use E")]
            public partial class Used
            {
                [System.Obsolete]
                public string Old { get; set; }
            }

            [System.Obsolete]
            [System.CodeDom.Compiler.GeneratedCode("NJsonSchema", "14.7.1.0")]
            public partial record UsedRecord
            {
            }

            [System.CodeDom.Compiler.GeneratedCode("NJsonSchema", "14.7.1.0")]
            [System.Obsolete]
            public partial class Unused
            {
            }
        }
        """;

    private const string Interface = """
        public partial interface IApi
        {
            [Get("/used")]
            Task<ICollection<Used>> GetUsed([Body] UsedRecord body);
        }
        """;

    [TestMethod]
    public void Removes_Obsolete_Attribute_From_Types_Referenced_By_Interfaces()
    {
        var result = ObsoleteContractAttributeRemover.Remove(Contracts, [Interface]);

        result.Should().NotContain("[System.Obsolete(\"use E\")]");
        result.Should().Contain(
            """
                [System.CodeDom.Compiler.GeneratedCode("NJsonSchema", "14.7.1.0")]
                public partial class Used
            """);
        result.Should().Contain(
            """
                /// <summary>
                /// Used by the interface
                /// </summary>
            """);
        result.Should().Contain(
            """
                public partial class Used
                {
            """);
        result.Should().Contain(
            """

                [System.CodeDom.Compiler.GeneratedCode("NJsonSchema", "14.7.1.0")]
                public partial record UsedRecord
            """);
    }

    [TestMethod]
    public void Keeps_Obsolete_Attribute_On_Properties()
    {
        var result = ObsoleteContractAttributeRemover.Remove(Contracts, [Interface]);

        result.Should().Contain(
            """
                    [System.Obsolete]
                    public string Old { get; set; }
            """);
    }

    [TestMethod]
    public void Keeps_Obsolete_Attribute_On_Types_Not_Referenced_By_Interfaces()
    {
        var result = ObsoleteContractAttributeRemover.Remove(Contracts, [Interface]);

        result.Should().Contain(
            """
                [System.Obsolete]
                public partial class Unused
            """);
    }

    [TestMethod]
    public void Keeps_Obsolete_Attribute_On_Types_Only_Named_In_Routes_Strings_Or_Comments()
    {
        const string interfaceCode = """
            public partial interface IApi
            {
                /// <summary>Unused is only mentioned here</summary>
                // Unused
                [Headers("X-Name: Unused")]
                [Get("/Unused/{id}")]
                Task<ICollection<Used>> GetUsed([AliasAs("Unused")] string id);
            }
            """;

        var result = ObsoleteContractAttributeRemover.Remove(Contracts, [interfaceCode]);

        result.Should().Contain(
            """
                [System.Obsolete]
                public partial class Unused
            """);
        result.Should().NotContain("[System.Obsolete(\"use E\")]");
    }

    [TestMethod]
    [DataRow("internal partial class")]
    [DataRow("public enum")]
    [DataRow("internal enum")]
    [DataRow("public sealed partial class")]
    public void Removes_Obsolete_Attribute_From_Other_Declaration_Forms(string declaration)
    {
        var contracts = $$"""
            namespace TestNamespace
            {
                [System.Obsolete]
                {{declaration}} Used
                {
                }
            }
            """;

        var result = ObsoleteContractAttributeRemover.Remove(contracts, [Interface]);

        result.Should().NotContain("[System.Obsolete]");
        result.Should().Contain($"{declaration} Used");
    }

    [TestMethod]
    public void Removes_Multiline_Obsolete_Attribute()
    {
        const string contracts = """
            namespace TestNamespace
            {
                [System.Obsolete(
                    "use E")]
                public partial class Used
                {
                }
            }
            """;

        var result = ObsoleteContractAttributeRemover.Remove(contracts, [Interface]);

        result.Should().Be(
            """
            namespace TestNamespace
            {
                public partial class Used
                {
                }
            }
            """);
    }

    [TestMethod]
    public void Returns_Contracts_Unchanged_When_Preprocessor_Directives_Are_Present()
    {
        const string contracts = """
            namespace TestNamespace
            {
            #if NET9_0_OR_GREATER
                [System.Obsolete("new")]
                public partial class Used
                {
                }
            #else
                [System.Obsolete("old")]
                public partial class Used
                {
                }
            #endif
            }
            """;

        var result = ObsoleteContractAttributeRemover.Remove(contracts, [Interface]);

        result.Should().Be(contracts);
    }

    [TestMethod]
    public void Does_Not_Remove_Obsolete_Attribute_Inside_String_Across_Preprocessor_Branches()
    {
        const string contracts = """
            namespace TestNamespace
            {
            #if NET8_0_OR_GREATER
                public enum Kind
                {
                    [System.Runtime.Serialization.EnumMember(Value = @"start
            #endif
            [System.Obsolete]
            public class Task {}
            #if NET8_0_OR_GREATER
            end")]
                    A = 0,
                }
            #endif
            }
            """;

        var result = ObsoleteContractAttributeRemover.Remove(contracts, [Interface]);

        result.Should().Be(contracts);
    }

    [TestMethod]
    public void Removes_Obsolete_Attribute_When_Warning_Pragmas_Are_Present()
    {
        const string contracts = """
            #pragma warning disable 612
            namespace TestNamespace
            {
                [System.Obsolete("use E")]
                public partial class Used
                {
                }
            }
            #pragma warning restore 612
            """;

        var result = ObsoleteContractAttributeRemover.Remove(contracts, [Interface]);

        result.Should().NotContain("[System.Obsolete(\"use E\")]");
        result.Should().Contain("#pragma warning disable 612");
        result.Should().Contain("#pragma warning restore 612");
        result.Should().Contain("public partial class Used");
    }

    [TestMethod]
    [DataRow("#pragma warning disable CS8618")]
    [DataRow("#region Obsolete")]
    public void Keeps_Multiline_Obsolete_Attribute_Containing_Directive(string directive)
    {
        var contracts = $$"""
            namespace TestNamespace
            {
                [System.Obsolete(
            {{directive}}
                    "use E")]
                public partial class Used
                {
                }
            }
            """;

        var result = ObsoleteContractAttributeRemover.Remove(contracts, [Interface]);

        result.Should().Be(contracts);
    }

    [TestMethod]
    public void Returns_Contracts_Unchanged_Without_Interfaces()
    {
        ObsoleteContractAttributeRemover.Remove(Contracts, []).Should().Be(Contracts);
    }

    [TestMethod]
    public void Handles_Crlf_Line_Endings()
    {
        var contracts = Contracts.Replace("\r\n", "\n").Replace("\n", "\r\n");

        var result = ObsoleteContractAttributeRemover.Remove(contracts, [Interface]);

        result.Should().NotContain("[System.Obsolete(\"use E\")]");
        result.Should().Contain("[System.Obsolete]\r\n    public partial class Unused");
        result.Should().Contain("\"14.7.1.0\")]\r\n    public partial class Used\r\n");
    }

    [TestMethod]
    public void Does_Not_Remove_Obsolete_Attribute_Text_Inside_String_Literals()
    {
        const string contracts = """
            namespace TestNamespace
            {
                public enum Kind
                {
                    [System.Runtime.Serialization.EnumMember(Value = @")] A = 0 } /*]
                public class Task
                [System.Obsolete(")]
                    [System.Runtime.Serialization.EnumMember(Value = @")] A = 0 } /*]
                public class Task
                [System.Obsolete(")]
                    A = 0,
                }
            }
            """;
        const string interfaceCode = "public interface IApi { Task<Kind> Get(); }";

        var result = ObsoleteContractAttributeRemover.Remove(contracts, [interfaceCode]);

        result.Should().Be(contracts);
    }
}
