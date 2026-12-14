using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;

namespace ParcelFlow.Maui;

public sealed class NativePageHeader : ContentView
{
    public NativePageHeader(string eyebrow, string title, string subtitle, string iconKey)
    {
        Padding = new Thickness(22, 18, 22, 8);
        var titleStack = new VerticalStackLayout
        {
            Spacing = 4,
            VerticalOptions = LayoutOptions.Center,
            Children =
            {
                new Label { Text = eyebrow, FontSize = 9, FontAttributes = FontAttributes.Bold, CharacterSpacing = 1.5, TextColor = Color.FromArgb("#60A5FA") },
                new Label { Text = title, FontSize = 28, FontAttributes = FontAttributes.Bold, TextColor = Colors.White },
                new Label { Text = subtitle, FontSize = 13, TextColor = Color.FromArgb("#91A3BC"), LineBreakMode = LineBreakMode.WordWrap },
            },
        };
        var grid = new Grid
        {
            ColumnDefinitions = { new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star) },
            ColumnSpacing = 14,
            Children = { NativeIcons.Badge(iconKey, Color.FromArgb("#8CC4FF"), Color.FromArgb("#172F4C"), 26, 17), titleStack },
        };
        Grid.SetColumn(titleStack, 1);
        Content = grid;
    }
}

public sealed class NativeSectionHeader : ContentView
{
    public NativeSectionHeader(string title, string subtitle, string iconKey)
    {
        var textStack = new VerticalStackLayout
        {
            Spacing = 3,
            VerticalOptions = LayoutOptions.Center,
            Children =
            {
                new Label { Text = title, FontSize = 16, FontAttributes = FontAttributes.Bold, TextColor = Colors.White },
                new Label { Text = subtitle, FontSize = 11, TextColor = Color.FromArgb("#91A3BC"), LineBreakMode = LineBreakMode.WordWrap },
            },
        };
        var grid = new Grid
        {
            ColumnDefinitions = { new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star) },
            ColumnSpacing = 12,
            Children = { NativeIcons.Badge(iconKey, Color.FromArgb("#8CC4FF"), Color.FromArgb("#172F4C"), 20, 12), textStack },
        };
        Grid.SetColumn(textStack, 1);
        Content = grid;
    }
}

public sealed class NativeMetricCard : ContentView
{
    public NativeMetricCard(string label, string value, string iconKey)
    {
        var valueStack = new VerticalStackLayout
        {
            Spacing = 4,
            VerticalOptions = LayoutOptions.Center,
            Children =
            {
                new Label { Text = label, FontSize = 10, TextColor = Color.FromArgb("#91A3BC") },
                new Label { Text = value, FontSize = 19, FontAttributes = FontAttributes.Bold, TextColor = Colors.White },
            },
        };
        var grid = new Grid
        {
            ColumnDefinitions = { new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star) },
            ColumnSpacing = 11,
            Children = { NativeIcons.Badge(iconKey, Color.FromArgb("#8CC4FF"), Color.FromArgb("#172F4C"), 18, 11), valueStack },
        };
        Grid.SetColumn(valueStack, 1);
        Content = new Border
        {
            Padding = 12,
            BackgroundColor = Color.FromArgb("#111C2D"),
            Stroke = Color.FromArgb("#273B55"),
            StrokeShape = new RoundRectangle { CornerRadius = 11 },
            Content = grid,
        };
    }
}

public sealed class NativeStatusBadge : ContentView
{
    public NativeStatusBadge(string bindingPath)
    {
        var label = new Label { FontSize = 10, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#93C5FD") };
        label.SetBinding(Label.TextProperty, bindingPath);
        Content = new Border
        {
            Padding = new Thickness(8, 4),
            BackgroundColor = Color.FromArgb("#183453"),
            Stroke = Color.FromArgb("#25486E"),
            StrokeThickness = 1,
            StrokeShape = new RoundRectangle { CornerRadius = 20 },
            Content = label,
            HorizontalOptions = LayoutOptions.End,
        };
    }
}
