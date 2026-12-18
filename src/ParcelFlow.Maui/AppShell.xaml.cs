using ParcelFlow.Maui.Pages.Resources;

namespace ParcelFlow.Maui;

public partial class AppShell : Shell
{
    private readonly ParcelFlowApiClient _api;
    private readonly SessionService _session;
    private bool _refreshing;

    public AppShell(ParcelFlowApiClient api, SessionService session)
    {
        InitializeComponent();
        _api = api;
        _session = session;

        BuildNavigation(checkPermissions: false);
        Loaded += async (_, _) => await RefreshNavigationAsync(navigateToDefault: true);
    }

    public async Task RefreshNavigationAsync(bool navigateToDefault = false)
    {
        if (_refreshing)
            return;

        _refreshing = true;
        try
        {
            var session = await _session.RefreshAsync();
            FlyoutSessionLabel.Text = string.IsNullOrWhiteSpace(session.DisplayName)
                ? "Native desktop client"
                : session.DisplayName + (string.IsNullOrWhiteSpace(session.JobTitle) ? string.Empty : " · " + session.JobTitle);

            var previous = CurrentState?.Location?.ToString();
            BuildNavigation(checkPermissions: true);
            if (navigateToDefault)
                await GoToAsync(GetDefaultRoute(session));
            else if (!string.IsNullOrWhiteSpace(previous))
                await GoToAsync(previous);
        }
        catch (Exception)
        {
            BuildNavigation(checkPermissions: false);
        }
        finally
        {
            _refreshing = false;
        }
    }

    private static string GetDefaultRoute(Session session)
    {
        var permissions = new HashSet<string>(session.Permissions, StringComparer.OrdinalIgnoreCase);
        bool Has(string permission) => permissions.Contains(permission);

        var canUseSupervisor =
            Has(AppPermissions.OrdersRead) &&
            Has(AppPermissions.IncidentsRead) &&
            Has(AppPermissions.ShipmentsRead) &&
            Has(AppPermissions.SortationRead) &&
            (Has(AppPermissions.PackagesRead) || Has(AppPermissions.ShipmentsCreate));

        if (canUseSupervisor)
            return ShellRoutes.Supervisor;
        if (Has(AppPermissions.OrdersRead) && Has(AppPermissions.PackagesPack))
            return ShellRoutes.PackingWorkstation;
        if (Has(AppPermissions.SortationRead) || Has(AppPermissions.SortationAssign))
            return ShellRoutes.SortingWorkstation;
        if (Has(AppPermissions.ShipmentsCreate))
            return ShellRoutes.ShippingWorkstation;
        if (Has(AppPermissions.OrdersRead))
            return ShellRoutes.Dashboard;
        if (Has(AppPermissions.ShipmentsSimulate))
            return ShellRoutes.Simulator;
        if (Has(AppPermissions.ReportsRead))
            return ShellRoutes.Reports;
        if (Has(AppPermissions.SystemRead))
            return ShellRoutes.System;

        return ShellRoutes.Settings;
    }

    private void BuildNavigation(bool checkPermissions)
    {
        Items.Clear();

        // One FlyoutItem only: multiple FlyoutItems each keep their own CurrentItem,
        // so WinUI shows several "active" rows after automatic GoToAsync.
        var flyout = new FlyoutItem
        {
            Title = "ParcelFlow",
            Route = "app",
            FlyoutDisplayOptions = FlyoutDisplayOptions.AsMultipleItems,
        };

        AddEntries(flyout,
        (NavigationEntry[])
        [
            new("dashboard", "Pulpit", ShellRoutes.PathRoot, AppIcon.Dashboard, () => new MainPage(_api, _session)),
            new("orders", "Zamówienia", ShellRoutes.PathOrders, AppIcon.Orders, () => new OrdersPage(_api, _session)),
            new("customers", "Klienci", ShellRoutes.PathCustomers, AppIcon.Customers, () => new CustomersPage(_api, _session)),
            new("products", "Produkty", ShellRoutes.PathProducts, AppIcon.Products, () => new ProductsPage(_api, _session)),
            new("packages", "Paczki", ShellRoutes.PathPackages, AppIcon.Packages, () => new PackagesPage(_api, _session)),
            new("packing", "Pakowanie", ShellRoutes.PathPacking, AppIcon.Packing, () => new PackingWorkstationPage(_api, _session)),
            new("shipments", "Wysyłki", ShellRoutes.PathShipments, AppIcon.Shipments, () => new ShipmentsPage(_api, _session)),
            new("exceptions", "Incydenty", ShellRoutes.PathExceptions, AppIcon.Exceptions, () => new ExceptionsPage(_api, _session)),
            new("conveyors", "Sortownia", ShellRoutes.PathConveyors, AppIcon.Conveyors, () => new ConveyorsPage(_api, _session)),
            new("work", "Obszar pracy", ShellRoutes.PathWork, AppIcon.Work, () => new WorkspacesPage(_api, _session)),
            new("packing-workstation", "Stanowisko pakowania", ShellRoutes.PathWorkPacking, AppIcon.Packing, () => new PackingWorkstationPage(_api, _session)),
            new("sorting-workstation", "Stanowisko sortowania", ShellRoutes.PathWorkSorting, AppIcon.Conveyors, () => new SortingWorkstationPage(_api, _session)),
            new("shipping-workstation", "Stanowisko wysyłek", ShellRoutes.PathWorkShipping, AppIcon.Shipments, () => new ShippingWorkstationPage(_api, _session)),
            new("supervisor", "Nadzór", ShellRoutes.PathWorkSupervisor, AppIcon.Supervisor, () => new SupervisorPage(_api, _session)),
            new("simulator", "Symulator wysyłek", ShellRoutes.PathWorkSimulator, AppIcon.Simulator, () => new ShipmentSimulatorPage(_api, _session)),
            new("reports", "Raporty", ShellRoutes.PathReports, AppIcon.Reports, () => new ReportsPage(_api, _session)),
            new("system", "System", ShellRoutes.PathSystem, AppIcon.System, () => new SystemStatusPage(_api, _session)),
            new("settings", "Ustawienia", ShellRoutes.PathSettings, AppIcon.Settings, () => new SettingsPage(_api, _session)),
        ], checkPermissions);

        if (flyout.Items.Count > 0)
            Items.Add(flyout);
    }

    private void AddEntries(
        FlyoutItem flyout,
        IReadOnlyList<NavigationEntry> entries,
        bool checkPermissions)
    {
        var visible = checkPermissions
            ? entries.Where(entry => _session.CanAccess(entry.Path)).ToArray()
            : entries.ToArray();

        foreach (var entry in visible)
        {
            var icon = Icons.Source(entry.Icon, size: 18);
            var glyph = Icons.Glyph(entry.Icon);
            var section = new ShellSection
            {
                Title = entry.Title,
                Route = entry.Route + "-section",
                StyleId = glyph,
                Icon = icon,
                FlyoutIcon = icon,
            };
            section.Items.Add(new ShellContent
            {
                Title = entry.Title,
                Route = entry.Route,
                StyleId = glyph,
                Icon = icon,
                FlyoutIcon = icon,
                ContentTemplate = new DataTemplate(() => entry.CreatePage()),
            });
            flyout.Items.Add(section);
        }
    }

    private sealed record NavigationEntry(
        string Route,
        string Title,
        string Path,
        AppIcon Icon,
        Func<Page> CreatePage);
}
