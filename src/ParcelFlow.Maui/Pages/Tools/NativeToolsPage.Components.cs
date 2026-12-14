using System.Globalization;
using System.Text.Json.Nodes;
using Microsoft.Maui.Storage;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Controls;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls.Shapes;
using Path = System.IO.Path;

namespace ParcelFlow.Maui;

public abstract partial class NativeToolsPage
{
    private static Label ThemeLabel(string text, double fontSize, bool bold, string resource, LineBreakMode lineBreak = LineBreakMode.NoWrap)
    {
        var label = new Label
        {
            Text = text,
            FontSize = fontSize,
            FontAttributes = bold ? FontAttributes.Bold : FontAttributes.None,
            LineBreakMode = lineBreak,
        };
        label.SetDynamicResource(Label.TextColorProperty, resource);
        return label;
    }

    private static Color ThemeColor(string resource)
    {
        if (Application.Current is not null &&
            Application.Current.Resources.TryGetValue(resource, out var value) &&
            value is Color color)
        {
            return color;
        }

        return Colors.Transparent;
    }

    protected void AddSection(string title, string subtitle)
    {
        FlushMetricGrid();
        var iconName = title.Contains("incydent", StringComparison.OrdinalIgnoreCase) ? "exceptions"
            : title.Contains("pak", StringComparison.OrdinalIgnoreCase) ? "packing"
            : title.Contains("sort", StringComparison.OrdinalIgnoreCase) ? "conveyors"
            : title.Contains("wysy", StringComparison.OrdinalIgnoreCase) ? "shipments"
            : title.Contains("raport", StringComparison.OrdinalIgnoreCase) ? "reports"
            : title.Contains("symul", StringComparison.OrdinalIgnoreCase) ? "simulator"
            : title.Contains("system", StringComparison.OrdinalIgnoreCase) ? "system"
            : title.Contains("ustaw", StringComparison.OrdinalIgnoreCase) ? "settings"
            : title.Contains("połąc", StringComparison.OrdinalIgnoreCase) ? "network"
            : NativeIcons.ForRoute(_mode);
        _body.Add(new NativeSectionHeader(title, subtitle, iconName) { Margin = new Thickness(0, 12, 0, 3) });
    }

    protected void AddMetric(string label, string value)
    {
        if (_metricGrid is null)
        {
            _metricGrid = new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition(new GridLength(1, GridUnitType.Star)),
                    new ColumnDefinition(new GridLength(1, GridUnitType.Star)),
                },
                ColumnSpacing = 10,
                RowSpacing = 10,
            };
            _body.Add(_metricGrid);
        }
        var iconName = label.Contains("zamów", StringComparison.OrdinalIgnoreCase) ? "orders"
            : label.Contains("klient", StringComparison.OrdinalIgnoreCase) ? "customers"
            : label.Contains("produkt", StringComparison.OrdinalIgnoreCase) ? "products"
            : label.Contains("paczk", StringComparison.OrdinalIgnoreCase) ? "packages"
            : label.Contains("incydent", StringComparison.OrdinalIgnoreCase) ? "exceptions"
            : label.Contains("lini", StringComparison.OrdinalIgnoreCase) ? "conveyors"
            : label.Contains("API", StringComparison.OrdinalIgnoreCase) ? "cloud"
            : label.Contains("status", StringComparison.OrdinalIgnoreCase) ? "activity"
            : "chart";
        var card = new NativeMetricCard(label, value, iconName);
        var row = _metricCount / 2;
        var column = _metricCount % 2;
        while (_metricGrid.RowDefinitions.Count <= row)
            _metricGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        _metricGrid.Children.Add(card);
        Grid.SetRow(card, row);
        Grid.SetColumn(card, column);
        _metricCount++;
    }

    protected void AddText(string text, bool isWarning)
    {
        FlushMetricGrid();
        var message = new Label
        {
            Text = text,
            FontSize = 12,
            LineBreakMode = LineBreakMode.WordWrap,
        };
        message.SetDynamicResource(Label.TextColorProperty, isWarning ? "AppDanger" : "AppAccentText");

        var card = new Border
        {
            Padding = new Thickness(12, 10),
            StrokeShape = new RoundRectangle { CornerRadius = 10 },
            Content = message,
        };
        card.SetDynamicResource(VisualElement.BackgroundColorProperty, isWarning ? "AppDangerSurface" : "AppInfoSurface");
        card.SetDynamicResource(Border.StrokeProperty, isWarning ? "AppDangerBorder" : "AppInfoBorder");
        _body.Add(card);
    }

    protected void AddStaticRow(string title, string subtitle, string meta, string? iconKey = null)
    {
        FlushMetricGrid();
        var textStack = new VerticalStackLayout
        {
            Spacing = 3,
            Children =
            {
                ThemeLabel(title, 13, true, "AppText"),
                ThemeLabel(subtitle, 11, false, "AppMuted"),
                ThemeLabel(meta, 10, false, "AppAccent"),
            },
        };
        var grid = new Grid
        {
            ColumnDefinitions = { new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star) },
            ColumnSpacing = 11,
            Children = { NativeIcons.Badge(iconKey ?? NativeIcons.ForRoute(_mode), Color.FromArgb("#8CC4FF"), Color.FromArgb("#172F4C"), 17, 10), textStack },
        };
        Grid.SetColumn(textStack, 1);
        var card = new Border
        {
            Padding = 12,
            StrokeShape = new RoundRectangle { CornerRadius = 10 },
            Content = grid,
        };
        card.SetDynamicResource(VisualElement.BackgroundColorProperty, "AppSurface");
        card.SetDynamicResource(Border.StrokeProperty, "AppBorder");
        _body.Add(card);
    }

    protected void AddRowCard(string title, string subtitle, string meta, Func<Task> onClick, string? iconKey = null)
    {
        FlushMetricGrid();
        var textStack = new VerticalStackLayout
        {
            Spacing = 4,
            VerticalOptions = LayoutOptions.Center,
            Children =
            {
                ThemeLabel(title, 14, true, "AppText"),
                ThemeLabel(subtitle, 11, false, "AppMuted", LineBreakMode.WordWrap),
                ThemeLabel(meta, 10, true, "AppAccent"),
            },
        };
        var arrow = NativeIcons.Label("arrow", Color.FromArgb("#6684A8"), 15);
        var grid = new Grid
        {
            Padding = Preferences.Default.Get("ParcelFlow.Density", "comfortable") == "compact"
                ? new Thickness(10, 8)
                : new Thickness(13),
            ColumnDefinitions = { new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) },
            ColumnSpacing = 12,
            Children =
            {
                NativeIcons.Badge(iconKey ?? NativeIcons.ForRoute(_mode), Color.FromArgb("#8CC4FF"), Color.FromArgb("#172F4C"), 19, 12),
                textStack,
                arrow,
            },
        };
        Grid.SetColumn(textStack, 1);
        Grid.SetColumn(arrow, 2);

        var card = new Border
        {
            StrokeShape = new RoundRectangle { CornerRadius = 11 },
            Content = grid,
        };
        card.SetDynamicResource(VisualElement.BackgroundColorProperty, "AppSurface");
        card.SetDynamicResource(Border.StrokeProperty, "AppBorder");
        var tap = new TapGestureRecognizer();
        tap.Tapped += async (_, _) =>
        {
            try
            {
                await onClick();
            }
            catch (Exception exception)
            {
                await DisplayAlert("Operacja nieudana", exception.GetBaseException().Message, "OK");
            }
        };
        card.GestureRecognizers.Add(tap);
        var pointer = new PointerGestureRecognizer();
        pointer.PointerEntered += (_, _) =>
        {
            card.BackgroundColor = ThemeColor("AppSelection");
            card.Stroke = ThemeColor("AppAccent");
        };
        pointer.PointerExited += (_, _) =>
        {
            card.BackgroundColor = ThemeColor("AppSurface");
            card.Stroke = ThemeColor("AppBorder");
        };
        card.GestureRecognizers.Add(pointer);
        _body.Add(card);
    }

    protected void AddButton(string title, Func<Task> onClick)
    {
        FlushMetricGrid();
        var lower = title.ToLowerInvariant();
        var icon = lower.Contains("start") ? "play"
            : lower.Contains("pauz") ? "pause"
            : lower.Contains("wzn") ? "play"
            : lower.Contains("zatrzy") || lower.Contains("stop") ? "stop"
            : lower.Contains("eksport") || lower.Contains("pobierz") ? "download"
            : lower.Contains("odświe") ? "refresh"
            : lower.Contains("zapisz") ? "check"
            : lower.Contains("ustaw") ? "settings"
            : "arrow";
        var button = new Button { Text = title, HorizontalOptions = LayoutOptions.Start };
        NativeIcons.Apply(button, icon, primary: true);
        button.Clicked += async (_, _) =>
        {
            try
            {
                await onClick();
            }
            catch (Exception exception)
            {
                await DisplayAlert("Błąd", exception.GetBaseException().Message, "OK");
            }
        };
        _body.Add(button);
    }

    protected void AddLabeledControl(string label, View control)
    {
        FlushMetricGrid();
        var caption = ThemeLabel(label, 11, true, "AppText");
        var card = new Border
        {
            Padding = 12,
            StrokeShape = new RoundRectangle { CornerRadius = 10 },
            Content = new VerticalStackLayout { Spacing = 7, Children = { caption, control } },
        };
        card.SetDynamicResource(VisualElement.BackgroundColorProperty, "AppSurface");
        card.SetDynamicResource(Border.StrokeProperty, "AppBorder");
        _body.Add(card);
    }

    private static string TitleFor(string mode) => mode switch
    {
        "work" => "Obszar pracy",
        "packing-workstation" => "Stanowisko pakowania",
        "sorting-workstation" => "Stanowisko sortowania",
        "shipping-workstation" => "Stanowisko wysyłek",
        "supervisor" => "Nadzór",
        "simulator" => "Symulator wysyłek",
        "reports" => "Raporty operacyjne",
        "system" => "System",
        "settings" => "Ustawienia",
        _ => "ParcelFlow",
    };

    private static string DescriptionFor(string mode) => mode switch
    {
        "work" => "Wybierz stanowisko lub obszar zgodnie z uprawnieniami sesji.",
        "packing-workstation" => "Kolejka zamówień, weryfikacja pozycji i tworzenie paczek.",
        "sorting-workstation" => "Status linii sortujących i symulacja przypisania paczek.",
        "shipping-workstation" => "Paczki oczekujące na wysyłkę i tworzenie przesyłek.",
        "supervisor" => "Kolejki operacyjne, incydenty i stan infrastruktury hali.",
        "simulator" => "Kontrola przebiegu symulacji przesyłek po stronie serwera.",
        "reports" => "Realizacja, pakowanie, sortownia i SLA incydentów.",
        "system" => "Stan połączenia, sesja oraz informacje o kliencie.",
        "settings" => "Ustawienia lokalne i konfiguracja sesji demo.",
        _ => string.Empty,
    };
}
