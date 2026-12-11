namespace ParcelFlow.Domain.Entities.Shipments;

public enum ShipmentEventType
{
    Created = 0,
    HandedOver = 1,
    InTransit = 2,
    Delivered = 3,
    Exception = 4,
    Cancelled = 5,
    Returned = 6
}
