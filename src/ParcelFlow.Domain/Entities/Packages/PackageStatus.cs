namespace ParcelFlow.Domain.Entities.Packages;

public enum PackageStatus
{
    Created = 0,
    Packed = 1,
    Sorting = 2,
    ReadyForHandover = 3,
    Shipped = 4,
    Exception = 5
}
