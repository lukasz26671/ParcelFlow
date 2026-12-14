using System.Globalization;
using System.Text.Json.Nodes;
using Microsoft.Maui.Storage;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Controls;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls.Shapes;
using Path = System.IO.Path;

namespace ParcelFlow.Maui;

public abstract partial class NativeToolsPage : ContentPage
{
    protected readonly string _mode;
    protected readonly ParcelFlowApiClient _api;
    protected readonly NativeSessionService _session;
    protected readonly VerticalStackLayout _body = new() { Spacing = 14 };
    protected Grid? _metricGrid;
    protected int _metricCount;
    protected readonly Label _feedback = new() { FontSize = 12, TextColor = Color.FromArgb("#94A3B8") };

    public NativeToolsPage(
        string mode,
        ParcelFlowApiClient api,
        NativeSessionService session)
    {
        _mode = mode;
        _api = api;
        _session = session;
        Title = TitleFor(mode);
        BackgroundColor = Color.FromArgb("#0B1220");

        var header = new NativePageHeader(
            "PARCELFLOW / WORKSPACE",
            Title,
            DescriptionFor(mode),
            NativeIcons.ForRoute(mode));

        _body.Padding = new Thickness(22, 4, 22, 24);
        _body.Children.Add(_feedback);
        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Spacing = 8,
                Children = { header, _body },
            },
        };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadAsync();
    }


    protected async Task LoadAsync()
    {
        _body.Children.Clear();
        _metricGrid = null;
        _metricCount = 0;
        _feedback.Text = "Ładowanie...";
        _feedback.TextColor = Color.FromArgb("#91A3BC");
        try
        {
            await LoadContentAsync();
        }
        catch (Exception exception)
        {
            _feedback.Text = "Błąd: " + exception.GetBaseException().Message;
            _feedback.TextColor = Color.FromArgb("#FCA5A5");
        }
    }

    protected abstract Task LoadContentAsync();
}
