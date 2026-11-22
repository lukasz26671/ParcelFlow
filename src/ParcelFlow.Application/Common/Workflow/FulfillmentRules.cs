using ParcelFlow.Domain.Entities;

namespace ParcelFlow.Application.Common.Workflow;

/** Allowed status transitions for pack → sort → ship. */
public static class FulfillmentRules
{
    public static bool CanPackOrder(OrderStatus status) =>
        status is OrderStatus.Received or OrderStatus.Packing;

    /** Only freshly packed packages enter the sorter; after assign they become ReadyForHandover. */
    public static bool CanSortPackage(PackageStatus status) =>
        status is PackageStatus.Packed or PackageStatus.Created;

    /** Shipment requires completed sorting (ReadyForHandover) — no pack→ship shortcut. */
    public static bool CanShipPackage(PackageStatus status) =>
        status is PackageStatus.ReadyForHandover;

    public static string PackOrderBlockedReason(OrderStatus status) => status switch
    {
        OrderStatus.Packed => "Order is already fully packed.",
        OrderStatus.Shipped => "Order was already shipped.",
        OrderStatus.Cancelled => "Order is cancelled.",
        _ => $"Order status '{status}' does not allow packing.",
    };

    public static string SortPackageBlockedReason(PackageStatus status) => status switch
    {
        PackageStatus.ReadyForHandover => "Package already left sorting (ready for handover).",
        PackageStatus.Shipped => "Package was already shipped.",
        PackageStatus.Exception => "Package is in exception state.",
        _ => $"Package status '{status}' does not allow sorting.",
    };

    public static string ShipPackageBlockedReason(PackageStatus status) => status switch
    {
        PackageStatus.Created => "Package is not packed yet.",
        PackageStatus.Packed or PackageStatus.Sorting =>
            "Package must pass sorting (ReadyForHandover) before shipment.",
        PackageStatus.Shipped => "Package was already shipped.",
        PackageStatus.Exception => "Package is in exception state.",
        _ => $"Package status '{status}' does not allow creating a shipment.",
    };
}
