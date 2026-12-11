namespace ParcelFlow.Application.Authorization;

/// <summary>Stable permission identifiers enforced by API policies (not UI-only).</summary>
public static class Permissions
{
    public const string OrdersRead = "Orders.Read";
    public const string OrdersCreate = "Orders.Create";
    public const string PackagesRead = "Packages.Read";
    public const string PackagesPack = "Packages.Pack";
    public const string PackagesLabelPrint = "Packages.Label.Print";
    public const string SortationRead = "Sortation.Read";
    public const string SortationAssign = "Sortation.Assign";
    public const string ShipmentsRead = "Shipments.Read";
    public const string ShipmentsCreate = "Shipments.Create";
    public const string ShipmentsSimulate = "Shipments.Simulate";
    public const string IncidentsRead = "Incidents.Read";
    public const string IncidentsCreate = "Incidents.Create";
    public const string IncidentsResolve = "Incidents.Resolve";
    public const string ReportsRead = "Reports.Read";
    public const string UsersRead = "Users.Read";
    public const string UsersManage = "Users.Manage";
    public const string SystemRead = "System.Read";
    public const string SettingsManage = "Settings.Manage";

    public static IReadOnlyList<string> All { get; } =
    [
        OrdersRead,
        OrdersCreate,
        PackagesRead,
        PackagesPack,
        PackagesLabelPrint,
        SortationRead,
        SortationAssign,
        ShipmentsRead,
        ShipmentsCreate,
        ShipmentsSimulate,
        IncidentsRead,
        IncidentsCreate,
        IncidentsResolve,
        ReportsRead,
        UsersRead,
        UsersManage,
        SystemRead,
        SettingsManage,
    ];
}
