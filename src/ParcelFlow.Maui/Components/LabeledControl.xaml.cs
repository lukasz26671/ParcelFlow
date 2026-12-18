using Microsoft.Maui.Controls;

namespace ParcelFlow.Maui.Components;

public partial class LabeledControl : ContentView
{
    public static readonly BindableProperty CaptionProperty =
        BindableProperty.Create(nameof(Caption), typeof(string), typeof(LabeledControl), string.Empty);

    public static readonly BindableProperty FieldContentProperty =
        BindableProperty.Create(nameof(FieldContent), typeof(View), typeof(LabeledControl));

    public string Caption { get => (string)GetValue(CaptionProperty); set => SetValue(CaptionProperty, value); }
    public View? FieldContent { get => (View?)GetValue(FieldContentProperty); set => SetValue(FieldContentProperty, value); }

    public LabeledControl()
    {
        InitializeComponent();
    }

    public LabeledControl(string caption, View fieldContent) : this()
    {
        Caption = caption;
        FieldContent = fieldContent;
    }
}
