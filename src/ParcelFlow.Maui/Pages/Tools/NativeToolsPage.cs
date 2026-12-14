using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace ParcelFlow.Maui;

public partial class NativeToolsPage : ContentPage
{
    protected readonly string _mode;
    protected readonly ParcelFlowApiClient _api;
    protected readonly NativeSessionService _session;
    protected VerticalStackLayout _body => BodyLayout;
    protected Grid? _metricGrid;
    protected int _metricCount;
    protected Label _feedback => FeedbackLabel;
    private bool _loading;

    public NativeToolsPage(string mode, ParcelFlowApiClient api, NativeSessionService session)
    {
        InitializeComponent();
        _mode = mode;
        _api = api;
        _session = session;
        Title = TitleFor(mode);
        PageHeader.SetContent("PARCELFLOW / WORKSPACE", Title, DescriptionFor(mode), NativeIcons.ForRoute(mode));
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadAsync();
    }

    protected async Task LoadAsync()
    {
        if (_loading) return;
        _loading = true;
        _body.Children.Clear();
        _metricGrid = null;
        _metricCount = 0;
        LoadingIndicator.IsRunning = true;
        LoadingIndicator.IsVisible = true;
        _feedback.Text = "Ładowanie...";
        _feedback.TextColor = (Color)Application.Current!.Resources["AppMuted"];
        try
        {
            await LoadContentAsync();
        }
        catch (Exception exception)
        {
            _feedback.Text = "Nie udało się załadować danych. " + exception.GetBaseException().Message;
            _feedback.TextColor = Color.FromArgb("#FCA5A5");
        }
        finally
        {
            LoadingIndicator.IsRunning = false;
            LoadingIndicator.IsVisible = false;
            _loading = false;
        }
    }

    protected virtual Task LoadContentAsync() => Task.CompletedTask;
}
