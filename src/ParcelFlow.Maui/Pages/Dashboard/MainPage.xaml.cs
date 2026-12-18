using System.Globalization;
using System.Text.Json.Nodes;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace ParcelFlow.Maui.Pages.Dashboard;

public partial class MainPage : ContentPage
{
    private readonly ParcelFlowApiClient _api;
    private readonly SessionService _session;
    private bool _loading;

    public MainPage(ParcelFlowApiClient api, SessionService session)
    {
        InitializeComponent();
        _api = api;
        _session = session;

        Icons.Apply(OrdersButton, AppIcon.Orders);
        Icons.Apply(PackingButton, AppIcon.Packing);
        Icons.Apply(RefreshButton, AppIcon.Refresh);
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
        await Shell.Current.GoToAsync(ShellRoutes.Orders);

    private async void OnCustomersClicked(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync(ShellRoutes.Customers);

    private async void OnPackingClicked(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync(ShellRoutes.PackingWorkstation);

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
            KpiGrid.SetRow(KpiGrid.Children[index], index / kpiColumns);
            KpiGrid.SetColumn(KpiGrid.Children[index], index % kpiColumns);
        }

        var twoPanels = Width >= 980;
        RecentGrid.ColumnDefinitions.Clear();
        RecentGrid.RowDefinitions.Clear();
        if (twoPanels)
        {
            RecentGrid.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(1.55, GridUnitType.Star)));
            RecentGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            RecentGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            RecentGrid.SetRow(RecentGrid.Children[0], 0);
            RecentGrid.SetColumn(RecentGrid.Children[0], 0);
            RecentGrid.SetRow(RecentGrid.Children[1], 0);
            RecentGrid.SetColumn(RecentGrid.Children[1], 1);
        }
        else
        {
            RecentGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            RecentGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            RecentGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            RecentGrid.SetRow(RecentGrid.Children[0], 0);
            RecentGrid.SetColumn(RecentGrid.Children[0], 0);
            RecentGrid.SetRow(RecentGrid.Children[1], 1);
            RecentGrid.SetColumn(RecentGrid.Children[1], 0);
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

            OrdersValueLabel.Text = Json.GetText(summary, "orderCount");
            PendingOrdersLabel.Text = "W toku: " + Json.GetText(summary, "pendingOrderCount");
            CustomersValueLabel.Text = Json.GetText(summary, "customerCount");
            ActiveCustomersLabel.Text = "Aktywni: " + Json.GetText(summary, "activeCustomerCount");
            ProductsValueLabel.Text = Json.GetText(summary, "productCount");
            ActiveProductsLabel.Text = "Aktywne: " + Json.GetText(summary, "activeProductCount");
            OrderValueLabel.Text = Json.FormatMoney(Json.GetText(summary, "orderValueTotal"));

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
            Id = Json.GetText(order, JsonFields.Id, string.Empty),
            OrderNumber = Json.GetText(order, JsonFields.OrderNumber),
            CustomerAndDate = Json.GetText(order, JsonFields.CustomerName) + " · " +
                              Json.FormatDate(Json.GetText(order, JsonFields.OrderedAtUtc)),
            Status = StatusLabel.Translate(Json.GetText(order, JsonFields.Status, string.Empty)),
            Amount = Json.FormatMoney(Json.GetText(order, JsonFields.TotalAmount)),
        }).ToArray() ?? [];

        BindableLayout.SetItemsSource(RecentOrdersLayout, rows);
        RecentOrdersEmptyLabel.IsVisible = rows.Length == 0;
    }

    private void BindRecentCustomers(JsonArray? customers)
    {
        var rows = customers?.OfType<JsonObject>().Select(customer =>
        {
            var name = Json.GetText(customer, JsonFields.Name);
            var active = Json.GetText(customer, JsonFields.IsActive, "false") == "true";
            return new DashboardCustomerRow
            {
                Id = Json.GetText(customer, JsonFields.Id, string.Empty),
                Name = name,
                Code = Json.GetText(customer, JsonFields.Code),
                Initial = string.IsNullOrWhiteSpace(name) || name == "—" ? "?" : name[..1].ToUpperInvariant(),
                Status = active ? "Aktywny" : "Nieaktywny",
            };
        }).ToArray() ?? [];

        BindableLayout.SetItemsSource(RecentCustomersLayout, rows);
        RecentCustomersEmptyLabel.IsVisible = rows.Length == 0;
    }

    private async void OnRecentOrderTapped(object? sender, TappedEventArgs e)
    {
        if (sender is not Element { BindingContext: DashboardOrderRow row } ||
            string.IsNullOrWhiteSpace(row.Id))
            return;

        await ResourceNavigator.OpenAsync(this, ResourceKind.Orders, _api, _session, row.Id, row.OrderNumber);
    }

    private async void OnRecentCustomerTapped(object? sender, TappedEventArgs e)
    {
        if (sender is not Element { BindingContext: DashboardCustomerRow row } ||
            string.IsNullOrWhiteSpace(row.Id))
            return;

        await ResourceNavigator.OpenAsync(this, ResourceKind.Customers, _api, _session, row.Id, row.Name);
    }
}
