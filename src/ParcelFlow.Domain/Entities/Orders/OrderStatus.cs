using System.ComponentModel;

namespace ParcelFlow.Domain.Entities.Orders;

public enum OrderStatus
{
    [Description("Przyjęte")]
    Received = 0,

    [Description("W pakowaniu")]
    Packing = 1,

    [Description("Spakowane")]
    Packed = 2,

    [Description("Wysłane")]
    Shipped = 3,

    [Description("Anulowane")]
    Cancelled = 4
}
