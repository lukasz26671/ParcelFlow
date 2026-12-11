using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Orders;
using ParcelFlow.Domain.Entities.Packages;

namespace ParcelFlow.Domain.Fulfillment;

/** State machine pack -> sort -> ship */
public static class FulfillmentRules
{
    public static bool CanPackOrder(OrderStatus status) =>
        status is OrderStatus.Received or OrderStatus.Packing;

    /** Only fresh packages can enter sorter, after assign they become ReadyForHandover */
    public static bool CanSortPackage(PackageStatus status) =>
        status is PackageStatus.Packed or PackageStatus.Created;

    /** Shipment requires completed sorting (ReadyForHandover) */
    public static bool CanShipPackage(PackageStatus status) =>
        status is PackageStatus.ReadyForHandover;

    public static string PackOrderBlockedReason(OrderStatus status) => status switch
    {
        OrderStatus.Packed => "Zamówienie jest już w pełni spakowane.",
        OrderStatus.Shipped => "Zamówienie zostało już wysłane.",
        OrderStatus.Cancelled => "Zamówienie jest anulowane.",
        _ => $"Status zamówienia '{status}' nie pozwala na pakowanie.",
    };

    public static string SortPackageBlockedReason(PackageStatus status) => status switch
    {
        PackageStatus.ReadyForHandover => "Paczka opuściła już sortowanie (gotowa do przekazania).",
        PackageStatus.Shipped => "Paczka została już wysłana.",
        PackageStatus.Exception => "Paczka jest w stanie wyjątku.",
        _ => $"Status paczki '{status}' nie pozwala na sortowanie.",
    };

    public static string ShipPackageBlockedReason(PackageStatus status) => status switch
    {
        PackageStatus.Created => "Paczka nie jest jeszcze spakowana.",
        PackageStatus.Packed or PackageStatus.Sorting => "Paczka musi przejść sortowanie przed wysyłką.",
        PackageStatus.Shipped => "Paczka została już wysłana.",
        PackageStatus.Exception => "Paczka jest w stanie wyjątku.",
        _ => $"Status paczki '{status}' nie pozwala na utworzenie wysyłki.",
    };
}
