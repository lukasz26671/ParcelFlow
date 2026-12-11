using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Domain.Entities;

public sealed class ShipmentEvent
{
    public ShipmentEventId Id { get; set; }
    public ShipmentId ShipmentId { get; set; }
    public EmployeeId? EmployeeId { get; set; }
    public ShipmentEventType EventType { get; set; }
    public DateTimeOffset OccurredAtUtc { get; set; }
    public string? Notes { get; set; }

    public Shipment Shipment { get; set; } = null!;
    public Employee? Employee { get; set; }
}
