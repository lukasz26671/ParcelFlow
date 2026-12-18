namespace ParcelFlow.Maui.Services;

public static class ApiRoutes
{
    public const string Session = "/api/session";
    public const string SessionPersonas = "/api/session/personas";
    public const string Customers = "/api/customers";
    public const string Products = "/api/products";
    public const string ProductCategories = "/api/product-categories";
    public const string Orders = "/api/orders";
    public const string Packages = "/api/packages";
    public const string Shipments = "/api/shipments";
    public const string Exceptions = "/api/exceptions";
    public const string Conveyors = "/api/conveyors";
    public const string ConveyorsSimulateSort = "/api/conveyors/simulate/sort";
    public const string Health = "/health";
    public const string Audit = "/api/audit";
    public const string DocumentNumberSeries = "/api/document-number-series";
    public const string ShipmentSimulationStatus = "/api/shipment-simulation/status";
    public const string ShipmentSimulationStart = "/api/shipment-simulation/start";

    public static string ShipmentSimulationAction(string action) =>
        "/api/shipment-simulation/" + action;

    public static string ExceptionsOpen(int page = 1, int pageSize = 100) =>
        Exceptions + $"?status=Open&page={page}&pageSize={pageSize}";

    public static string ShipmentsRecent(int pageSize = 8) =>
        Shipments + $"?page=1&pageSize={pageSize}&sortBy={JsonFields.TrackingNumber}&sortDir=desc";

    public static class Lookups
    {
        public const string ProductCategories = "/api/lookups/product-categories";
        public const string Customers = "/api/lookups/customers";
        public const string Products = "/api/lookups/products";
        public const string PackageTypes = "/api/lookups/package-types";
        public const string PackingStations = "/api/lookups/packing-stations";
        public const string Employees = "/api/lookups/employees";
        public const string Packages = "/api/lookups/packages";
        public const string Carriers = "/api/lookups/carriers";
        public const string SortingZones = "/api/lookups/sorting-zones";
        public const string ExceptionReasons = "/api/lookups/exception-reasons";
        public const string DictionaryItems = "/api/lookups/dictionary-items";
        public const string Shipments = "/api/lookups/shipments";
    }

    public static string Order(string id) => Orders + "/" + Uri.EscapeDataString(id);
    public static string Package(string id) => Packages + "/" + Uri.EscapeDataString(id);
    public static string PackageLabel(string id) => Package(id) + "/label.pdf";
    public static string Shipment(string id) => Shipments + "/" + Uri.EscapeDataString(id);
    public static string Exception(string id) => Exceptions + "/" + Uri.EscapeDataString(id);
    public static string ExceptionResolve(string id) => Exception(id) + "/resolve";
    public static string ConveyorStatus(string id) => Conveyors + "/" + Uri.EscapeDataString(id) + "/status";
    public static string OrdersPage(int page, int pageSize, string sortBy, string sortDir, string? status = null)
    {
        var query = $"page={page}&pageSize={pageSize}&sortBy={Uri.EscapeDataString(sortBy)}&sortDir={Uri.EscapeDataString(sortDir)}";
        if (!string.IsNullOrWhiteSpace(status))
            query += "&status=" + Uri.EscapeDataString(status);
        return Orders + "?" + query;
    }
}
