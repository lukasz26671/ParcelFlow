using System.ComponentModel;

namespace ParcelFlow.Domain.Entities.Packages;

public enum PackageStatus
{
    [Description("Utworzona")]
    Created = 0,

    [Description("Spakowana")]
    Packed = 1,

    [Description("Sortowanie")]
    Sorting = 2,

    [Description("Gotowa do przekazania")]
    ReadyForHandover = 3,

    [Description("Wysłana")]
    Shipped = 4,

    [Description("Wyjątek")]
    Exception = 5
}
