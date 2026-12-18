namespace ParcelFlow.Maui.Components;

/// <summary>XAML-friendly icon attachment for <see cref="Button"/>.</summary>
public static class ButtonIcon
{
    public static readonly BindableProperty IconProperty =
        BindableProperty.CreateAttached(
            "Icon",
            typeof(AppIcon?),
            typeof(ButtonIcon),
            null,
            propertyChanged: OnIconChanged);

    public static readonly BindableProperty PrimaryProperty =
        BindableProperty.CreateAttached(
            "Primary",
            typeof(bool),
            typeof(ButtonIcon),
            false,
            propertyChanged: OnIconChanged);

    public static AppIcon? GetIcon(BindableObject view) =>
        (AppIcon?)view.GetValue(IconProperty);

    public static void SetIcon(BindableObject view, AppIcon? value) =>
        view.SetValue(IconProperty, value);

    public static bool GetPrimary(BindableObject view) =>
        (bool)view.GetValue(PrimaryProperty);

    public static void SetPrimary(BindableObject view, bool value) =>
        view.SetValue(PrimaryProperty, value);

    private static void OnIconChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is not Button button)
            return;

        var icon = GetIcon(button);
        if (icon is null)
        {
            button.ImageSource = null;
            return;
        }

        Icons.ApplyIcon(button, icon.Value, primary: GetPrimary(button));
    }
}
