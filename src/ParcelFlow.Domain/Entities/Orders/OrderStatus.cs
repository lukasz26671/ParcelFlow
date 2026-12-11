namespace ParcelFlow.Domain.Entities.Orders;

public enum OrderStatus
{
    Received = 0,
    Packing = 1,
    Packed = 2,
    Shipped = 3,
    Cancelled = 4
}
