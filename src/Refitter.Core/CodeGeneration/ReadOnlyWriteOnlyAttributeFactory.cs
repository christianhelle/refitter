using NJsonSchema;
using NJsonSchema.CodeGeneration.CSharp;
using NJsonSchema.CodeGeneration.CSharp.Models;

namespace Refitter.Core;

/// <summary>
/// Keeps the OpenAPI direction annotations on a shared DTO. A <c>readOnly</c> property may be deserialized
/// from a response but is not serialized into a request; a <c>writeOnly</c> property is serialized into a
/// request but is not deserialized from a response. See GHSA-qrwx-7j23-j4f3 and GHSA-q3w2-3jj5-8vjf.
/// </summary>
internal sealed class ReadOnlyWriteOnlyAttributeFactory : IPropertyAttributeFactory
{
    private const string WhenWriting =
        "[System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWriting)]";

    private const string WhenReading =
        "[System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenReading)]";

    public IEnumerable<string> CreateAttributes(PropertyModel property, JsonSchemaProperty schema)
    {
        if (schema.IsReadOnly)
            yield return WhenWriting;

        if (schema.IsWriteOnly)
            yield return WhenReading;
    }
}
