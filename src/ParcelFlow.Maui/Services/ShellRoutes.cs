namespace ParcelFlow.Maui.Services;

public static class ShellRoutes
{
    public const string Root = "//app";

    public const string Dashboard = "//app/dashboard-section/dashboard";
    public const string Orders = "//app/orders-section/orders";
    public const string Customers = "//app/customers-section/customers";
    public const string Products = "//app/products-section/products";
    public const string Packages = "//app/packages-section/packages";
    public const string Packing = "//app/packing-section/packing";
    public const string Shipments = "//app/shipments-section/shipments";
    public const string Exceptions = "//app/exceptions-section/exceptions";
    public const string Conveyors = "//app/conveyors-section/conveyors";
    public const string Work = "//app/work-section/work";
    public const string PackingWorkstation = "//app/packing-workstation-section/packing-workstation";
    public const string SortingWorkstation = "//app/sorting-workstation-section/sorting-workstation";
    public const string ShippingWorkstation = "//app/shipping-workstation-section/shipping-workstation";
    public const string Supervisor = "//app/supervisor-section/supervisor";
    public const string Simulator = "//app/simulator-section/simulator";
    public const string Reports = "//app/reports-section/reports";
    public const string System = "//app/system-section/system";
    public const string ReferenceData = "//app/reference-data-section/reference-data";
    public const string Settings = "//app/settings-section/settings";

    public const string PathRoot = "/";
    public const string PathOrders = "/orders";
    public const string PathCustomers = "/customers";
    public const string PathProducts = "/products";
    public const string PathPackages = "/packages";
    public const string PathPacking = "/packing";
    public const string PathWorkPacking = "/work/packing";
    public const string PathWorkSorting = "/work/sorting";
    public const string PathConveyors = "/conveyors";
    public const string PathWorkShipping = "/work/shipping";
    public const string PathShipments = "/shipments";
    public const string PathWorkSimulator = "/work/shipping-simulator";
    public const string PathExceptions = "/exceptions";
    public const string PathReports = "/reports";
    public const string PathSystem = "/system";
    public const string PathReferenceData = "/reference-data";
    public const string PathWorkSupervisor = "/work/supervisor";
    public const string PathWork = "/work";
    public const string PathSettings = "/settings";

    public static string ForResource(ResourceKind kind) => kind switch
    {
        ResourceKind.Customers => Customers,
        ResourceKind.Products => Products,
        ResourceKind.Orders => Orders,
        ResourceKind.Packages => Packages,
        ResourceKind.Shipments => Shipments,
        ResourceKind.Exceptions => Exceptions,
        ResourceKind.Conveyors => Conveyors,
        _ => Dashboard,
    };
}
