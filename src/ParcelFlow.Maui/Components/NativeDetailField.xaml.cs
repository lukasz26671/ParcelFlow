using Microsoft.Maui.Controls;

namespace ParcelFlow.Maui;

public partial class NativeDetailField : ContentView
{
    public static readonly BindableProperty CaptionProperty =
        BindableProperty.Create(nameof(Caption), typeof(string), typeof(NativeDetailField), string.Empty);

    public static readonly BindableProperty ValueProperty =
        BindableProperty.Create(nameof(Value), typeof(string), typeof(NativeDetailField), string.Empty);

    public static readonly BindableProperty IconGlyphProperty =
        BindableProperty.Create(nameof(IconGlyph), typeof(string), typeof(NativeDetailField), NativeIcons.Glyph("open"));

    public string Caption { get => (string)GetValue(CaptionProperty); set => SetValue(CaptionProperty, value); }
    public string Value { get => (string)GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    public string IconGlyph { get => (string)GetValue(IconGlyphProperty); set => SetValue(IconGlyphProperty, value); }

    public NativeDetailField()
    {
        InitializeComponent();
    }

    public NativeDetailField(string caption, string value, string iconKey) : this()
    {
        Caption = caption;
        Value = value;
        IconGlyph = NativeIcons.Glyph(iconKey);
    }
}
