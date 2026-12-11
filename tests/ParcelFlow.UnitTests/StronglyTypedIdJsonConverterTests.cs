using System.Text.Json;
using ParcelFlow.Domain.Ids;
using ParcelFlow.Domain.Serialization;

namespace ParcelFlow.UnitTests;

public sealed class StronglyTypedIdJsonConverterTests
{
    private static readonly JsonSerializerOptions Options = CreateOptions();

    [Fact]
    public void OrderId_round_trips_as_guid_string()
    {
        var id = OrderId.New();
        var json = JsonSerializer.Serialize(id, Options);

        Assert.Equal($"\"{id.Value}\"", json);

        var restored = JsonSerializer.Deserialize<OrderId>(json, Options);
        Assert.Equal(id, restored);
    }

    [Fact]
    public void Nullable_OrderId_reads_guid_string_and_null()
    {
        var id = OrderId.New();
        Assert.Equal(id, JsonSerializer.Deserialize<OrderId?>($"\"{id.Value}\"", Options));
        Assert.Null(JsonSerializer.Deserialize<OrderId?>("null", Options));
    }

    [Fact]
    public void Dto_with_OrderId_accepts_plain_guid_json()
    {
        var id = OrderId.New();
        var dto = JsonSerializer.Deserialize<SampleDto>(
            $$"""{"orderId":"{{id.Value}}","optionalOrderId":null}""",
            Options);

        Assert.NotNull(dto);
        Assert.Equal(id, dto.OrderId);
        Assert.Null(dto.OptionalOrderId);
    }

    private static JsonSerializerOptions CreateOptions()
    {
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        options.Converters.Add(new StronglyTypedIdJsonConverterFactory());
        return options;
    }

    private sealed record SampleDto(OrderId OrderId, OrderId? OptionalOrderId);
}
