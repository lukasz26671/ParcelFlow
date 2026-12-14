using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace ParcelFlow.Maui;

public partial class NativeStatusBadge : ContentView
{
    public static readonly BindableProperty TextProperty =
        BindableProperty.Create(nameof(Text), typeof(string), typeof(NativeStatusBadge), string.Empty,
            propertyChanged: OnTextChanged);

    public string Text { get => (string)GetValue(TextProperty); set => SetValue(TextProperty, value); }

    public NativeStatusBadge()
    {
        InitializeComponent();
    }

    public NativeStatusBadge(string bindingPath) : this()
    {
        if (!string.IsNullOrWhiteSpace(bindingPath))
        {
            StatusLabel.SetBinding(Label.TextProperty, bindingPath);
        }
    }

    private static void OnTextChanged(BindableObject bindable, object oldValue, object newValue)
    {
        ((NativeStatusBadge)bindable).ApplyStatusStyle(newValue?.ToString() ?? string.Empty);
    }

    private void ApplyStatusStyle(string value)
    {
        var (background, border, foreground) = value switch
        {
            "Aktywny" or "Rozwiązane" or "Dostarczona" or "Spakowane" or "Praca" or "Running" =>
                ("#153C34", "#27675C", "#6EE7B7"),
            "Awaria" or "Zwrócona" or "Nieaktywny" or "Offline" =>
                ("#3A2028", "#77404D", "#FCA5A5"),
            "Otwarte" or "Po terminie" =>
                ("#3B2E19", "#765B2B", "#FCD34D"),
            "W realizacji" or "W transporcie" or "W pakowaniu" or "Przyjęte" or "Przekazana" =>
                ("#183453", "#25486E", "#93C5FD"),
            _ => ("#273448", "#3B4D65", "#CBD5E1"),
        };

        if (Application.Current?.RequestedTheme == AppTheme.Light)
        {
            BadgeBorder.BackgroundColor = Color.FromArgb(value switch
            {
                "Awaria" or "Zwrócona" or "Nieaktywny" or "Offline" => "#FEE2E2",
                "Aktywny" or "Rozwiązane" or "Dostarczona" or "Spakowane" or "Praca" => "#DCFCE7",
                "Otwarte" or "Po terminie" => "#FEF3C7",
                _ => "#EAF2FF",
            });
            BadgeBorder.Stroke = Color.FromArgb(value switch
            {
                "Awaria" or "Zwrócona" or "Nieaktywny" or "Offline" => "#FECACA",
                "Aktywny" or "Rozwiązane" or "Dostarczona" or "Spakowane" or "Praca" => "#BBF7D0",
                "Otwarte" or "Po terminie" => "#FDE68A",
                _ => "#C8DDFB",
            });
            StatusLabel.TextColor = Color.FromArgb(value switch
            {
                "Awaria" or "Zwrócona" or "Nieaktywny" or "Offline" => "#B91C1C",
                "Aktywny" or "Rozwiązane" or "Dostarczona" or "Spakowane" or "Praca" => "#166534",
                "Otwarte" or "Po terminie" => "#92400E",
                _ => "#1D4ED8",
            });
            return;
        }

        BadgeBorder.BackgroundColor = Color.FromArgb(background);
        BadgeBorder.Stroke = Color.FromArgb(border);
        StatusLabel.TextColor = Color.FromArgb(foreground);
    }
}
