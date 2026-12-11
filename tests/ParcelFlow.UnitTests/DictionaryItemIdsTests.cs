using ParcelFlow.Domain.Entities.Dictionaries;
using ParcelFlow.Domain.Entities.Orders;
using ParcelFlow.Domain.Entities.Packages;
using ParcelFlow.Domain.Entities.Shipments;

namespace ParcelFlow.UnitTests;

public sealed class DictionaryItemIdsTests
{
    [Fact]
    public void For_and_ToEnum_round_trip_via_reflection_prefixes()
    {
        Assert.Equal(1000, DictionaryItemIds.For(OrderStatus.Received).Value);
        Assert.Equal(OrderStatus.Received, DictionaryItemIds.ToEnum<OrderStatus>(1000));

        Assert.Equal(2000, DictionaryItemIds.For(PackageStatus.Created).Value);
        Assert.Equal(3001, DictionaryItemIds.For(ShipmentStatus.HandedOver).Value);
        Assert.Equal(ShipmentStatus.HandedOver, DictionaryItemIds.ToEnum<ShipmentStatus>(3001));
    }

    [Fact]
    public void Catalog_is_built_from_registered_enums()
    {
        Assert.Equal(
            DictionaryRegistrations.All.Sum(registration => Enum.GetValues(registration.EnumType).Length),
            DictionaryCatalog.All.Count);

        var received = Assert.Single(
            DictionaryCatalog.All,
            item => item.DictionaryType == DictionaryTypes.OrderStatus && item.Code == nameof(OrderStatus.Received));
        Assert.Equal(1000, received.Id.Value);
        Assert.Equal("Przyjęte", received.Name);
    }
}
