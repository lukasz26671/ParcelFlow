using Microsoft.Maui.Controls;

namespace ParcelFlow.Maui.Components;

public partial class PageHeader : ContentView
{
    public static readonly BindableProperty EyebrowProperty =
        BindableProperty.Create(nameof(Eyebrow), typeof(string), typeof(PageHeader), string.Empty);

    public static readonly BindableProperty TitleProperty =
        BindableProperty.Create(nameof(Title), typeof(string), typeof(PageHeader), string.Empty);

    public static readonly BindableProperty SubtitleProperty =
        BindableProperty.Create(nameof(Subtitle), typeof(string), typeof(PageHeader), string.Empty);

    public static readonly BindableProperty IconGlyphProperty =
        BindableProperty.Create(nameof(IconGlyph), typeof(string), typeof(PageHeader), Icons.Glyph("work"));

    public string Eyebrow { get => (string)GetValue(EyebrowProperty); set => SetValue(EyebrowProperty, value); }
    public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string Subtitle { get => (string)GetValue(SubtitleProperty); set => SetValue(SubtitleProperty, value); }
    public string IconGlyph { get => (string)GetValue(IconGlyphProperty); set => SetValue(IconGlyphProperty, value); }

    public PageHeader()
    {
        InitializeComponent();
    }

    public PageHeader(string eyebrow, string title, string subtitle, AppIcon icon) : this()
    {
        SetContent(eyebrow, title, subtitle, icon);
    }

    public PageHeader(string eyebrow, string title, string subtitle, string iconKey) : this()
    {
        SetContent(eyebrow, title, subtitle, iconKey);
    }

    public void SetContent(string eyebrow, string title, string subtitle, AppIcon icon) =>
        SetContent(eyebrow, title, subtitle, Icons.Key(icon));

    public void SetContent(string eyebrow, string title, string subtitle, string iconKey)
    {
        Eyebrow = eyebrow;
        Title = title;
        Subtitle = subtitle;
        IconGlyph = Icons.Glyph(iconKey);
    }
}
