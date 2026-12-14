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
        var prefix = value switch
        {
            "Aktywny" or "Rozwiązane" or "Dostarczona" or "Spakowane" or "Praca" or "Running" => "Success",
            "Awaria" or "Zwrócona" or "Nieaktywny" or "Offline" => "Danger",
            "Otwarte" or "Po terminie" => "Warning",
            "W realizacji" or "W transporcie" or "W pakowaniu" or "Przyjęte" or "Przekazana" => "Info",
            _ => "Neutral",
        };

        BadgeBorder.SetDynamicResource(VisualElement.BackgroundColorProperty, "AppStatus" + prefix + "Background");
        BadgeBorder.SetDynamicResource(Border.StrokeProperty, "AppStatus" + prefix + "Border");
        StatusLabel.SetDynamicResource(Label.TextColorProperty, "AppStatus" + prefix + "Text");
    }
}
