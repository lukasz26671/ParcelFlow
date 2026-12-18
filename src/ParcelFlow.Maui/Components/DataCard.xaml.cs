using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace ParcelFlow.Maui.Components;

public partial class DataCard : ContentView
{
    public static readonly BindableProperty TitleProperty =
        BindableProperty.Create(nameof(Title), typeof(string), typeof(DataCard), string.Empty);

    public static readonly BindableProperty SubtitleProperty =
        BindableProperty.Create(nameof(Subtitle), typeof(string), typeof(DataCard), string.Empty);

    public static readonly BindableProperty MetaProperty =
        BindableProperty.Create(nameof(Meta), typeof(string), typeof(DataCard), string.Empty);

    public static readonly BindableProperty IconGlyphProperty =
        BindableProperty.Create(nameof(IconGlyph), typeof(string), typeof(DataCard), Icons.Glyph("work"));

    public static readonly BindableProperty IsInteractiveProperty =
        BindableProperty.Create(nameof(IsInteractive), typeof(bool), typeof(DataCard), false,
            propertyChanged: OnInteractiveChanged);

    public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string Subtitle { get => (string)GetValue(SubtitleProperty); set => SetValue(SubtitleProperty, value); }
    public string Meta { get => (string)GetValue(MetaProperty); set => SetValue(MetaProperty, value); }
    public string IconGlyph { get => (string)GetValue(IconGlyphProperty); set => SetValue(IconGlyphProperty, value); }
    public bool IsInteractive { get => (bool)GetValue(IsInteractiveProperty); set => SetValue(IsInteractiveProperty, value); }

    public event EventHandler? Clicked;

    public DataCard()
    {
        InitializeComponent();
        var pointer = new PointerGestureRecognizer();
        pointer.PointerEntered += (_, _) => SetHovered(true);
        pointer.PointerExited += (_, _) => SetHovered(false);
        CardRoot.GestureRecognizers.Add(pointer);
    }

    public DataCard(
        string title,
        string subtitle,
        string meta,
        string iconKey,
        bool isInteractive = false) : this()
    {
        Title = title;
        Subtitle = subtitle;
        Meta = meta;
        IconGlyph = Icons.Glyph(iconKey);
        IsInteractive = isInteractive;
    }

    private static void OnInteractiveChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var card = (DataCard)bindable;
        var active = newValue is true;
        card.ArrowLabel.IsVisible = active;
        card.CardRoot.StrokeThickness = active ? 1.2 : 1;
    }

    private void OnTapped(object? sender, TappedEventArgs e)
    {
        if (IsInteractive)
        {
            Clicked?.Invoke(this, EventArgs.Empty);
        }
    }

    private void SetHovered(bool hovered)
    {
        if (!IsInteractive) return;
        CardRoot.BackgroundColor = ThemeColor(hovered ? "AppSelection" : "AppSurface");
        CardRoot.Stroke = ThemeColor(hovered ? "AppAccent" : "AppBorder");
    }

    private static Color ThemeColor(string key)
    {
        if (Application.Current?.Resources.TryGetValue(key, out var value) == true && value is Color color)
            return color;
        return Colors.Transparent;
    }
}
