using System.Text.Json;
using System.Text.Json.Serialization;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Domain.Serialization;

public sealed class StronglyTypedIdJsonConverter<TId> : JsonConverter<TId>
    where TId : struct, ITypedId<TId>
{
    public override TId Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
        {
            return default;
        }

        if (reader.TokenType == JsonTokenType.String)
        {
            if (TId.TryParse(reader.GetString(), out var fromString))
            {
                return fromString;
            }

            throw new JsonException($"Expected a GUID for {typeof(TId).Name}.");
        }

        if (reader.TokenType == JsonTokenType.None)
        {
            throw new JsonException($"Expected a GUID for {typeof(TId).Name}.");
        }

        return TId.From(reader.GetGuid());
    }

    public override void Write(Utf8JsonWriter writer, TId value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.Value);
}

public sealed class NullableStronglyTypedIdJsonConverter<TId> : JsonConverter<TId?>
    where TId : struct, ITypedId<TId>
{
    public override TId? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
        {
            return null;
        }

        if (reader.TokenType == JsonTokenType.String)
        {
            var raw = reader.GetString();
            if (string.IsNullOrWhiteSpace(raw))
            {
                return null;
            }

            if (!TId.TryParse(raw, out var fromString))
            {
                throw new JsonException($"Expected a GUID for {typeof(TId).Name}.");
            }

            return fromString;
        }

        return TId.From(reader.GetGuid());
    }

    public override void Write(Utf8JsonWriter writer, TId? value, JsonSerializerOptions options)
    {
        if (value is null)
        {
            writer.WriteNullValue();
            return;
        }

        writer.WriteStringValue(value.Value.Value);
    }
}

public sealed class StronglyTypedIdJsonConverterFactory : JsonConverterFactory
{
    public override bool CanConvert(Type typeToConvert)
    {
        var underlying = Nullable.GetUnderlyingType(typeToConvert) ?? typeToConvert;
        return IsStronglyTypedId(underlying);
    }

    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
    {
        var underlying = Nullable.GetUnderlyingType(typeToConvert);
        if (underlying is not null)
        {
            var nullableConverter = typeof(NullableStronglyTypedIdJsonConverter<>).MakeGenericType(underlying);
            return (JsonConverter)Activator.CreateInstance(nullableConverter)!;
        }

        var converterType = typeof(StronglyTypedIdJsonConverter<>).MakeGenericType(typeToConvert);
        return (JsonConverter)Activator.CreateInstance(converterType)!;
    }

    private static bool IsStronglyTypedId(Type type)
    {
        if (!type.IsValueType)
        {
            return false;
        }

        return type.GetInterfaces().Any(i =>
            i.IsGenericType &&
            i.GetGenericTypeDefinition() == typeof(ITypedId<>));
    }
}
