using ParcelFlow.Domain.Entities.Dictionaries;

namespace ParcelFlow.Domain.Entities.Shipments;

public static class ShipmentStatuses
{
    public static readonly ShipmentStatus[] Active =
    [
        ShipmentStatus.Created,
        ShipmentStatus.HandedOver,
        ShipmentStatus.InTransit,
    ];

    public static string SqlActiveFilter =>
        $"[StatusId] IN ({string.Join(", ", Active.Select(status => DictionaryItemIds.For(status).Value))})";
}
