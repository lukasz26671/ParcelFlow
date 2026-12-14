using System.Globalization;
using System.Text.Json.Nodes;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Controls;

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
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await RefreshDashboardAsync();
    }

    private async void OnRefreshClicked(object? sender, EventArgs e) =>
        await RefreshDashboardAsync();

    private async Task RefreshDashboardAsync()
    {
        if (_loading) return;
        _loading = true;
        FeedbackLabel.Text = "Pobieranie danych z API...";
        FeedbackLabel.TextColor = Color.FromArgb("#94A3B8");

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

            RenderRecentOrders(summary["recentOrders"] as JsonArray);
            RenderRecentCustomers(summary["recentCustomers"] as JsonArray);

            FeedbackLabel.Text = "Dane pobrane z ParcelFlow API · " + DateTime.Now.ToString("HH:mm");
            FeedbackLabel.TextColor = Color.FromArgb("#4ADE80");
        }
        catch (Exception exception)
        {
            FeedbackLabel.Text = "Nie udało się pobrać pulpitu: " + exception.GetBaseException().Message;
            FeedbackLabel.TextColor = Color.FromArgb("#FCA5A5");
        }
        finally
        {
            _loading = false;
        }
    }

    private void RenderRecentOrders(JsonArray? orders)
    {
        RecentOrdersLayout.Children.Clear();
        if (orders is null || orders.Count == 0)
        {
            RecentOrdersLayout.Children.Add(EmptyLabel("Brak zamówień."));
            return;
        }

        foreach (var order in orders.OfType<JsonObject>())
        {
            var line = new Grid
            {
                Padding = new Thickness(0, 9),
                ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) },
                ColumnSpacing = 10,
            };

            var main = new VerticalStackLayout { Spacing = 3 };
            main.Children.Add(new Label
            {
                Text = NativeJson.GetText(order, "orderNumber"),
                FontAttributes = FontAttributes.Bold,
                FontSize = 13,
                TextColor = Colors.White,
            });
            main.Children.Add(new Label
            {
                Text = NativeJson.GetText(order, "customerName") + " · " +
                    NativeJson.FormatDate(NativeJson.GetText(order, "orderedAtUtc")),
                FontSize = 11,
                TextColor = Color.FromArgb("#94A3B8"),
            });

            var side = new VerticalStackLayout { Spacing = 3, HorizontalOptions = LayoutOptions.End };
            side.Children.Add(new Label
            {
                Text = NativeStatusLabel.Translate(NativeJson.GetText(order, "status", string.Empty)),
                FontSize = 11,
                TextColor = Color.FromArgb("#60A5FA"),
                HorizontalTextAlignment = TextAlignment.End,
            });
            side.Children.Add(new Label
            {
                Text = NativeJson.FormatMoney(NativeJson.GetText(order, "totalAmount")),
                FontSize = 12,
                FontAttributes = FontAttributes.Bold,
                TextColor = Colors.White,
                HorizontalTextAlignment = TextAlignment.End,
            });

            line.Add(main);
            line.Add(side, 1);
            RecentOrdersLayout.Children.Add(line);
            RecentOrdersLayout.Children.Add(new BoxView { HeightRequest = 1, Color = Color.FromArgb("#263449") });
        }
    }

    private void RenderRecentCustomers(JsonArray? customers)
    {
        RecentCustomersLayout.Children.Clear();
        if (customers is null || customers.Count == 0)
        {
            RecentCustomersLayout.Children.Add(EmptyLabel("Brak klientów."));
            return;
        }

        foreach (var customer in customers.OfType<JsonObject>())
        {
            var line = new VerticalStackLayout { Padding = new Thickness(0, 9), Spacing = 3 };
            line.Children.Add(new Label
            {
                Text = NativeJson.GetText(customer, "name"),
                FontAttributes = FontAttributes.Bold,
                FontSize = 13,
                TextColor = Colors.White,
            });
            line.Children.Add(new Label
            {
                Text = NativeJson.GetText(customer, "code") + " · " +
                    (NativeJson.GetText(customer, "isActive", "false") == "true" ? "Aktywny" : "Nieaktywny"),
                FontSize = 11,
                TextColor = Color.FromArgb("#94A3B8"),
            });
            RecentCustomersLayout.Children.Add(line);
            RecentCustomersLayout.Children.Add(new BoxView { HeightRequest = 1, Color = Color.FromArgb("#263449") });
        }
    }

    private static Label EmptyLabel(string text) => new()
    {
        Text = text,
        FontSize = 12,
        TextColor = Color.FromArgb("#94A3B8"),
    };
}
