using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Domain.Entities;

public sealed class Shipment
{
    public ShipmentId Id { get; set; }
    public required string TrackingNumber { get; set; }
    public PackageId PackageId { get; set; }
    public CarrierId CarrierId { get; set; }
    public SortingZoneId? SortingZoneId { get; set; }
    public ShipmentStatus Status { get; set; } = ShipmentStatus.Created;
    public DateTimeOffset? ShippedAtUtc { get; set; }
    public DateTimeOffset? DeliveredAtUtc { get; set; }
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public Package Package { get; set; } = null!;
    public Carrier Carrier { get; set; } = null!;
    public SortingZone? SortingZone { get; set; }
    public ICollection<ShipmentEvent> Events { get; set; } = new List<ShipmentEvent>();
    public ICollection<ExceptionCase> ExceptionCases { get; set; } = new List<ExceptionCase>();
}
