using ParcelFlow.Domain.Entities.Exceptions;
using ParcelFlow.Domain.Entities.Orders;
using ParcelFlow.Domain.Entities.Packages;
using ParcelFlow.Domain.Entities.Shipments;
using ParcelFlow.Domain.Entities.Warehouse;

namespace ParcelFlow.Domain.Entities.Dictionaries;

public static class DictionaryRegistrations
{
    public static IReadOnlyList<DictionaryEnumRegistration> All { get; } =
    [
        new(typeof(OrderStatus), DictionaryTypes.OrderStatus, 1000),
        new(typeof(PackageStatus), DictionaryTypes.PackageStatus, 2000),
        new(typeof(ShipmentStatus), DictionaryTypes.ShipmentStatus, 3000),
        new(typeof(ExceptionCaseStatus), DictionaryTypes.ExceptionCaseStatus, 4000),
        new(typeof(ConveyorLineStatus), DictionaryTypes.ConveyorLineStatus, 5000),
    ];

    public static DictionaryEnumRegistration For(Type enumType) =>
        All.FirstOrDefault(registration => registration.EnumType == enumType)
        ?? throw new InvalidOperationException($"Enum '{enumType.Name}' is not registered as a dictionary.");
}
