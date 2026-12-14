using System.Globalization;
using System.Text.Json.Nodes;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Storage;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls.Shapes;
using Path = System.IO.Path;

namespace ParcelFlow.Maui;

public partial class NativeResourcePage : ContentPage
{
    private readonly ParcelFlowApiClient _api;
    private readonly NativeSessionService? _session;
    private readonly string _kind;
    private readonly NativeResourceDefinition _definition;
    private readonly SearchBar _searchBar = new() { Placeholder = "Szukaj w rejestrze..." };
    private readonly CollectionView _collection = new() { SelectionMode = SelectionMode.Single };
    private readonly Label _feedback = new() { FontSize = 12, TextColor = Color.FromArgb("#94A3B8") };
    private readonly Label _count = new() { FontSize = 12, TextColor = Color.FromArgb("#94A3B8") };
    private readonly VerticalStackLayout _detail = new() { Spacing = 8 };
    private readonly HorizontalStackLayout _detailActions = new() { Spacing = 8 };
    private readonly List<NativeListRow> _rows = [];
    private bool _loading;

    public NativeResourcePage(string kind, ParcelFlowApiClient api, NativeSessionService? session = null)
    {
        _kind = kind;
        _api = api;
        _session = session;
        _definition = NativeResourceDefinition.For(kind);
        Title = _definition.Title;
        BackgroundColor = Color.FromArgb("#0B1220");
        BuildLayout();
        _searchBar.TextChanged += (_, _) => ApplySearch();
        _collection.SelectionChanged += OnSelectionChanged;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (!_loading && _rows.Count == 0)
        {
            await LoadAsync();
        }
    }

    private void BuildLayout()
    {
        var header = new Grid
        {
            ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) },
            ColumnSpacing = 12,
        };

        header.Add(new NativePageHeader(
            "ZARZĄDZANIE DANYMI",
            _definition.Title,
            _definition.Description,
            NativeIcons.ForRoute(_kind)));

        var refresh = new Button { Text = "Odśwież", VerticalOptions = LayoutOptions.Center };
        NativeIcons.Apply(refresh, "refresh");
        refresh.Clicked += async (_, _) => await LoadAsync();
        header.Add(refresh, 1);

        _searchBar.BackgroundColor = Color.FromArgb("#17253A");
        _searchBar.TextColor = Colors.White;
        _searchBar.PlaceholderColor = Color.FromArgb("#71839C");
        _count.VerticalTextAlignment = TextAlignment.Center;
        _count.Margin = new Thickness(8, 0, 3, 0);

        var toolbar = new Grid
        {
            ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) },
            ColumnSpacing = 10,
        };
        toolbar.Add(_searchBar);
        toolbar.Add(_count, 1);

        _collection.ItemsLayout = new LinearItemsLayout(ItemsLayoutOrientation.Vertical) { ItemSpacing = 7 };
        _collection.ItemTemplate = new DataTemplate(() =>
        {
            var title = new Label { FontSize = 14, FontAttributes = FontAttributes.Bold, TextColor = Colors.White };
            title.SetBinding(Label.TextProperty, nameof(NativeListRow.Title));
            var subtitle = new Label
            {
                FontSize = 11,
                TextColor = Color.FromArgb("#91A3BC"),
                LineBreakMode = LineBreakMode.TailTruncation,
            };
            subtitle.SetBinding(Label.TextProperty, nameof(NativeListRow.Subtitle));

            var statusPill = new NativeStatusBadge(nameof(NativeListRow.Status))
            {
                HorizontalOptions = LayoutOptions.End,
            };
            var meta = new Label
            {
                FontSize = 11,
                TextColor = Color.FromArgb("#CBD5E1"),
                HorizontalTextAlignment = TextAlignment.End,
            };
            meta.SetBinding(Label.TextProperty, nameof(NativeListRow.Meta));

            var left = new VerticalStackLayout { Spacing = 4, VerticalOptions = LayoutOptions.Center, Children = { title, subtitle } };
            var right = new VerticalStackLayout { Spacing = 5, HorizontalOptions = LayoutOptions.End, VerticalOptions = LayoutOptions.Center, Children = { statusPill, meta } };
            var icon = NativeIcons.Badge(NativeIcons.ForRoute(_kind), Color.FromArgb("#8CC4FF"), Color.FromArgb("#172E49"), 18, 11);
            var arrow = NativeIcons.Label("arrow", Color.FromArgb("#536C8B"), 13);
            var row = new Grid
            {
                Padding = Preferences.Default.Get("ParcelFlow.Density", "comfortable") == "compact"
                    ? new Thickness(9, 6)
                    : new Thickness(12, 10),
                ColumnDefinitions =
                {
                    new ColumnDefinition(GridLength.Auto),
                    new ColumnDefinition(GridLength.Star),
                    new ColumnDefinition(GridLength.Auto),
                    new ColumnDefinition(GridLength.Auto),
                },
                ColumnSpacing = 12,
                Children = { icon, left, right, arrow },
            };
            Grid.SetColumn(left, 1);
            Grid.SetColumn(right, 2);
            Grid.SetColumn(arrow, 3);
            var card = new Border
            {
                Stroke = Color.FromArgb("#273B55"),
                StrokeThickness = 1,
                BackgroundColor = Color.FromArgb("#111C2D"),
                StrokeShape = new RoundRectangle { CornerRadius = 10 },
                Content = row,
            };
            var pointer = new PointerGestureRecognizer();
            pointer.PointerEntered += (_, _) =>
            {
                card.BackgroundColor = Color.FromArgb("#172A42");
                card.Stroke = Color.FromArgb("#3B5D84");
            };
            pointer.PointerExited += (_, _) =>
            {
                card.BackgroundColor = Color.FromArgb("#111C2D");
                card.Stroke = Color.FromArgb("#273B55");
            };
            card.GestureRecognizers.Add(pointer);
            return card;
        });

        // The list lives in a star-sized Grid row so CollectionView gets a bounded viewport.
        var listCard = new Border
        {
            Stroke = Color.FromArgb("#263449"),
            StrokeShape = new RoundRectangle { CornerRadius = 12 },
            BackgroundColor = Color.FromArgb("#0F1A2A"),
            Padding = 12,
            Content = new Grid
            {
                RowSpacing = 8,
                RowDefinitions =
                {
                    new RowDefinition(GridLength.Auto),
                    new RowDefinition(GridLength.Star),
                    new RowDefinition(GridLength.Auto),
                },
                Children =
                {
                    new Label { Text = "Rejestr", FontSize = 14, FontAttributes = FontAttributes.Bold, TextColor = Colors.White },
                    _collection,
                    _feedback,
                },
            },
        };

        Grid.SetRow(_collection, 1);
        Grid.SetRow(_feedback, 2);

        var detailCard = new Border
        {
            Stroke = Color.FromArgb("#263449"),
            StrokeShape = new RoundRectangle { CornerRadius = 12 },
            BackgroundColor = Color.FromArgb("#0F1A2A"),
            Padding = 14,
            Content = new VerticalStackLayout
            {
                Spacing = 8,
                Children =
                {
                    new HorizontalStackLayout
                    {
                        Spacing = 9,
                        Children =
                        {
                            NativeIcons.Label("open", Color.FromArgb("#60A5FA"), 16),
                            new Label { Text = "Szczegóły rekordu", FontSize = 14, FontAttributes = FontAttributes.Bold, TextColor = Colors.White, VerticalTextAlignment = TextAlignment.Center },
                        },
                    },
                    new ScrollView
                    {
                        VerticalOptions = LayoutOptions.FillAndExpand,
                        Content = _detail,
                    },
                    _detailActions,
                },
            },
        };

        var create = new Button
        {
            Text = _definition.CreateLabel,
            IsVisible = _definition.CanCreate && HasPermission(CreatePermission),
        };
        NativeIcons.Apply(create, "add", primary: true);
        create.Clicked += async (_, _) => await CreateAsync();

        var topActions = new HorizontalStackLayout
        {
            Spacing = 10,
            Children = { create },
        };

        if (_kind == "products" && HasPermission("Orders.Create"))
        {
            var categoryButton = new Button { Text = "Nowa kategoria" };
            NativeIcons.Apply(categoryButton, "add");
            categoryButton.Clicked += async (_, _) => await CreateProductCategoryAsync();
            topActions.Children.Add(categoryButton);
        }

        var pageGrid = new Grid
        {
            Padding = new Thickness(22, 18),
            RowSpacing = 12,
            RowDefinitions =
            {
                new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Auto),
                new RowDefinition(new GridLength(3, GridUnitType.Star)),
                new RowDefinition(new GridLength(2, GridUnitType.Star)),
            },
            Children = { header, toolbar, listCard, detailCard },
        };
        Grid.SetRow(toolbar, 1);
        Grid.SetRow(listCard, 2);
        Grid.SetRow(detailCard, 3);

        Content = new Grid
        {
            RowDefinitions = { new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star) },
            Children =
            {
                new Border
                {
                    Padding = new Thickness(22, 10),
                    BackgroundColor = Color.FromArgb("#101827"),
                    Stroke = Color.FromArgb("#263449"),
                    Content = topActions,
                },
                pageGrid,
            },
        };
        Grid.SetRow(pageGrid, 1);
    }
}
