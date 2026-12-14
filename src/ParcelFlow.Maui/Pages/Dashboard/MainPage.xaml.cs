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

        NativeIcons.Apply(OrdersButton, "orders");
        NativeIcons.Apply(PackingButton, "packing");
        NativeIcons.Apply(RefreshButton, "refresh");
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
            var number = NativeJson.GetText(order, "orderNumber");
            var statusText = NativeJson.GetText(order, "status", string.Empty);
            var (statusBackground, statusForeground) = GetStatusColors(statusText);

            var main = new VerticalStackLayout
            {
                Spacing = 4,
                VerticalOptions = LayoutOptions.Center,
                Children =
                {
                    new Label
                    {
                        Text = number,
                        FontAttributes = FontAttributes.Bold,
                        FontSize = 13,
                        TextColor = Colors.White,
                    },
                    new Label
                    {
                        Text = NativeJson.GetText(order, "customerName") + "  ·  " +
                            NativeJson.FormatDate(NativeJson.GetText(order, "orderedAtUtc")),
                        FontSize = 11,
                        TextColor = Color.FromArgb("#91A3BC"),
                    },
                },
            };

            var status = new Label
            {
                Text = NativeStatusLabel.Translate(statusText),
                FontSize = 10,
                FontAttributes = FontAttributes.Bold,
                TextColor = statusForeground,
            };
            var statusPill = new Border
            {
                Padding = new Thickness(8, 4),
                BackgroundColor = statusBackground,
                Stroke = Colors.Transparent,
                StrokeShape = new RoundRectangle { CornerRadius = 20 },
                Content = status,
                HorizontalOptions = LayoutOptions.End,
            };
            var side = new VerticalStackLayout
            {
                Spacing = 5,
                HorizontalOptions = LayoutOptions.End,
                VerticalOptions = LayoutOptions.Center,
                Children =
                {
                    statusPill,
                    new Label
                    {
                        Text = NativeJson.FormatMoney(NativeJson.GetText(order, "totalAmount")),
                        FontSize = 12,
                        FontAttributes = FontAttributes.Bold,
                        TextColor = Colors.White,
                        HorizontalTextAlignment = TextAlignment.End,
                    },
                },
            };

            var line = new Grid
            {
                Padding = new Thickness(0, 10),
                ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) },
                ColumnSpacing = 12,
                Children = { main, side },
            };
            Grid.SetColumn(side, 1);
            RecentOrdersLayout.Children.Add(line);
            RecentOrdersLayout.Children.Add(new BoxView { HeightRequest = 1, Color = Color.FromArgb("#24364D") });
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
            var name = NativeJson.GetText(customer, "name");
            var initial = string.IsNullOrWhiteSpace(name) || name == "—"
                ? "?"
                : name[..1].ToUpperInvariant();
            var active = NativeJson.GetText(customer, "isActive", "false") == "true";
            var details = new VerticalStackLayout
            {
                Spacing = 3,
                VerticalOptions = LayoutOptions.Center,
                Children =
                {
                    new Label
                    {
                        Text = name,
                        FontAttributes = FontAttributes.Bold,
                        FontSize = 12,
                        TextColor = Colors.White,
                        LineBreakMode = LineBreakMode.TailTruncation,
                    },
                    new Label
                    {
                        Text = NativeJson.GetText(customer, "code") + "  ·  " + (active ? "Aktywny" : "Nieaktywny"),
                        FontSize = 10,
                        TextColor = active ? Color.FromArgb("#6EE7B7") : Color.FromArgb("#94A3B8"),
                    },
                },
            };
            var avatar = new Border
            {
                WidthRequest = 34,
                HeightRequest = 34,
                Padding = 0,
                BackgroundColor = Color.FromArgb("#163D3A"),
                Stroke = Color.FromArgb("#27675C"),
                StrokeShape = new RoundRectangle { CornerRadius = 10 },
                Content = new Label
                {
                    Text = initial,
                    FontAttributes = FontAttributes.Bold,
                    FontSize = 13,
                    TextColor = Color.FromArgb("#6EE7B7"),
                    HorizontalTextAlignment = TextAlignment.Center,
                    VerticalTextAlignment = TextAlignment.Center,
                },
            };
            var line = new Grid
            {
                Padding = new Thickness(0, 9),
                ColumnDefinitions = { new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star) },
                ColumnSpacing = 10,
                Children = { avatar, details },
            };
            Grid.SetColumn(details, 1);
            RecentCustomersLayout.Children.Add(line);
            RecentCustomersLayout.Children.Add(new BoxView { HeightRequest = 1, Color = Color.FromArgb("#24364D") });
        }
    }

    private static (Color Background, Color Foreground) GetStatusColors(string status) =>
        status switch
        {
            "Received" or "Packed" or "Delivered" or "Resolved" =>
                (Color.FromArgb("#153C34"), Color.FromArgb("#6EE7B7")),
            "Packing" or "InTransit" or "HandedOver" or "InProgress" =>
                (Color.FromArgb("#183453"), Color.FromArgb("#93C5FD")),
            "Returned" or "Faulted" =>
                (Color.FromArgb("#3A2028"), Color.FromArgb("#FCA5A5")),
            _ => (Color.FromArgb("#273448"), Color.FromArgb("#CBD5E1")),
        };

    private static Label EmptyLabel(string text) => new()
    {
        Text = text,
        FontSize = 12,
        TextColor = Color.FromArgb("#91A3BC"),
        Padding = new Thickness(0, 8),
    };
}
