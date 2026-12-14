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
        _body.Add(new Border
        {
            Padding = new Thickness(12, 10),
            BackgroundColor = isWarning ? Color.FromArgb("#321D2B") : Color.FromArgb("#13263B"),
            Stroke = isWarning ? Color.FromArgb("#77404D") : Color.FromArgb("#25486E"),
            StrokeShape = new RoundRectangle { CornerRadius = 10 },
            Content = new Label
            {
                Text = text,
                FontSize = 12,
                TextColor = isWarning ? Color.FromArgb("#FCA5A5") : Color.FromArgb("#C5D6EB"),
                LineBreakMode = LineBreakMode.WordWrap,
            },
        });
    }

    protected void AddStaticRow(string title, string subtitle, string meta, string? iconKey = null)
    {
        FlushMetricGrid();
        var textStack = new VerticalStackLayout
        {
            Spacing = 3,
            Children =
            {
                new Label { Text = title, FontSize = 13, FontAttributes = FontAttributes.Bold, TextColor = Colors.White },
                new Label { Text = subtitle, FontSize = 11, TextColor = Color.FromArgb("#91A3BC") },
                new Label { Text = meta, FontSize = 10, TextColor = Color.FromArgb("#60A5FA") },
            },
        };
        var grid = new Grid
        {
            ColumnDefinitions = { new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star) },
            ColumnSpacing = 11,
            Children = { NativeIcons.Badge(iconKey ?? NativeIcons.ForRoute(_mode), Color.FromArgb("#8CC4FF"), Color.FromArgb("#172F4C"), 17, 10), textStack },
        };
        Grid.SetColumn(textStack, 1);
        _body.Add(new Border
        {
            Padding = 12,
            BackgroundColor = Color.FromArgb("#111C2D"),
            Stroke = Color.FromArgb("#273B55"),
            StrokeShape = new RoundRectangle { CornerRadius = 10 },
            Content = grid,
        });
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
                new Label { Text = title, FontSize = 14, FontAttributes = FontAttributes.Bold, TextColor = Colors.White },
                new Label { Text = subtitle, FontSize = 11, TextColor = Color.FromArgb("#91A3BC"), LineBreakMode = LineBreakMode.WordWrap },
                new Label { Text = meta, FontSize = 10, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#60A5FA") },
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
            BackgroundColor = Color.FromArgb("#111C2D"),
            Stroke = Color.FromArgb("#273B55"),
            StrokeShape = new RoundRectangle { CornerRadius = 11 },
            Content = grid,
        };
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
            card.BackgroundColor = Color.FromArgb("#172A42");
            card.Stroke = Color.FromArgb("#3B5D84");
        };
        pointer.PointerExited += (_, _) =>
        {
            card.BackgroundColor = Color.FromArgb("#111C2D");
            card.Stroke = Color.FromArgb("#273B55");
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
        _body.Add(new Border
        {
            Padding = 12,
            BackgroundColor = Color.FromArgb("#111C2D"),
            Stroke = Color.FromArgb("#273B55"),
            StrokeShape = new RoundRectangle { CornerRadius = 10 },
            Content = new VerticalStackLayout
            {
                Spacing = 7,
                Children =
                {
                    new Label { Text = label, FontSize = 11, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#B9C9DE") },
                    control,
                },
            },
        });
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
