using Microsoft.Maui.Controls;

namespace ParcelFlow.Maui.Components;

public partial class DetailField : ContentView
{
    public static readonly BindableProperty CaptionProperty =
        BindableProperty.Create(nameof(Caption), typeof(string), typeof(DetailField), string.Empty);

    public static readonly BindableProperty ValueProperty =
        BindableProperty.Create(nameof(Value), typeof(string), typeof(DetailField), string.Empty);

    public static readonly BindableProperty IconGlyphProperty =
        BindableProperty.Create(nameof(IconGlyph), typeof(string), typeof(DetailField), Icons.Glyph("open"));

    public string Caption { get => (string)GetValue(CaptionProperty); set => SetValue(CaptionProperty, value); }
    public string Value { get => (string)GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    public string IconGlyph { get => (string)GetValue(IconGlyphProperty); set => SetValue(IconGlyphProperty, value); }

    public DetailField()
    {
        InitializeComponent();
    }

    public DetailField(string caption, string value, string iconKey) : this()
    {
        Caption = caption;
        Value = value;
        IconGlyph = Icons.Glyph(iconKey);
    }
}
