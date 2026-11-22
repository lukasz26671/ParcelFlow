namespace ParcelFlow.Domain.Entities;

public sealed class Shipment
{
    public Guid Id { get; set; }
    public required string TrackingNumber { get; set; }
    public Guid PackageId { get; set; }
    public Guid CarrierId { get; set; }
    public Guid? SortingZoneId { get; set; }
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
