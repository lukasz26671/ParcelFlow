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
        if (session.Permissions.Contains("Users.Manage", StringComparer.OrdinalIgnoreCase))
            return "//operations/dashboard-section/dashboard";
        if (session.Permissions.Contains("Reports.Read", StringComparer.OrdinalIgnoreCase) &&
            session.Permissions.Contains("Incidents.Resolve", StringComparer.OrdinalIgnoreCase))
            return "//workstations/supervisor-section/supervisor";
        if (session.Permissions.Contains("Packages.Pack", StringComparer.OrdinalIgnoreCase))
            return "//workstations/packing-workstation-section/packing-workstation";
        if (session.Permissions.Contains("Sortation.Assign", StringComparer.OrdinalIgnoreCase))
            return "//workstations/sorting-workstation-section/sorting-workstation";
        if (session.Permissions.Contains("Shipments.Create", StringComparer.OrdinalIgnoreCase))
            return "//workstations/shipping-workstation-section/shipping-workstation";
        if (session.Permissions.Contains("Orders.Read", StringComparer.OrdinalIgnoreCase))
            return "//operations/dashboard-section/dashboard";
        return "//workstations/work-section/work";
    }

    private void BuildNavigation(bool checkPermissions)
    {
        Items.Clear();

        AddGroup("Operacje", "operations",
        [
            new("dashboard", "Pulpit", "/", "dashboard", () => new MainPage(_api, _session)),
            new("orders", "Zamówienia", "/orders", "orders", () => new NativeResourcePage("orders", _api, _session)),
            new("customers", "Klienci", "/customers", "customers", () => new NativeResourcePage("customers", _api, _session)),
            new("products", "Produkty", "/products", "products", () => new NativeResourcePage("products", _api, _session)),
            new("packages", "Paczki", "/packages", "packages", () => new NativeResourcePage("packages", _api, _session)),
            new("packing", "Pakowanie", "/packing", "packing", () => new NativeToolsPage("packing-workstation", _api, _session)),
            new("shipments", "Wysyłki", "/shipments", "shipments", () => new NativeResourcePage("shipments", _api, _session)),
            new("exceptions", "Incydenty", "/exceptions", "exceptions", () => new NativeResourcePage("exceptions", _api, _session)),
            new("conveyors", "Sortownia", "/conveyors", "conveyors", () => new NativeResourcePage("conveyors", _api, _session)),
        ], checkPermissions);

        AddGroup("Stanowiska", "workstations",
        [
            new("work", "Obszar pracy", "/work", "work", () => new NativeToolsPage("work", _api, _session)),
            new("packing-workstation", "Stanowisko pakowania", "/work/packing", "packing", () => new NativeToolsPage("packing-workstation", _api, _session)),
            new("sorting-workstation", "Stanowisko sortowania", "/work/sorting", "conveyors", () => new NativeToolsPage("sorting-workstation", _api, _session)),
            new("shipping-workstation", "Stanowisko wysyłek", "/work/shipping", "shipments", () => new NativeToolsPage("shipping-workstation", _api, _session)),
            new("supervisor", "Nadzór", "/work/supervisor", "supervisor", () => new NativeToolsPage("supervisor", _api, _session)),
            new("simulator", "Symulator wysyłek", "/work/shipping-simulator", "simulator", () => new NativeToolsPage("simulator", _api, _session)),
        ], checkPermissions);

        AddGroup("Narzędzia", "tools",
        [
            new("reports", "Raporty", "/reports", "reports", () => new NativeToolsPage("reports", _api, _session)),
            new("system", "System", "/system", "system", () => new NativeToolsPage("system", _api, _session)),
            new("settings", "Ustawienia", "/settings", "settings", () => new NativeToolsPage("settings", _api, _session)),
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
                Icon = NativeIcons.Source(entry.Icon, Color.FromArgb("#9FB2CE"), 18),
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
