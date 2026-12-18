using Microsoft.Maui.Controls;

namespace ParcelFlow.Maui.Components;

public partial class Notice : ContentView
{
    public static readonly BindableProperty TextProperty =
        BindableProperty.Create(nameof(Text), typeof(string), typeof(Notice), string.Empty);

    public static readonly BindableProperty IsWarningProperty =
        BindableProperty.Create(nameof(IsWarning), typeof(bool), typeof(Notice), false,
            propertyChanged: OnWarningChanged);

    public string Text { get => (string)GetValue(TextProperty); set => SetValue(TextProperty, value); }
    public bool IsWarning { get => (bool)GetValue(IsWarningProperty); set => SetValue(IsWarningProperty, value); }

    public Notice()
    {
        InitializeComponent();
        UpdateStyle();
    }

    public Notice(string text, bool isWarning = false) : this()
    {
        Text = text;
        IsWarning = isWarning;
    }

    private static void OnWarningChanged(BindableObject bindable, object oldValue, object newValue) =>
        ((Notice)bindable).UpdateStyle();

    private void UpdateStyle()
    {
        var warning = IsWarning;
        NoticeBorder.SetDynamicResource(VisualElement.BackgroundColorProperty, warning ? "AppDangerSurface" : "AppInfoSurface");
        NoticeBorder.SetDynamicResource(Border.StrokeProperty, warning ? "AppDangerBorder" : "AppInfoBorder");
        NoticeLabel.SetDynamicResource(Label.TextColorProperty, warning ? "AppDanger" : "AppAccentText");
        NoticeIcon.SetDynamicResource(Label.TextColorProperty, warning ? "AppDanger" : "AppAccent");
        NoticeIcon.Text = warning ? Icons.Glyph("warning") : Icons.Glyph("info");
    }
}
