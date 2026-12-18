namespace ParcelFlow.Maui.Pages.Resources;

[QueryProperty(nameof(SelectQuery), "select")]
[QueryProperty(nameof(SearchQuery), "q")]
public partial class ResourcePage : ContentPage
{
    private readonly ParcelFlowApiClient _api;
    private readonly SessionService? _session;
    private readonly ResourceKind _kind;
    private readonly ResourceDefinition _definition;
    private readonly List<ListRow> _rows = [];
    private bool _loading;
    private readonly SemaphoreSlim _loadSemaphore = new(1, 1);
    private CancellationTokenSource? _activeLoad;
    private CancellationTokenSource? _searchDebounce;
    private int _selectionVersion;
    private int _page = 1;
    private int _totalCount;
    private int _pageSize = PagedQuery.DefaultPageSize;
    private bool _creating;
    private string _sortBy = string.Empty;
    private string _sortDir = "desc";
    private bool _sortUiReady;
    private string? _pendingSelectId;
    private string? _pendingSearchHint;
    private bool _showBack;
    private bool _backButtonAdded;
    private int _navigationQueryVersion;

    public string SelectQuery
    {
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                return;
            _pendingSelectId = Uri.UnescapeDataString(value.Trim());
            EnsureBackButton();
            _ = ApplyNavigationQueryAsync();
        }
    }

    public string SearchQuery
    {
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                return;
            _pendingSearchHint = Uri.UnescapeDataString(value.Trim());
            _ = ApplyNavigationQueryAsync();
        }
    }

    public ResourcePage(
        ResourceKind kind,
        ParcelFlowApiClient api,
        SessionService? session = null,
        string? selectEntityId = null,
        bool showBack = false,
        string? searchHint = null)
    {
        InitializeComponent();
        ResourceCollection.ItemsSource = VisibleRows;
        _kind = kind;
        _api = api;
        _session = session;
        _definition = ResourceDefinition.For(kind);
        _sortBy = _definition.SortBy;
        _pendingSelectId = selectEntityId;
        _showBack = showBack;
        Title = _definition.Title;
        PageHeader.SetContent(UiText.DataManagement, _definition.Title, _definition.Description, _definition.Icon);
        if (!string.IsNullOrWhiteSpace(searchHint))
            SearchInput.Text = searchHint;

        RefreshButton.Clicked += async (_, _) => await LoadPageAsync(1);
        SearchInput.TextChanged += OnSearchTextChanged;
        SearchInput.SearchButtonPressed += (_, _) => ApplySearch();
        PrevPageButton.Clicked += async (_, _) =>
        {
            if (_page > 1)
                await LoadPageAsync(_page - 1);
        };
        NextPageButton.Clicked += async (_, _) =>
        {
            if (_page < TotalPages)
                await LoadPageAsync(_page + 1);
        };
        ResourceCollection.SelectionChanged += OnSelectionChanged;
        SizeChanged += (_, _) => UpdateWorkspaceLayout();
        BuildActions();
        InitializeSortControls();
        UpdateWorkspaceLayout();
    }

    private void InitializeSortControls()
    {
        var options = _definition.SortFields
            .Select(field => new FormOption
            {
                Id = field,
                Label = DetailFormatter.FormatPropertyName(field),
            })
            .ToList();
        SortByPicker.ItemsSource = options;
        SortByPicker.ItemDisplayBinding = new Binding(nameof(FormOption.Label));
        var selectedIndex = options.FindIndex(option =>
            string.Equals(option.Id, _sortBy, StringComparison.OrdinalIgnoreCase));
        SortByPicker.SelectedIndex = selectedIndex >= 0 ? selectedIndex : 0;

        SortDirPicker.ItemsSource = new[] { "Malejąco", "Rosnąco" };
        SortDirPicker.SelectedIndex = string.Equals(_sortDir, "asc", StringComparison.OrdinalIgnoreCase) ? 1 : 0;

        _sortUiReady = true;
        SortByPicker.SelectedIndexChanged += OnSortChanged;
        SortDirPicker.SelectedIndexChanged += OnSortChanged;
    }

    private async void OnSortChanged(object? sender, EventArgs e)
    {
        if (!_sortUiReady)
            return;

        if (SortByPicker.SelectedItem is FormOption option)
            _sortBy = option.Id;
        _sortDir = SortDirPicker.SelectedIndex == 1 ? "asc" : "desc";

        if (_definition.Paged)
            await LoadPageAsync(1);
        else
            ApplySearch();
    }

    private int TotalPages =>
        _definition.Paged
            ? Math.Max(1, (int)Math.Ceiling(_totalCount / (double)_pageSize))
            : 1;

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (!string.IsNullOrWhiteSpace(_pendingSelectId) || !string.IsNullOrWhiteSpace(_pendingSearchHint))
        {
            await ApplyNavigationQueryAsync();
            return;
        }

        if (!_loading && _rows.Count == 0)
            await LoadPageAsync(1);
    }

    private async Task ApplyNavigationQueryAsync()
    {
        var version = Interlocked.Increment(ref _navigationQueryVersion);

        // czekamy aż obydwa settery QueryProperty się uzupełnią przed załadowaniem (nawigacja UI po powiązanych rekordach czasami nie wczytywała szczegółow)
        await Task.Delay(1);
        if (version != Volatile.Read(ref _navigationQueryVersion))
            return;

        CancelPendingSearchReload();
        if (!string.IsNullOrWhiteSpace(_pendingSearchHint))
        {
            SearchInput.TextChanged -= OnSearchTextChanged;
            SearchInput.Text = _pendingSearchHint;
            SearchInput.TextChanged += OnSearchTextChanged;
            _pendingSearchHint = null;
        }

        await LoadPageAsync(1);
    }

    private void BuildActions()
    {
        if (_showBack)
            EnsureBackButton();

        var create = new Button
        {
            Text = _definition.CreateLabel,
            IsVisible = _definition.CanCreate &&
                        (_definition.CreatePermission is null || HasPermission(_definition.CreatePermission)),
        };
        Icons.Apply(create, AppIcon.Add, primary: true);
        create.Clicked += async (_, _) => await CreateAsync();
        if (create.IsVisible)
            TopActions.Children.Add(create);

        if (_kind == ResourceKind.Products && HasPermission(AppPermissions.OrdersCreate))
        {
            var categoryButton = new Button { Text = UiText.CategoryButton };
            Icons.Apply(categoryButton, AppIcon.Add);
            categoryButton.Clicked += async (_, _) =>
            {
                try
                {
                    if (await ProductCreator.CreateCategoryAsync(this, _api))
                        await ReloadAfterMutationAsync(clearSearch: true);
                }
                catch (Exception exception)
                {
                    await DisplayAlertAsync(UiText.SaveFailedTitle, exception.GetBaseException().Message, UiText.Ok);
                }
            };
            TopActions.Children.Add(categoryButton);
        }
    }

    private void UpdateWorkspaceLayout()
    {
        if (Width <= 0)
            return;

        WorkspaceGrid.ColumnDefinitions.Clear();
        WorkspaceGrid.RowDefinitions.Clear();
        if (Width < 980)
        {
            WorkspaceGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            WorkspaceGrid.RowDefinitions.Add(new RowDefinition(new GridLength(1.15, GridUnitType.Star)));
            WorkspaceGrid.RowDefinitions.Add(new RowDefinition(new GridLength(0.85, GridUnitType.Star)));
            Grid.SetColumn(DetailCard, 0);
            Grid.SetRow(DetailCard, 1);
        }
        else
        {
            WorkspaceGrid.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(1.15, GridUnitType.Star)));
            WorkspaceGrid.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(0.85, GridUnitType.Star)));
            WorkspaceGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star));
            Grid.SetColumn(DetailCard, 1);
            Grid.SetRow(DetailCard, 0);
        }
    }

    private async Task CreateAsync()
    {
        if (_creating)
            return;

        var creator = ResourceCreatorFactory.For(_kind);
        if (creator is null)
            return;

        _creating = true;
        try
        {
            var created = await creator.CreateAsync(this, _api);
            if (created is null)
                return;

            await ReloadAfterMutationAsync(created.EntityId, clearSearch: true);
            await DisplayAlertAsync(UiText.SavedTitle, UiText.SavedMessage, UiText.Ok);
        }
        catch (Exception exception)
        {
            await DisplayAlertAsync(UiText.SaveFailedTitle, exception.GetBaseException().Message, UiText.Ok);
        }
        finally
        {
            _creating = false;
        }
    }

    private bool HasPermission(string permission) => _session?.Can(permission) ?? true;

    private void EnsureBackButton()
    {
        _showBack = true;
        if (_backButtonAdded)
            return;

        _backButtonAdded = true;
        var back = new Button { Text = UiText.Back };
        Icons.Apply(back, AppIcon.Arrow);
        back.Clicked += async (_, _) => await ResourceNavigator.GoBackAsync(this);
        TopActions.Children.Insert(0, back);
    }
}
