using Microsoft.Maui.Controls;

namespace ParcelFlow.Maui;

public partial class NativeLabeledControl : ContentView
{
    public static readonly BindableProperty CaptionProperty =
        BindableProperty.Create(nameof(Caption), typeof(string), typeof(NativeLabeledControl), string.Empty);

    public static readonly BindableProperty FieldContentProperty =
        BindableProperty.Create(nameof(FieldContent), typeof(View), typeof(NativeLabeledControl));

    public string Caption { get => (string)GetValue(CaptionProperty); set => SetValue(CaptionProperty, value); }
    public View? FieldContent { get => (View?)GetValue(FieldContentProperty); set => SetValue(FieldContentProperty, value); }

    public NativeLabeledControl()
    {
        InitializeComponent();
    }

    public NativeLabeledControl(string caption, View fieldContent) : this()
    {
        Caption = caption;
        FieldContent = fieldContent;
    }
}
