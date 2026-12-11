namespace ParcelFlow.Domain.Entities;

public enum ShipmentStatus
{
    Created = 0,
    HandedOver = 1,
    InTransit = 2,
    Delivered = 3,
    Returned = 4,
    Cancelled = 5
}
