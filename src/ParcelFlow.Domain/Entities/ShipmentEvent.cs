namespace ParcelFlow.Domain.Entities;

public sealed class ShipmentEvent
{
    public Guid Id { get; set; }
    public Guid ShipmentId { get; set; }
    public Guid? EmployeeId { get; set; }
    public ShipmentEventType EventType { get; set; }
    public DateTimeOffset OccurredAtUtc { get; set; }
    public string? Notes { get; set; }

    public Shipment Shipment { get; set; } = null!;
    public Employee? Employee { get; set; }
}
