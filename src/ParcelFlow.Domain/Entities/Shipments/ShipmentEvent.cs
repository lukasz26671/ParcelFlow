using ParcelFlow.Domain.Entities.Employees;

namespace ParcelFlow.Domain.Entities.Shipments;

public sealed class ShipmentEvent
{
    private ShipmentEvent()
    {
    }

    public ShipmentEventId Id { get; private set; }
    public ShipmentId ShipmentId { get; private set; }
    public EmployeeId? EmployeeId { get; private set; }
    public ShipmentEventType EventType { get; private set; }
    public DateTimeOffset OccurredAtUtc { get; private set; }
    public string? Notes { get; private set; }

    public Shipment Shipment { get; private set; } = null!;
    public Employee? Employee { get; private set; }

    public static ShipmentEvent Create(
        ShipmentId shipmentId,
        ShipmentEventType eventType,
        DateTimeOffset occurredAtUtc,
        string? notes,
        EmployeeId? employeeId = null,
        ShipmentEventId? id = null) =>
        new()
        {
            Id = id ?? ShipmentEventId.New(),
            ShipmentId = shipmentId,
            EmployeeId = employeeId,
            EventType = eventType,
            OccurredAtUtc = occurredAtUtc,
            Notes = notes,
        };
}
