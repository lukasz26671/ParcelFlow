namespace ParcelFlow.Maui;

public partial class AppShell : Shell
{
    private readonly ParcelFlowApiClient _api;
    private readonly NativeSessionService _session;
    private bool _refreshing;

    public AppShell(ParcelFlowApiClient api, NativeSessionService session)
    {
        InitializeComponent();
        _api = api;
        _session = session;

        BuildNavigation(checkPermissions: false);
        Loaded += async (_, _) => await RefreshNavigationAsync(navigateToDefault: true);
    }

    public async Task RefreshNavigationAsync(bool navigateToDefault = false)
    {
        if (_refreshing) return;
        _refreshing = true;
        try
        {
            var session = await _session.RefreshAsync();
            FlyoutSessionLabel.Text = string.IsNullOrWhiteSpace(session.DisplayName)
                ? "Native desktop client"
                : session.DisplayName + (string.IsNullOrWhiteSpace(session.JobTitle) ? string.Empty : " · " + session.JobTitle);
            BuildNavigation(checkPermissions: true);
            if (navigateToDefault)
            {
                await GoToAsync(GetDefaultRoute(session));
            }
        }
        catch
        {
            BuildNavigation(checkPermissions: false);
        }
        finally
        {
            _refreshing = false;
        }
    }

    private static string GetDefaultRoute(NativeSession session)
    {
        var permissions = new HashSet<string>(session.Permissions, StringComparer.OrdinalIgnoreCase);
        var canUseSupervisor =
            permissions.Contains("Orders.Read") &&
            permissions.Contains("Incidents.Read") &&
            permissions.Contains("Shipments.Read") &&
            permissions.Contains("Sortation.Read") &&
            (permissions.Contains("Packages.Read") || permissions.Contains("Shipments.Create"));

        if (canUseSupervisor)
            return "//workstations/supervisor-section/supervisor";
        if (permissions.Contains("Orders.Read") && permissions.Contains("Packages.Pack"))
            return "//workstations/packing-workstation-section/packing-workstation";
        if (permissions.Contains("Sortation.Read") || permissions.Contains("Sortation.Assign"))
            return "//workstations/sorting-workstation-section/sorting-workstation";
        if (permissions.Contains("Shipments.Create"))
            return "//workstations/shipping-workstation-section/shipping-workstation";
        if (permissions.Contains("Orders.Read"))
            return "//operations/dashboard-section/dashboard";
        if (permissions.Contains("Shipments.Simulate"))
            return "//workstations/simulator-section/simulator";
        if (permissions.Contains("Reports.Read"))
            return "//tools/reports-section/reports";
        if (permissions.Contains("System.Read"))
            return "//tools/system-section/system";

        return "//tools/settings-section/settings";
    }

    private void BuildNavigation(bool checkPermissions)
    {
        Items.Clear();

        AddGroup("Operacje", "operations",
        [
            new("dashboard", "Pulpit", "/", "dashboard", () => new MainPage(_api, _session)),
            new("orders", "Zamówienia", "/orders", "orders", () => new OrdersPage(_api, _session)),
            new("customers", "Klienci", "/customers", "customers", () => new CustomersPage(_api, _session)),
            new("products", "Produkty", "/products", "products", () => new ProductsPage(_api, _session)),
            new("packages", "Paczki", "/packages", "packages", () => new PackagesPage(_api, _session)),
            new("packing", "Pakowanie", "/packing", "packing", () => new PackingWorkstationPage(_api, _session)),
            new("shipments", "Wysyłki", "/shipments", "shipments", () => new ShipmentsPage(_api, _session)),
            new("exceptions", "Incydenty", "/exceptions", "exceptions", () => new ExceptionsPage(_api, _session)),
            new("conveyors", "Sortownia", "/conveyors", "conveyors", () => new ConveyorsPage(_api, _session)),
        ], checkPermissions);

        AddGroup("Stanowiska", "workstations",
        [
            new("work", "Obszar pracy", "/work", "work", () => new WorkspacesPage(_api, _session)),
            new("packing-workstation", "Stanowisko pakowania", "/work/packing", "packing", () => new PackingWorkstationPage(_api, _session)),
            new("sorting-workstation", "Stanowisko sortowania", "/work/sorting", "conveyors", () => new SortingWorkstationPage(_api, _session)),
            new("shipping-workstation", "Stanowisko wysyłek", "/work/shipping", "shipments", () => new ShippingWorkstationPage(_api, _session)),
            new("supervisor", "Nadzór", "/work/supervisor", "supervisor", () => new SupervisorPage(_api, _session)),
            new("simulator", "Symulator wysyłek", "/work/shipping-simulator", "simulator", () => new ShipmentSimulatorPage(_api, _session)),
        ], checkPermissions);

        AddGroup("Narzędzia", "tools",
        [
            new("reports", "Raporty", "/reports", "reports", () => new ReportsPage(_api, _session)),
            new("system", "System", "/system", "system", () => new SystemStatusPage(_api, _session)),
            new("settings", "Ustawienia", "/settings", "settings", () => new SettingsPage(_api, _session)),
        ], checkPermissions);
    }

    private void AddGroup(
        string title,
        string route,
        IReadOnlyList<NavigationEntry> entries,
        bool checkPermissions)
    {
        var visible = checkPermissions
            ? entries.Where(entry => _session.CanAccess(entry.Path)).ToArray()
            : entries.ToArray();

        if (visible.Length == 0) return;

        var item = new FlyoutItem
        {
            Title = title,
            Route = route,
            FlyoutDisplayOptions = FlyoutDisplayOptions.AsMultipleItems,
        };

        foreach (var entry in visible)
        {
            var section = new ShellSection
            {
                Title = entry.Title,
                Route = entry.Route + "-section",
                Icon = NativeIcons.Source(entry.Icon, size: 18),
            };
            section.Items.Add(new ShellContent
            {
                Title = entry.Title,
                Route = entry.Route,
                Icon = NativeIcons.Source(entry.Icon, Color.FromArgb("#9FB2CE"), 18),
                ContentTemplate = new DataTemplate(() => entry.CreatePage()),
            });
            item.Items.Add(section);
        }

                Items.Add(item);
    }

    private sealed record NavigationEntry(
        string Route,
        string Title,
        string Path,
        string Icon,
        Func<Page> CreatePage);
}
