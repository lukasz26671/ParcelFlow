using System.Text.Json.Nodes;
using ParcelFlow.Domain.Entities.Exceptions;
using ParcelFlow.Domain.Entities.Orders;
using ParcelFlow.Domain.Entities.Packages;
using ParcelFlow.Domain.Entities.Shipments;
using ParcelFlow.Domain.Entities.Warehouse;
using ParcelFlow.Domain.Fulfillment;

namespace ParcelFlow.Maui.Services;

public static class WorkflowGuards
{
    public static bool CanResolveException(string? status) =>
        Enum.TryParse<ExceptionCaseStatus>(status, ignoreCase: true, out var value) &&
        value is ExceptionCaseStatus.Open or ExceptionCaseStatus.InProgress;

    public static bool CanAssignSortingOnLine(string? status) =>
        Enum.TryParse<ConveyorLineStatus>(status, ignoreCase: true, out var value) &&
        value is ConveyorLineStatus.Idle or ConveyorLineStatus.Running;

    public static bool CanPackOrder(string? status) =>
        Enum.TryParse<OrderStatus>(status, ignoreCase: true, out var value) &&
        FulfillmentRules.CanPackOrder(value);

    public static bool CanSortPackage(string? status) =>
        Enum.TryParse<PackageStatus>(status, ignoreCase: true, out var value) &&
        FulfillmentRules.CanSortPackage(value);

    public static bool CanShipPackage(string? status) =>
        Enum.TryParse<PackageStatus>(status, ignoreCase: true, out var value) &&
        FulfillmentRules.CanShipPackage(value);

    public static bool IsTerminalShipment(string? status) =>
        Enum.TryParse<ShipmentStatus>(status, ignoreCase: true, out var value) &&
        value is ShipmentStatus.Delivered or ShipmentStatus.Returned or ShipmentStatus.Cancelled;

    public static bool IsSortablePackage(JsonObject package) =>
        CanSortPackage(Json.GetText(package, JsonFields.Status, string.Empty));

    public static bool IsShippablePackage(JsonObject package)
    {
        if (string.Equals(
                Json.GetText(package, JsonFields.HasActiveShipment, "false"),
                "true",
                StringComparison.OrdinalIgnoreCase))
            return false;

        return CanShipPackage(Json.GetText(package, JsonFields.Status, string.Empty));
    }
}
