using System.ComponentModel;

namespace ParcelFlow.Domain.Entities.Shipments;

public enum ShipmentStatus
{
    [Description("Utworzona")]
    Created = 0,

    [Description("Przekazana")]
    HandedOver = 1,

    [Description("W drodze")]
    InTransit = 2,

    [Description("Dostarczona")]
    Delivered = 3,

    [Description("Zwrócona")]
    Returned = 4,

    [Description("Anulowana")]
    Cancelled = 5
}
