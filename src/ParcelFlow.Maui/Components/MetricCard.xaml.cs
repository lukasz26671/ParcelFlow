using Microsoft.Maui.Controls;

namespace ParcelFlow.Maui.Components;

public partial class MetricCard : ContentView
{
    public static readonly BindableProperty CaptionProperty =
        BindableProperty.Create(nameof(Caption), typeof(string), typeof(MetricCard), string.Empty);

    public static readonly BindableProperty ValueProperty =
        BindableProperty.Create(nameof(Value), typeof(string), typeof(MetricCard), string.Empty);

    public static readonly BindableProperty IconGlyphProperty =
        BindableProperty.Create(nameof(IconGlyph), typeof(string), typeof(MetricCard), Icons.Glyph("chart"));

    public string Caption { get => (string)GetValue(CaptionProperty); set => SetValue(CaptionProperty, value); }
    public string Value { get => (string)GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    public string IconGlyph { get => (string)GetValue(IconGlyphProperty); set => SetValue(IconGlyphProperty, value); }

    public MetricCard()
    {
        InitializeComponent();
    }

    public MetricCard(string caption, string value, string iconKey) : this()
    {
        Caption = caption;
        Value = value;
        IconGlyph = Icons.Glyph(iconKey);
    }
}
