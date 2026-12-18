using ParcelFlow.Common;
using ParcelFlow.Domain.Entities.Exceptions;
using ParcelFlow.Domain.Entities.Orders;
using ParcelFlow.Domain.Entities.Packages;
using ParcelFlow.Domain.Entities.Shipments;
using ParcelFlow.Domain.Entities.Warehouse;

namespace ParcelFlow.Maui.Services;

public static class StatusLabel
{
    public static string Translate(string status, ResourceKind? kind = null)
    {
        if (string.IsNullOrWhiteSpace(status))
            return status;

        if (string.Equals(status, "true", StringComparison.OrdinalIgnoreCase))
            return "Aktywny";
        if (string.Equals(status, "false", StringComparison.OrdinalIgnoreCase))
            return "Nieaktywny";

        return kind switch
        {
            ResourceKind.Orders when Enum.TryParse<OrderStatus>(status, true, out var order) =>
                order.GetDisplayName(),
            ResourceKind.Packages when Enum.TryParse<PackageStatus>(status, true, out var package) =>
                package.GetDisplayName(),
            ResourceKind.Shipments when Enum.TryParse<ShipmentStatus>(status, true, out var shipment) =>
                shipment.GetDisplayName(),
            ResourceKind.Exceptions when Enum.TryParse<ExceptionCaseStatus>(status, true, out var exception) =>
                exception.GetDisplayName(),
            ResourceKind.Conveyors when Enum.TryParse<ConveyorLineStatus>(status, true, out var conveyor) =>
                conveyor.GetDisplayName(),
            _ => TranslateAny(status),
        };
    }

    private static string TranslateAny(string status)
    {
        if (Enum.TryParse<OrderStatus>(status, true, out var order))
            return order.GetDisplayName();
        if (Enum.TryParse<PackageStatus>(status, true, out var package))
            return package.GetDisplayName();
        if (Enum.TryParse<ShipmentStatus>(status, true, out var shipment))
            return shipment.GetDisplayName();
        if (Enum.TryParse<ExceptionCaseStatus>(status, true, out var exception))
            return exception.GetDisplayName();
        if (Enum.TryParse<ConveyorLineStatus>(status, true, out var conveyor))
            return conveyor.GetDisplayName();
        return status;
    }
}
