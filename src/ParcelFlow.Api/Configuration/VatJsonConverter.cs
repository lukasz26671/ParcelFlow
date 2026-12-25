using System.Text.Json;
using System.Text.Json.Serialization;
using ParcelFlow.Domain.Entities.Orders;

namespace ParcelFlow.Api.Configuration;

/// <summary>Serializes <see cref="Vat"/> as its percentage number.</summary>
internal sealed class VatJsonConverter : JsonConverter<Vat>
{
    public override Vat Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Number &&
            reader.TryGetInt32(out var value) &&
            value is 0 or 5 or 8 or 23)
        {
            return Vat.FromValue(value);
        }

        throw new JsonException("Unsupported VAT rate.");
    }

    public override void Write(Utf8JsonWriter writer, Vat value, JsonSerializerOptions options) =>
        writer.WriteNumberValue(value.Value);
}
