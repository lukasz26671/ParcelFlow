using System.Globalization;
using System.Text.Json.Nodes;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace ParcelFlow.Maui;

public partial class MainPage : ContentPage
{
    private readonly ParcelFlowApiClient _api;
    private readonly NativeSessionService _session;
    private bool _loading;

    public MainPage(ParcelFlowApiClient api, NativeSessionService session)
    {
        InitializeComponent();
        _api = api;
        _session = session;

        NativeIcons.Apply(OrdersButton, "orders");
        NativeIcons.Apply(PackingButton, "packing");
        NativeIcons.Apply(RefreshButton, "refresh");
        SizeChanged += (_, _) => UpdateResponsiveLayout();
        UpdateResponsiveLayout();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await RefreshDashboardAsync();
    }

    private async void OnRefreshClicked(object? sender, EventArgs e) =>
        await RefreshDashboardAsync();

    private async void OnOrdersClicked(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync("//operations/orders-section/orders");

    private async void OnCustomersClicked(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync("//operations/customers-section/customers");

    private async void OnPackingClicked(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync("//workstations/packing-workstation-section/packing-workstation");

    private void UpdateResponsiveLayout()
    {
        if (Width <= 0) return;

        var kpiColumns = Width < 720 ? 1 : Width < 1120 ? 2 : 4;
        KpiGrid.ColumnDefinitions.Clear();
        KpiGrid.RowDefinitions.Clear();
        for (var column = 0; column < kpiColumns; column++)
            KpiGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));

        var kpiRows = (int)Math.Ceiling(KpiGrid.Children.Count / (double)kpiColumns);
        for (var row = 0; row < kpiRows; row++)
            KpiGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));

        for (var index = 0; index < KpiGrid.Children.Count; index++)
        {
            Grid.SetRow(KpiGrid.Children[index], index / kpiColumns);
            Grid.SetColumn(KpiGrid.Children[index], index % kpiColumns);
        }

        var twoPanels = Width >= 980;
        RecentGrid.ColumnDefinitions.Clear();
        RecentGrid.RowDefinitions.Clear();
        if (twoPanels)
        {
            RecentGrid.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(1.55, GridUnitType.Star)));
            RecentGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            RecentGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            Grid.SetRow(RecentGrid.Children[0], 0);
            Grid.SetColumn(RecentGrid.Children[0], 0);
            Grid.SetRow(RecentGrid.Children[1], 0);
            Grid.SetColumn(RecentGrid.Children[1], 1);
        }
        else
        {
            RecentGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            RecentGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            RecentGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            Grid.SetRow(RecentGrid.Children[0], 0);
            Grid.SetColumn(RecentGrid.Children[0], 0);
            Grid.SetRow(RecentGrid.Children[1], 1);
            Grid.SetColumn(RecentGrid.Children[1], 0);
        }
    }

    private async Task RefreshDashboardAsync()
    {
        if (_loading) return;
        _loading = true;
        DashboardLoadingIndicator.IsVisible = true;
        DashboardLoadingIndicator.IsRunning = true;
        RefreshButton.IsEnabled = false;
        FeedbackLabel.Text = "Pobieranie danych z API...";
        FeedbackLabel.SetDynamicResource(Label.TextColorProperty, "AppMuted");

        try
        {
            var session = _session.Current ?? await _session.RefreshAsync();
            GreetingLabel.Text = string.IsNullOrWhiteSpace(session.DisplayName)
                ? "Przegląd operacji logistycznych."
                : session.DisplayName + (string.IsNullOrWhiteSpace(session.JobTitle) ? string.Empty : " · " + session.JobTitle);

            var summary = await _api.GetAsync("/api/dashboard/summary") as JsonObject
                ?? throw new InvalidOperationException("API zwróciło pusty pulpit.");

            OrdersValueLabel.Text = NativeJson.GetText(summary, "orderCount");
            PendingOrdersLabel.Text = "W toku: " + NativeJson.GetText(summary, "pendingOrderCount");
            CustomersValueLabel.Text = NativeJson.GetText(summary, "customerCount");
            ActiveCustomersLabel.Text = "Aktywni: " + NativeJson.GetText(summary, "activeCustomerCount");
            ProductsValueLabel.Text = NativeJson.GetText(summary, "productCount");
            ActiveProductsLabel.Text = "Aktywne: " + NativeJson.GetText(summary, "activeProductCount");
            OrderValueLabel.Text = NativeJson.FormatMoney(NativeJson.GetText(summary, "orderValueTotal"));

            BindRecentOrders(summary["recentOrders"] as JsonArray);
            BindRecentCustomers(summary["recentCustomers"] as JsonArray);

            FeedbackLabel.Text = "Dane pobrane z ParcelFlow API · " + DateTime.Now.ToString("HH:mm");
            FeedbackLabel.SetDynamicResource(Label.TextColorProperty, "AppSuccess");
        }
        catch (Exception exception)
        {
            FeedbackLabel.Text = "Nie udało się pobrać pulpitu: " + exception.GetBaseException().Message;
            FeedbackLabel.SetDynamicResource(Label.TextColorProperty, "AppDanger");
        }
        finally
        {
            _loading = false;
            DashboardLoadingIndicator.IsRunning = false;
            DashboardLoadingIndicator.IsVisible = false;
            RefreshButton.IsEnabled = true;
        }
    }

    private void BindRecentOrders(JsonArray? orders)
    {
        var rows = orders?.OfType<JsonObject>().Select(order => new DashboardOrderRow
        {
            OrderNumber = NativeJson.GetText(order, "orderNumber"),
            CustomerAndDate = NativeJson.GetText(order, "customerName") + " · " +
                              NativeJson.FormatDate(NativeJson.GetText(order, "orderedAtUtc")),
            Status = NativeStatusLabel.Translate(NativeJson.GetText(order, "status", string.Empty)),
            Amount = NativeJson.FormatMoney(NativeJson.GetText(order, "totalAmount")),
        }).ToArray() ?? [];

        BindableLayout.SetItemsSource(RecentOrdersLayout, rows);
        RecentOrdersEmptyLabel.IsVisible = rows.Length == 0;
    }

    private void BindRecentCustomers(JsonArray? customers)
    {
        var rows = customers?.OfType<JsonObject>().Select(customer =>
        {
            var name = NativeJson.GetText(customer, "name");
            var active = NativeJson.GetText(customer, "isActive", "false") == "true";
            return new DashboardCustomerRow
            {
                Name = name,
                Code = NativeJson.GetText(customer, "code"),
                Initial = string.IsNullOrWhiteSpace(name) || name == "—" ? "?" : name[..1].ToUpperInvariant(),
                Status = active ? "Aktywny" : "Nieaktywny",
            };
        }).ToArray() ?? [];

        BindableLayout.SetItemsSource(RecentCustomersLayout, rows);
        RecentCustomersEmptyLabel.IsVisible = rows.Length == 0;
    }
}

public sealed class DashboardOrderRow
{
    public string OrderNumber { get; init; } = string.Empty;
    public string CustomerAndDate { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public string Amount { get; init; } = string.Empty;
}

public sealed class DashboardCustomerRow
{
    public string Name { get; init; } = string.Empty;
    public string Code { get; init; } = string.Empty;
    public string Initial { get; init; } = "?";
    public string Status { get; init; } = string.Empty;
}
