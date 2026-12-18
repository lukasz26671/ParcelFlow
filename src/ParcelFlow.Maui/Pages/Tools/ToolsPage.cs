namespace ParcelFlow.Maui.Pages.Tools;

public partial class ToolsPage : ContentPage
{
    protected readonly ToolKind Kind;
    protected readonly ParcelFlowApiClient _api;
    protected readonly SessionService _session;
    protected VerticalStackLayout Body => BodyLayout;
    protected Label Feedback => FeedbackLabel;
    private readonly MetricGridBuilder _metrics;
    private bool _loading;
    private bool _reloadQueued;

    public ToolsPage(ToolKind kind, ParcelFlowApiClient api, SessionService session)
    {
        InitializeComponent();
        Kind = kind;
        _api = api;
        _session = session;
        _metrics = new MetricGridBuilder(BodyLayout.Children);
        Title = ToolCatalog.Title(kind);
        PageHeader.SetContent(
            UiText.WorkspaceHeader,
            Title,
            ToolCatalog.Description(kind),
            ToolCatalog.Icon(kind));
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadAsync();
    }

    protected async Task LoadAsync(bool force = false)
    {
        if (_loading)
        {
            if (force)
                _reloadQueued = true;
            return;
        }

        _loading = true;
        Body.Children.Clear();
        _metrics.Flush();
        LoadingIndicator.IsRunning = true;
        LoadingIndicator.IsVisible = true;
        Feedback.Text = UiText.Loading;
        Feedback.SetDynamicResource(Label.TextColorProperty, "AppMuted");
        try
        {
            await LoadContentAsync();
        }
        catch (Exception exception)
        {
            Feedback.Text = "Nie udało się załadować danych. " + exception.GetBaseException().Message;
            Feedback.SetDynamicResource(Label.TextColorProperty, "AppDanger");
        }
        finally
        {
            LoadingIndicator.IsRunning = false;
            LoadingIndicator.IsVisible = false;
            _loading = false;
            if (_reloadQueued)
            {
                _reloadQueued = false;
                await LoadAsync();
            }
        }
    }

    protected virtual Task LoadContentAsync() => Task.CompletedTask;
}