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
            BuildNavigation(checkPermissions: true);
            if (navigateToDefault)
            {
                var route = GetDefaultRoute(session);
                await GoToAsync(route);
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
        if (session.Permissions.Contains("Users.Manage", StringComparer.OrdinalIgnoreCase))
            return "//operations/operations-section/dashboard";
        if (session.Permissions.Contains("Reports.Read", StringComparer.OrdinalIgnoreCase) &&
            session.Permissions.Contains("Incidents.Resolve", StringComparer.OrdinalIgnoreCase))
            return "//workstations/workstations-section/supervisor";
        if (session.Permissions.Contains("Packages.Pack", StringComparer.OrdinalIgnoreCase))
            return "//workstations/workstations-section/packing-workstation";
        if (session.Permissions.Contains("Sortation.Assign", StringComparer.OrdinalIgnoreCase))
            return "//workstations/workstations-section/sorting-workstation";
        if (session.Permissions.Contains("Shipments.Create", StringComparer.OrdinalIgnoreCase))
            return "//workstations/workstations-section/shipping-workstation";
        if (session.Permissions.Contains("Orders.Read", StringComparer.OrdinalIgnoreCase))
            return "//operations/operations-section/dashboard";
        return "//workstations/workstations-section/work";
    }

    private void BuildNavigation(bool checkPermissions)
    {
        Items.Clear();

        AddGroup("Operacje", "operations",
        [
            new("dashboard", "Pulpit", "/", () => new MainPage(_api, _session)),
            new("orders", "Zamówienia", "/orders", () => new NativeResourcePage("orders", _api, _session)),
            new("customers", "Klienci", "/customers", () => new NativeResourcePage("customers", _api, _session)),
            new("products", "Produkty", "/products", () => new NativeResourcePage("products", _api, _session)),
            new("packages", "Paczki", "/packages", () => new NativeResourcePage("packages", _api, _session)),
            new("packing", "Pakowanie", "/packing", () => new NativeToolsPage("packing-workstation", _api, _session)),
            new("shipments", "Wysyłki", "/shipments", () => new NativeResourcePage("shipments", _api, _session)),
            new("exceptions", "Incydenty", "/exceptions", () => new NativeResourcePage("exceptions", _api, _session)),
            new("conveyors", "Sortownia", "/conveyors", () => new NativeResourcePage("conveyors", _api, _session)),
        ], checkPermissions);

        AddGroup("Stanowiska", "workstations",
        [
            new("work", "Obszar pracy", "/work", () => new NativeToolsPage("work", _api, _session)),
            new("packing-workstation", "Stanowisko pakowania", "/work/packing", () => new NativeToolsPage("packing-workstation", _api, _session)),
            new("sorting-workstation", "Stanowisko sortowania", "/work/sorting", () => new NativeToolsPage("sorting-workstation", _api, _session)),
            new("shipping-workstation", "Stanowisko wysyłek", "/work/shipping", () => new NativeToolsPage("shipping-workstation", _api, _session)),
            new("supervisor", "Nadzór", "/work/supervisor", () => new NativeToolsPage("supervisor", _api, _session)),
            new("simulator", "Symulator wysyłek", "/work/shipping-simulator", () => new NativeToolsPage("simulator", _api, _session)),
        ], checkPermissions);

        AddGroup("Narzędzia", "tools",
        [
            new("reports", "Raporty", "/reports", () => new NativeToolsPage("reports", _api, _session)),
            new("system", "System", "/system", () => new NativeToolsPage("system", _api, _session)),
            new("settings", "Ustawienia", "/settings", () => new NativeToolsPage("settings", _api, _session)),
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

        var section = new ShellSection
        {
            Title = title,
            Route = route + "-section",
        };

        foreach (var entry in visible)
        {
            section.Items.Add(new ShellContent
            {
                Title = entry.Title,
                Route = entry.Route,
                ContentTemplate = new DataTemplate(() => entry.CreatePage()),
            });
        }

        item.Items.Add(section);
        Items.Add(item);
    }

    private sealed record NavigationEntry(
        string Route,
        string Title,
        string Path,
        Func<Page> CreatePage);
}
