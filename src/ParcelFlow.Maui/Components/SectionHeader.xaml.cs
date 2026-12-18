using Microsoft.Maui.Controls;

namespace ParcelFlow.Maui.Components;

public partial class SectionHeader : ContentView
{
    public static readonly BindableProperty TitleProperty =
        BindableProperty.Create(nameof(Title), typeof(string), typeof(SectionHeader), string.Empty);

    public static readonly BindableProperty SubtitleProperty =
        BindableProperty.Create(nameof(Subtitle), typeof(string), typeof(SectionHeader), string.Empty);

    public static readonly BindableProperty IconGlyphProperty =
        BindableProperty.Create(nameof(IconGlyph), typeof(string), typeof(SectionHeader), Icons.Glyph("work"));

    public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string Subtitle { get => (string)GetValue(SubtitleProperty); set => SetValue(SubtitleProperty, value); }
    public string IconGlyph { get => (string)GetValue(IconGlyphProperty); set => SetValue(IconGlyphProperty, value); }

    public SectionHeader()
    {
        InitializeComponent();
    }

    public SectionHeader(string title, string subtitle, string iconKey) : this()
    {
        Title = title;
        Subtitle = subtitle;
        IconGlyph = Icons.Glyph(iconKey);
    }
}
