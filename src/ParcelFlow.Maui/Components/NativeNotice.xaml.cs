using Microsoft.Maui.Controls;

namespace ParcelFlow.Maui;

public partial class NativeNotice : ContentView
{
    public static readonly BindableProperty TextProperty =
        BindableProperty.Create(nameof(Text), typeof(string), typeof(NativeNotice), string.Empty);

    public static readonly BindableProperty IsWarningProperty =
        BindableProperty.Create(nameof(IsWarning), typeof(bool), typeof(NativeNotice), false,
            propertyChanged: OnWarningChanged);

    public string Text { get => (string)GetValue(TextProperty); set => SetValue(TextProperty, value); }
    public bool IsWarning { get => (bool)GetValue(IsWarningProperty); set => SetValue(IsWarningProperty, value); }

    public NativeNotice()
    {
        InitializeComponent();
        UpdateStyle();
    }

    public NativeNotice(string text, bool isWarning = false) : this()
    {
        Text = text;
        IsWarning = isWarning;
    }

    private static void OnWarningChanged(BindableObject bindable, object oldValue, object newValue) =>
        ((NativeNotice)bindable).UpdateStyle();

    private void UpdateStyle()
    {
        var warning = IsWarning;
        NoticeBorder.SetDynamicResource(VisualElement.BackgroundColorProperty, warning ? "AppDangerSurface" : "AppInfoSurface");
        NoticeBorder.SetDynamicResource(Border.StrokeProperty, warning ? "AppDangerBorder" : "AppInfoBorder");
        NoticeLabel.SetDynamicResource(Label.TextColorProperty, warning ? "AppDanger" : "AppAccentText");
        NoticeIcon.SetDynamicResource(Label.TextColorProperty, warning ? "AppDanger" : "AppAccent");
        NoticeIcon.Text = warning ? NativeIcons.Glyph("warning") : NativeIcons.Glyph("info");
    }
}
