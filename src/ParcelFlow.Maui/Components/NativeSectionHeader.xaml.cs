using Microsoft.Maui.Controls;

namespace ParcelFlow.Maui;

public partial class NativeSectionHeader : ContentView
{
    public static readonly BindableProperty TitleProperty =
        BindableProperty.Create(nameof(Title), typeof(string), typeof(NativeSectionHeader), string.Empty);

    public static readonly BindableProperty SubtitleProperty =
        BindableProperty.Create(nameof(Subtitle), typeof(string), typeof(NativeSectionHeader), string.Empty);

    public static readonly BindableProperty IconGlyphProperty =
        BindableProperty.Create(nameof(IconGlyph), typeof(string), typeof(NativeSectionHeader), NativeIcons.Glyph("work"));

    public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string Subtitle { get => (string)GetValue(SubtitleProperty); set => SetValue(SubtitleProperty, value); }
    public string IconGlyph { get => (string)GetValue(IconGlyphProperty); set => SetValue(IconGlyphProperty, value); }

    public NativeSectionHeader()
    {
        InitializeComponent();
    }

    public NativeSectionHeader(string title, string subtitle, string iconKey) : this()
    {
        Title = title;
        Subtitle = subtitle;
        IconGlyph = NativeIcons.Glyph(iconKey);
    }
}
