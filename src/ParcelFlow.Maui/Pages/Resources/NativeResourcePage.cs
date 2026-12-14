using Microsoft.Maui.Controls;

namespace ParcelFlow.Maui;

public partial class NativeResourcePage : ContentPage
{
    private readonly ParcelFlowApiClient _api;
    private readonly NativeSessionService? _session;
    private readonly string _kind;
    private readonly NativeResourceDefinition _definition;
    private readonly List<NativeListRow> _rows = [];
    private bool _loading;
    private readonly SemaphoreSlim _loadSemaphore = new(1, 1);
    private CancellationTokenSource? _activeLoad;
    private CancellationTokenSource? _searchDebounce;
    private int _selectionVersion;
    private int _page;
    private int _totalCount;
    private bool _hasMore;

    private SearchBar _searchBar => SearchInput;
    private CollectionView _collection => ResourceCollection;
    private Label _feedback => FeedbackLabel;
    private Label _count => CountLabel;
    private VerticalStackLayout _detail => DetailLayout;
    private HorizontalStackLayout _detailActions => DetailActions;

    public NativeResourcePage(string kind, ParcelFlowApiClient api, NativeSessionService? session = null)
    {
        InitializeComponent();
        _kind = kind;
        _api = api;
        _session = session;
        _definition = NativeResourceDefinition.For(kind);
        Title = _definition.Title;
        PageHeader.SetContent("ZARZĄDZANIE DANYMI", _definition.Title, _definition.Description, NativeIcons.ForRoute(_kind));

        RefreshButton.Clicked += async (_, _) => await LoadAsync();
        SearchInput.TextChanged += OnSearchTextChanged;
        SearchInput.SearchButtonPressed += OnSearchPressed;
        LoadMoreButton.Clicked += async (_, _) => await LoadAsync(append: true);
        ResourceCollection.SelectionChanged += OnSelectionChanged;
        SizeChanged += (_, _) => UpdateWorkspaceLayout();
        BuildActions();
        UpdateWorkspaceLayout();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (!_loading && _rows.Count == 0)
        {
            await LoadAsync();
        }
    }

    private void BuildActions()
    {
        var create = new Button
        {
            Text = _definition.CreateLabel,
            IsVisible = _definition.CanCreate && HasPermission(CreatePermission),
        };
        NativeIcons.Apply(create, "add", primary: true);
        create.Clicked += async (_, _) => await CreateAsync();
        if (create.IsVisible) TopActions.Children.Add(create);

        if (_kind == "products" && HasPermission("Orders.Create"))
        {
            var categoryButton = new Button { Text = "Kategoria" };
            NativeIcons.Apply(categoryButton, "add");
            categoryButton.Clicked += async (_, _) => await CreateProductCategoryAsync();
            TopActions.Children.Add(categoryButton);
        }
    }

    private void UpdateWorkspaceLayout()
    {
        if (Width <= 0) return;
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

    private void OnSearchPressed(object? sender, EventArgs e) => ApplySearch();
}
