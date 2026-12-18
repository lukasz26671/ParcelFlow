using System.ComponentModel;

namespace ParcelFlow.Maui.Models;

public enum ResourceKind
{
    [Description("customers")]
    Customers,

    [Description("products")]
    Products,

    [Description("orders")]
    Orders,

    [Description("packages")]
    Packages,

    [Description("shipments")]
    Shipments,

    [Description("exceptions")]
    Exceptions,

    [Description("conveyors")]
    Conveyors,
}
