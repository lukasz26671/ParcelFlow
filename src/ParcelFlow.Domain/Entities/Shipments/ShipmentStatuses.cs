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
        $"[Status] IN ({string.Join(", ", Active.Select(status => $"N'{status}'"))})";
}
