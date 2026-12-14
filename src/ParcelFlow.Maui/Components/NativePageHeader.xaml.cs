using Microsoft.Maui.Controls;

namespace ParcelFlow.Maui;

public partial class NativePageHeader : ContentView
{
    public static readonly BindableProperty EyebrowProperty =
        BindableProperty.Create(nameof(Eyebrow), typeof(string), typeof(NativePageHeader), string.Empty);

    public static readonly BindableProperty TitleProperty =
        BindableProperty.Create(nameof(Title), typeof(string), typeof(NativePageHeader), string.Empty);

    public static readonly BindableProperty SubtitleProperty =
        BindableProperty.Create(nameof(Subtitle), typeof(string), typeof(NativePageHeader), string.Empty);

    public static readonly BindableProperty IconGlyphProperty =
        BindableProperty.Create(nameof(IconGlyph), typeof(string), typeof(NativePageHeader), NativeIcons.Glyph("work"));

    public string Eyebrow { get => (string)GetValue(EyebrowProperty); set => SetValue(EyebrowProperty, value); }
    public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string Subtitle { get => (string)GetValue(SubtitleProperty); set => SetValue(SubtitleProperty, value); }
    public string IconGlyph { get => (string)GetValue(IconGlyphProperty); set => SetValue(IconGlyphProperty, value); }

    public NativePageHeader()
    {
        InitializeComponent();
    }

    public NativePageHeader(string eyebrow, string title, string subtitle, string iconKey) : this()
    {
        Eyebrow = eyebrow;
        Title = title;
        Subtitle = subtitle;
        IconGlyph = NativeIcons.Glyph(iconKey);
    }

    public void SetContent(string eyebrow, string title, string subtitle, string iconKey)
    {
        Eyebrow = eyebrow;
        Title = title;
        Subtitle = subtitle;
        IconGlyph = NativeIcons.Glyph(iconKey);
    }
}
