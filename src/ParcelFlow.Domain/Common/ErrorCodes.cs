namespace ParcelFlow.Domain.Common;

/// <summary>Stable API machine codes for ProblemDetails <c>code</c>.</summary>
public static class ErrorCodes
{
    public const string ValidationFailed = "validation.failed";
    public const string ResourceNotFound = "resource.not_found";
    public const string ResourceConflict = "resource.conflict";
    public const string BusinessRuleFailed = "business_rule.failed";
    public const string AuthUnauthorized = "auth.unauthorized";
    public const string AuthForbidden = "auth.forbidden";
    public const string SystemUnexpected = "system.unexpected_error";
    public const string HttpTooManyRequests = "http.429";

    public const string PackageNotFound = "package.not_found";
    public const string PackageSortNotAllowed = "package.sort_not_allowed";
    public const string PackageShipNotAllowed = "package.ship_not_allowed";
    public const string PackageNumberConflict = "package.number_conflict";
    public const string PackageWeightExceedsType = "package.weight_exceeds_type";

    public const string PackageTypeNotFound = "package_type.not_found";
    public const string PackageTypeInactive = "package_type.inactive";
    public const string PackingStationNotFound = "packing_station.not_found";
    public const string PackingStationInactive = "packing_station.inactive";
    public const string PackageItemQuantityExceedsOrder = "package_item.quantity_exceeds_order";

    public const string OrderNotFound = "order.not_found";
    public const string OrderPackNotAllowed = "order.pack_not_allowed";
    public const string OrderNumberConflict = "order.number_conflict";
    public const string OrderInvoiceRequiresNip = "order.invoice_requires_nip";
    public const string OrderItemNotFound = "order_item.not_found";
    public const string OrderNotEditable = "order.not_editable";
    public const string OrderItemDuplicate = "order_item.duplicate_product";

    public const string ShipmentNotFound = "shipment.not_found";
    public const string ShipmentTrackingConflict = "shipment.tracking_conflict";
    public const string ShipmentPackageActiveConflict = "shipment.package_active_conflict";
    public const string ShipmentTransitionNotAllowed = "shipment.transition_not_allowed";
    public const string ShipmentSimulationNotFound = "shipment_simulation.not_found";
    public const string ShipmentSimulationConflict = "shipment_simulation.conflict";
    public const string ShipmentSimulationInvalidState = "shipment_simulation.invalid_state";

    public const string ExceptionCaseNotFound = "exception_case.not_found";
    public const string ExceptionCaseAlreadyClosed = "exception_case.already_closed";
    public const string ExceptionCaseNumberConflict = "exception_case.number_conflict";
    public const string ExceptionCasePackageShipmentMismatch = "exception_case.package_shipment_mismatch";
    public const string ExceptionReasonNotFound = "exception_reason.not_found";
    public const string ExceptionReasonInactive = "exception_reason.inactive";

    public const string CustomerNotFound = "customer.not_found";
    public const string CustomerInactive = "customer.inactive";
    public const string CustomerCodeConflict = "customer.code_conflict";

    public const string ProductNotFound = "product.not_found";
    public const string ProductInactive = "product.inactive";
    public const string ProductSkuConflict = "product.sku_conflict";
    public const string ProductCategoryNotFound = "product_category.not_found";
    public const string ProductCategoryCodeConflict = "product_category.code_conflict";

    public const string CarrierNotFound = "carrier.not_found";
    public const string CarrierInactive = "carrier.inactive";
    public const string EmployeeNotFound = "employee.not_found";
    public const string EmployeeInactive = "employee.inactive";
    public const string SortingZoneNotFound = "sorting_zone.not_found";
    public const string ConveyorLineNotFound = "conveyor_line.not_found";
    public const string ConveyorLineUnavailable = "conveyor_line.unavailable";
}
