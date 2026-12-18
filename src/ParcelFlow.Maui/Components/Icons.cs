using ParcelFlow.Common;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;

namespace ParcelFlow.Maui.Components;

public static class Icons
{
    public const string FontFamily = "Segoe MDL2 Assets";

    private static readonly IReadOnlyDictionary<string, string> Glyphs =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["home"] = "\uE80F",
            ["dashboard"] = "\uE80F",
            ["orders"] = "\uE7BF",
            ["customers"] = "\uE77B",
            ["products"] = "\uE719",
            ["packages"] = "\uE7B8",
            ["packing"] = "\uE8F7",
            ["shipments"] = "\uE7C1",
            ["exceptions"] = "\uE7BA",
            ["conveyors"] = "\uE9D5",
            ["work"] = "\uE821",
            ["supervisor"] = "\uE9D9",
            ["simulator"] = "\uE768",
            ["reports"] = "\uE9F9",
            ["system"] = "\uE9CE",
            ["settings"] = "\uE713",
            ["search"] = "\uE721",
            ["info"] = "\uE946",
            ["refresh"] = "\uE72C",
            ["add"] = "\uE710",
            ["arrow"] = "\uE76C",
            ["check"] = "\uE73E",
            ["calendar"] = "\uE787",
            ["chart"] = "\uE9D2",
            ["clock"] = "\uE823",
            ["money"] = "\uE8C7",
            ["people"] = "\uE716",
            ["activity"] = "\uE9D9",
            ["filter"] = "\uE71C",
            ["warning"] = "\uE7BA",
            ["cloud"] = "\uE753",
            ["database"] = "\uE80E",
            ["network"] = "\uE968",
            ["play"] = "\uE768",
            ["pause"] = "\uE769",
            ["stop"] = "\uE71A",
            ["download"] = "\uE896",
            ["open"] = "\uE8A7",
            ["more"] = "\uE712",
            ["package-add"] = "\uE710",
        };

    public static string Key(AppIcon icon) => icon.GetDisplayName();

    public static string Glyph(AppIcon icon) => Glyph(Key(icon));

    public static string Glyph(string name) =>
        Glyphs.TryGetValue(name, out var glyph) ? glyph : "\uE10C";

    public static FontImageSource Source(
        AppIcon icon,
        Color? color = null,
        double size = 18) =>
        Source(Key(icon), color, size);

    public static FontImageSource Source(
        string name,
        Color? color = null,
        double size = 18)
    {
        var source = new FontImageSource
        {
            FontFamily = FontFamily,
            Glyph = Glyph(name),
            Size = size,
        };
        if (color is not null)
            source.Color = color;
        else
            source.SetAppThemeColor(FontImageSource.ColorProperty,
                Color.FromArgb("#9FB2CE"), Color.FromArgb("#475569"));
        return source;
    }

    public static Label Label(
        AppIcon icon,
        Color? color = null,
        double size = 18) =>
        Label(Key(icon), color, size);

    public static Label Label(
        string name,
        Color? color = null,
        double size = 18)
    {
        var label = new Microsoft.Maui.Controls.Label
        {
            Text = Glyph(name),
            FontFamily = FontFamily,
            FontSize = size,
            VerticalTextAlignment = TextAlignment.Center,
            HorizontalTextAlignment = TextAlignment.Center,
        };
        label.SetDynamicResource(Microsoft.Maui.Controls.Label.TextColorProperty,
            name.Equals("arrow", StringComparison.OrdinalIgnoreCase) ? "AppMuted" : "AppIconText");
        return label;
    }

    public static Border Badge(
        AppIcon icon,
        Color? foreground = null,
        Color? background = null,
        double size = 18,
        double padding = 10) =>
        Badge(Key(icon), foreground, background, size, padding);

    public static Border Badge(
        string name,
        Color? foreground = null,
        Color? background = null,
        double size = 18,
        double padding = 10)
    {
        var label = Label(name, foreground, size);
        label.SetDynamicResource(Microsoft.Maui.Controls.Label.TextColorProperty, "AppIconText");
        var border = new Border
        {
            Padding = new Thickness(padding),
            Stroke = Colors.Transparent,
            StrokeShape = new RoundRectangle { CornerRadius = 11 },
            Content = label,
        };
        border.SetDynamicResource(VisualElement.BackgroundColorProperty, "AppIconSurface");
        return border;
    }

    public static void Apply(Button button, AppIcon icon, bool primary = false) =>
        Apply(button, Key(icon), primary);

    public static void Apply(Button button, string icon, bool primary = false)
    {
        ApplyIcon(button, icon, primary);
        button.CornerRadius = 9;
        button.FontSize = 13;
        button.Padding = new Thickness(14, 10);
        button.BorderWidth = 1;

        if (primary)
        {
            button.SetDynamicResource(VisualElement.BackgroundColorProperty, "Primary");
            button.SetDynamicResource(Button.TextColorProperty, "White");
            button.SetDynamicResource(Button.BorderColorProperty, "AppAccent");
        }
        else
        {
            button.SetDynamicResource(VisualElement.BackgroundColorProperty, "AppButtonBackground");
            button.SetDynamicResource(Button.TextColorProperty, "AppText");
            button.SetDynamicResource(Button.BorderColorProperty, "AppInputBorder");
        }
    }

    /// <summary>Sets only the glyph; keeps existing button styles (Primary/Secondary).</summary>
    public static void ApplyIcon(Button button, AppIcon icon, bool primary = false) =>
        ApplyIcon(button, Key(icon), primary);

    public static void ApplyIcon(Button button, string icon, bool primary = false)
    {
        var image = Source(icon, primary ? Colors.White : Color.FromArgb("#2563EB"), 16);
        if (!primary)
        {
            image.SetAppThemeColor(FontImageSource.ColorProperty,
                Color.FromArgb("#2563EB"), Color.FromArgb("#B8C7DB"));
        }

        button.ImageSource = image;
        button.ContentLayout = new Button.ButtonContentLayout(Button.ButtonContentLayout.ImagePosition.Left, 8);
    }

    public static AppIcon ForResource(ResourceKind kind) => kind switch
    {
        ResourceKind.Customers => AppIcon.Customers,
        ResourceKind.Products => AppIcon.Products,
        ResourceKind.Orders => AppIcon.Orders,
        ResourceKind.Packages => AppIcon.Packages,
        ResourceKind.Shipments => AppIcon.Shipments,
        ResourceKind.Exceptions => AppIcon.Exceptions,
        ResourceKind.Conveyors => AppIcon.Conveyors,
        _ => AppIcon.Work,
    };

    public static string ForRoute(string route) => Key(ForRouteIcon(route));

    public static AppIcon ForRouteIcon(string route) => route switch
    {
        "dashboard" or "office" => AppIcon.Dashboard,
        "orders" => AppIcon.Orders,
        "customers" => AppIcon.Customers,
        "products" => AppIcon.Products,
        "packages" => AppIcon.Packages,
        "packing" or "packing-workstation" => AppIcon.Packing,
        "shipments" or "shipping-workstation" => AppIcon.Shipments,
        "exceptions" => AppIcon.Exceptions,
        "conveyors" or "sorting-workstation" => AppIcon.Conveyors,
        "work" => AppIcon.Work,
        "supervisor" => AppIcon.Supervisor,
        "simulator" => AppIcon.Simulator,
        "reports" => AppIcon.Reports,
        "system" => AppIcon.System,
        "settings" => AppIcon.Settings,
        _ => AppIcon.Work,
    };
}
