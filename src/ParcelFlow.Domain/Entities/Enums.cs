namespace ParcelFlow.Domain.Entities;

public enum ConveyorLineStatus
{
    Offline = 0,
    Idle = 1,
    Running = 2,
    Faulted = 3
}

public enum OrderStatus
{
    Received = 0,
    Packing = 1,
    Packed = 2,
    Shipped = 3,
    Cancelled = 4
}

public enum PackageStatus
{
    Created = 0,
    Packed = 1,
    Sorting = 2,
    ReadyForHandover = 3,
    Shipped = 4,
    Exception = 5
}

public enum ShipmentStatus
{
    Created = 0,
    HandedOver = 1,
    InTransit = 2,
    Delivered = 3,
    Returned = 4,
    Cancelled = 5
}

public enum ShipmentEventType
{
    Created = 0,
    HandedOver = 1,
    InTransit = 2,
    Delivered = 3,
    Exception = 4,
    Cancelled = 5
}

public enum ExceptionCaseStatus
{
    Open = 0,
    InProgress = 1,
    Resolved = 2,
    Cancelled = 3
}
