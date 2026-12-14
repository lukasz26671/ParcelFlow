using System.Globalization;
using System.Text.Json.Nodes;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Storage;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls.Shapes;
using Path = System.IO.Path;

namespace ParcelFlow.Maui;

public sealed class NativeResourcePage : ContentPage
{
    private readonly ParcelFlowApiClient _api;
    private readonly NativeSessionService? _session;
    private readonly string _kind;
    private readonly ResourceDefinition _definition;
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
        _definition = ResourceDefinition.For(kind);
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

        var titleStack = new VerticalStackLayout { Spacing = 4, VerticalOptions = LayoutOptions.Center };
        titleStack.Children.Add(new Label
        {
            Text = "ZARZĄDZANIE DANYMI",
            FontSize = 9,
            FontAttributes = FontAttributes.Bold,
            CharacterSpacing = 1.5,
            TextColor = Color.FromArgb("#60A5FA"),
        });
        titleStack.Children.Add(new Label
        {
            Text = _definition.Title,
            FontSize = 28,
            FontAttributes = FontAttributes.Bold,
            TextColor = Colors.White,
        });
        titleStack.Children.Add(new Label
        {
            Text = _definition.Description,
            FontSize = 13,
            TextColor = Color.FromArgb("#94A3B8"),
        });

        var heading = new Grid
        {
            ColumnDefinitions = { new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star) },
            ColumnSpacing = 15,
            Children = { NativeIcons.Badge(NativeIcons.ForRoute(_kind), Color.FromArgb("#8CC4FF"), Color.FromArgb("#162F4D"), 26, 17), titleStack },
        };
        Grid.SetColumn(titleStack, 1);
        header.Add(heading);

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

            var status = new Label
            {
                FontSize = 10,
                FontAttributes = FontAttributes.Bold,
                TextColor = Color.FromArgb("#93C5FD"),
            };
            status.SetBinding(Label.TextProperty, nameof(NativeListRow.Status));
            var statusPill = new Border
            {
                Padding = new Thickness(8, 4),
                BackgroundColor = Color.FromArgb("#183453"),
                Stroke = Color.FromArgb("#25486E"),
                StrokeThickness = 1,
                StrokeShape = new RoundRectangle { CornerRadius = 20 },
                Content = status,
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

    private async Task LoadAsync()
    {
        if (_loading)
        {
            return;
        }

        _loading = true;
        _feedback.Text = "Pobieranie danych z API...";
        try
        {
            var path = _definition.Endpoint;
            if (_definition.Paged)
            {
                path += "?page=1&pageSize=100&sortBy=" + Uri.EscapeDataString(_definition.SortBy) + "&sortDir=desc";
            }

            var node = await _api.GetAsync(path);
            var items = node switch
            {
                JsonArray array => array,
                JsonObject obj when obj["items"] is JsonArray pagedItems => pagedItems,
                _ => new JsonArray(),
            };

            _rows.Clear();
            foreach (var item in items.OfType<JsonObject>())
            {
                _rows.Add(MapRow(item));
            }

            _count.Text = node is JsonObject paged
                ? NativeJson.GetText(paged, "totalCount", _rows.Count.ToString(CultureInfo.InvariantCulture)) + " rekordów"
                : _rows.Count + " rekordów";

            ApplySearch();
            _feedback.Text = _rows.Count == 0 ? "Brak danych do wyświetlenia." : "Dane pobrane z ParcelFlow API.";
            _detail.Clear();
            _detailActions.Clear();
        }
        catch (Exception exception)
        {
            _feedback.Text = "Błąd API: " + exception.GetBaseException().Message;
            _feedback.TextColor = Color.FromArgb("#FCA5A5");
        }
        finally
        {
            _loading = false;
        }
    }

    private NativeListRow MapRow(JsonObject item)
    {
        var title = NativeJson.GetText(item, _definition.TitleField);
        var subtitleParts = _definition.SubtitleFields
            .Select(field => NativeJson.GetText(item, field, string.Empty))
            .Where(value => !string.IsNullOrWhiteSpace(value) && value != "—");
        var subtitle = string.Join(" · ", subtitleParts);
        var status = NativeJson.GetText(item, _definition.StatusField, string.Empty);
        var meta = _definition.MetaField is null
            ? string.Empty
            : NativeJson.GetText(item, _definition.MetaField, string.Empty);

        if (_kind is "products" or "orders")
        {
            meta = NativeJson.FormatMoney(meta);
        }

        return new NativeListRow
        {
            Id = NativeJson.GetText(item, "id", Guid.NewGuid().ToString()),
            Title = title,
            Subtitle = subtitle,
            Status = NativeStatusLabel.Translate(status),
            Meta = meta,
            Data = (JsonObject)item.DeepClone(),
        };
    }

    private void ApplySearch()
    {
        var query = _searchBar.Text?.Trim();
        var filtered = string.IsNullOrWhiteSpace(query)
            ? _rows
            : _rows.Where(row =>
                row.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                row.Subtitle.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                row.Status.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                row.Meta.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

        _collection.ItemsSource = filtered;
        _count.Text = filtered.Count + " / " + _rows.Count + " rekordów";
    }

    private async void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not NativeListRow row)
        {
            return;
        }

        _detail.Clear();
        _detailActions.Clear();
        try
        {
            JsonObject detail = row.Data;
            if (_definition.HasDetail)
            {
                var response = await _api.GetAsync(_definition.DetailEndpoint + Uri.EscapeDataString(row.Id));
                if (response is JsonObject detailObject)
                {
                    detail = detailObject;
                }
            }

            AddDetailFields(detail);
            if (_kind == "exceptions" &&
                HasPermission("Incidents.Resolve") &&
                string.Equals(NativeJson.GetText(detail, "status", string.Empty), "Open", StringComparison.OrdinalIgnoreCase))
            {
                AddAction("Rozwiąż incydent", async () =>
                {
                    await _api.PostAsync("/api/exceptions/" + row.Id + "/resolve");
                    await LoadAsync();
                    await DisplayAlert("Incydent", "Incydent został rozwiązany.", "OK");
                });
            }

            if (_kind == "conveyors" && HasPermission("Sortation.Assign"))
            {
                AddAction("Zmień status linii", async () => await ChangeConveyorStatusAsync(row));
                AddAction("Przypisz sortowanie", SortPackageAsync);
            }

            if (_kind == "packages" && HasPermission("Packages.Label.Print"))
            {
                AddAction("Pobierz etykietę PDF", async () =>
                {
                    var bytes = await _api.DownloadAsync("/api/packages/" + row.Id + "/label.pdf");
                    var filePath = Path.Combine(FileSystem.CacheDirectory, "parcelflow-label-" + row.Id + ".pdf");
                    await File.WriteAllBytesAsync(filePath, bytes);
                    await Launcher.Default.OpenAsync(new OpenFileRequest("Etykieta paczki", new ReadOnlyFile(filePath)));
                });
                AddAction("Odśwież szczegóły", async () => await SelectAgainAsync(row));
            }
        }
        catch (Exception exception)
        {
            _detail.Add(new Label
            {
                Text = exception.GetBaseException().Message,
                TextColor = Color.FromArgb("#FCA5A5"),
                FontSize = 12,
            });
        }
    }

    private void AddDetailFields(JsonObject detail)
    {
        foreach (var property in detail)
        {
            if (string.Equals(property.Key, "id", StringComparison.OrdinalIgnoreCase) ||
                property.Key.EndsWith("Id", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var label = new Label
            {
                Text = FormatPropertyName(property.Key),
                FontSize = 10,
                FontAttributes = FontAttributes.Bold,
                TextColor = Color.FromArgb("#91A3BC"),
            };
            var value = new Label
            {
                Text = FormatDetailValue(property.Key, property.Value),
                FontSize = 13,
                TextColor = Colors.White,
                LineBreakMode = LineBreakMode.WordWrap,
            };
            var fieldContent = new VerticalStackLayout
            {
                Spacing = 4,
                Children =
                {
                    new HorizontalStackLayout
                    {
                        Spacing = 7,
                        Children =
                        {
                            NativeIcons.Label(GetFieldIcon(property.Key), Color.FromArgb("#60A5FA"), 11),
                            label,
                        },
                    },
                    value,
                },
            };
            _detail.Add(new Border
            {
                Padding = new Thickness(10, 8),
                BackgroundColor = Color.FromArgb("#142239"),
                Stroke = Color.FromArgb("#263B55"),
                StrokeShape = new RoundRectangle { CornerRadius = 9 },
                Content = fieldContent,
            });
        }
    }

    private static string GetFieldIcon(string propertyName)
    {
        if (propertyName.Contains("status", StringComparison.OrdinalIgnoreCase)) return "activity";
        if (propertyName.Contains("date", StringComparison.OrdinalIgnoreCase) ||
            propertyName.EndsWith("AtUtc", StringComparison.OrdinalIgnoreCase)) return "calendar";
        if (propertyName.Contains("amount", StringComparison.OrdinalIgnoreCase) ||
            propertyName.Contains("price", StringComparison.OrdinalIgnoreCase)) return "money";
        if (propertyName.Contains("name", StringComparison.OrdinalIgnoreCase)) return "customers";
        if (propertyName.Contains("number", StringComparison.OrdinalIgnoreCase) ||
            propertyName.Contains("code", StringComparison.OrdinalIgnoreCase)) return "orders";
        return "open";
    }

    private static string FormatDetailValue(string key, JsonNode? value)
    {
        if (value is JsonArray array)
        {
            if (array.Count == 0) return "Brak";
            return string.Join(Environment.NewLine, array.Take(8).Select(item =>
            {
                if (item is not JsonObject obj) return ParcelFlowApiClient.Text(item);
                var preferred = new[] { "productName", "productSku", "orderNumber", "packageNumber", "eventType", "status", "quantity", "notes", "occurredAtUtc" };
                return string.Join(" · ", preferred
                    .Where(name => obj[name] is not null)
                    .Select(name => ParcelFlowApiClient.Text(obj[name])));
            }));
        }

        var text = ParcelFlowApiClient.Text(value);
        return key.EndsWith("AtUtc", StringComparison.OrdinalIgnoreCase)
            ? NativeJson.FormatDate(text)
            : key.Contains("Amount", StringComparison.OrdinalIgnoreCase) || key.Contains("Price", StringComparison.OrdinalIgnoreCase)
                ? NativeJson.FormatMoney(text)
                : text;
    }

    private void AddAction(string title, Func<Task> action)
    {
        var icon = title.Contains("PDF", StringComparison.OrdinalIgnoreCase) ? "download"
            : title.Contains("status", StringComparison.OrdinalIgnoreCase) ? "activity"
            : title.Contains("sort", StringComparison.OrdinalIgnoreCase) ? "conveyors"
            : title.Contains("odświe", StringComparison.OrdinalIgnoreCase) ? "refresh"
            : "check";
        var button = new Button { Text = title };
        NativeIcons.Apply(button, icon, primary: true);
        button.Clicked += async (_, _) =>
        {
            try
            {
                await action();
            }
            catch (Exception exception)
            {
                await DisplayAlert("Operacja nieudana", exception.GetBaseException().Message, "OK");
            }
        };
        _detailActions.Add(button);
    }

    private async Task SelectAgainAsync(NativeListRow row)
    {
        await LoadAsync();
        var refreshed = _rows.FirstOrDefault(x => x.Id == row.Id);
        if (refreshed is not null)
        {
            _collection.SelectedItem = refreshed;
        }
    }

    private async Task ChangeConveyorStatusAsync(NativeListRow row)
    {
        var selected = await DisplayActionSheet(
            "Wybierz status linii", "Anuluj", null,
            "Running", "Idle", "Faulted", "Offline");
        if (string.IsNullOrWhiteSpace(selected) || selected == "Anuluj") return;
        await _api.PostAsync("/api/conveyors/" + row.Id + "/status", new { status = selected });
        await LoadAsync();
    }

    private async Task SortPackageAsync()
    {
        var packages = await _api.GetArrayAsync("/api/lookups/packages");
        var zones = await _api.GetArrayAsync("/api/lookups/sorting-zones");
        var packageId = await ChooseIdAsync(packages, "Wybierz paczkę", obj =>
            NativeJson.GetText(obj, "packageNumber") + " · " + NativeJson.GetText(obj, "orderNumber"));
        var zoneId = await ChooseIdAsync(zones, "Wybierz strefę", obj =>
            NativeJson.GetText(obj, "name") + " (" + NativeJson.GetText(obj, "code") + ")");
        if (packageId is null || zoneId is null) return;
        await _api.PostAsync("/api/conveyors/simulate/sort", new { packageId, sortingZoneId = zoneId });
        await DisplayAlert("Sortowanie", "Paczka została przypisana do strefy.", "OK");
    }

    private bool HasPermission(string permission) => _session?.Can(permission) ?? true;

    private string CreatePermission => _kind switch
    {
        "customers" or "products" or "orders" => "Orders.Create",
        "packages" => "Packages.Pack",
        "shipments" => "Shipments.Create",
        "exceptions" => "Incidents.Create",
        _ => string.Empty,
    };

    private async Task CreateAsync()
    {
        try
        {
            switch (_kind)
            {
                case "customers":
                    await CreateCustomerAsync();
                    break;
                case "products":
                    await CreateProductAsync();
                    break;
                case "orders":
                    await CreateOrderAsync();
                    break;
                case "packages":
                    await CreatePackageAsync();
                    break;
                case "shipments":
                    await CreateShipmentAsync();
                    break;
                case "exceptions":
                    await CreateExceptionAsync();
                    break;
                default:
                    return;
            }

            await LoadAsync();
            await DisplayAlert("Zapisano", "Operacja została wykonana przez ParcelFlow API.", "OK");
        }
        catch (Exception exception)
        {
            await DisplayAlert("Nie udało się zapisać", exception.GetBaseException().Message, "OK");
        }
    }

    private async Task CreateProductCategoryAsync()
    {
        var code = await PromptAsync("Nowa kategoria", "Kod", required: true);
        if (code is null) return;
        var name = await PromptAsync("Nowa kategoria", "Nazwa", required: true);
        if (name is null) return;
        var description = await PromptAsync("Nowa kategoria", "Opis (opcjonalnie)");
        await _api.PostAsync("/api/product-categories", new { code, name, description });
        await DisplayAlert("Kategoria", "Kategoria produktu została utworzona.", "OK");
    }

    private async Task CreateCustomerAsync()
    {
        var name = await PromptAsync("Nowy klient", "Nazwa firmy", required: true);
        if (name is null) return;
        var payload = new
        {
            code = await PromptAsync("Kod klienta", "Kod (opcjonalnie)"),
            name,
            email = await PromptAsync("E-mail", "E-mail (opcjonalnie)"),
            phone = await PromptAsync("Telefon", "Telefon (opcjonalnie)"),
            addressLine1 = await PromptAsync("Adres", "Ulica i numer"),
            city = await PromptAsync("Miasto", "Miasto"),
            postalCode = await PromptAsync("Kod pocztowy", "Kod pocztowy"),
            country = await PromptAsync("Kraj", "Kraj", defaultValue: "Polska"),
            isActive = true,
        };
        await _api.PostAsync("/api/customers", payload);
    }

    private async Task CreateProductAsync()
    {
        var categories = await _api.GetArrayAsync("/api/lookups/product-categories");
        var categoryId = await ChooseIdAsync(categories, "Kategoria produktu", obj =>
            NativeJson.GetText(obj, "name") + " (" + NativeJson.GetText(obj, "code") + ")");
        if (categoryId is null) return;
        var sku = await PromptAsync("Nowy produkt", "SKU", required: true);
        if (sku is null) return;
        var name = await PromptAsync("Nowy produkt", "Nazwa", required: true);
        if (name is null) return;
        var price = await PromptDecimalAsync("Nowy produkt", "Cena jednostkowa", "0");
        var weight = await PromptDecimalAsync("Nowy produkt", "Waga w kg", "0.5");
        await _api.PostAsync("/api/products", new
        {
            sku, name, productCategoryId = categoryId,
            unitPrice = price, weightKg = weight, isActive = true,
        });
    }

    private async Task CreateOrderAsync()
    {
        var customers = await _api.GetArrayAsync("/api/lookups/customers");
        var products = await _api.GetArrayAsync("/api/lookups/products");
        var customerId = await ChooseIdAsync(customers, "Wybierz klienta", obj =>
            NativeJson.GetText(obj, "name") + " (" + NativeJson.GetText(obj, "code") + ")");
        var productId = await ChooseIdAsync(products, "Wybierz produkt", obj =>
            NativeJson.GetText(obj, "sku") + " · " + NativeJson.GetText(obj, "name"));
        if (customerId is null || productId is null) return;
        var quantity = await PromptIntegerAsync("Ilość produktu", "Podaj ilość", "1");
        var orderNumber = await PromptAsync("Numer zamówienia", "Pozostaw puste, aby wygenerować automatycznie");
        var notes = await PromptAsync("Uwagi", "Uwagi do zamówienia");
        await _api.PostAsync("/api/orders", new
        {
            customerId,
            orderNumber,
            notes,
            items = new[] { new { productId, quantity } },
        });
    }

    private async Task CreatePackageAsync()
    {
        var orders = await _api.GetArrayAsync("/api/orders?page=1&pageSize=100&sortBy=orderedAtUtc&sortDir=desc");
        var orderId = await ChooseIdAsync(orders, "Wybierz zamówienie", obj =>
            NativeJson.GetText(obj, "orderNumber") + " · " + NativeJson.GetText(obj, "customerName"));
        if (orderId is null) return;
        var order = await _api.GetAsync("/api/orders/" + orderId) as JsonObject;
        var orderItems = order?["items"] as JsonArray ?? new JsonArray();
        if (orderItems.Count == 0) throw new InvalidOperationException("Zamówienie nie zawiera pozycji do spakowania.");
        var orderItemId = await ChooseIdAsync(orderItems, "Wybierz pozycję zamówienia", obj =>
            NativeJson.GetText(obj, "productSku") + " · " + NativeJson.GetText(obj, "productName") +
            " (ilość: " + NativeJson.GetText(obj, "quantity") + ")");
        var types = await _api.GetArrayAsync("/api/lookups/package-types");
        var stations = await _api.GetArrayAsync("/api/lookups/packing-stations");
        var employees = await _api.GetArrayAsync("/api/lookups/employees");
        var typeId = await ChooseIdAsync(types, "Typ paczki", obj => NativeJson.GetText(obj, "name"));
        var stationId = await ChooseIdAsync(stations, "Stanowisko pakowania", obj => NativeJson.GetText(obj, "name"));
        var employeeId = await ChooseIdAsync(employees, "Operator", obj => NativeJson.GetText(obj, "displayName"));
        if (orderItemId is null || typeId is null || stationId is null || employeeId is null) return;
        var selectedItem = orderItems.OfType<JsonObject>().First(obj => NativeJson.GetText(obj, "id") == orderItemId);
        var quantity = await PromptIntegerAsync("Ilość do spakowania", "Ilość", NativeJson.GetText(selectedItem, "quantity", "1"));
        await _api.PostAsync("/api/packages", new
        {
            orderId,
            packageTypeId = typeId,
            packingStationId = stationId,
            packedByEmployeeId = employeeId,
            weightKg = (decimal?)null,
            items = new[] { new { orderItemId, quantity } },
        });
    }

    private async Task CreateShipmentAsync()
    {
        var packages = await _api.GetArrayAsync("/api/lookups/packages");
        var carriers = await _api.GetArrayAsync("/api/lookups/carriers");
        var zones = await _api.GetArrayAsync("/api/lookups/sorting-zones");
        var employees = await _api.GetArrayAsync("/api/lookups/employees");
        var packageId = await ChooseIdAsync(packages, "Wybierz paczkę", obj =>
            NativeJson.GetText(obj, "packageNumber") + " · " + NativeJson.GetText(obj, "orderNumber"));
        var carrierId = await ChooseIdAsync(carriers, "Przewoźnik", obj => NativeJson.GetText(obj, "name"));
        if (packageId is null || carrierId is null) return;
        var zoneId = await ChooseIdAsync(zones, "Strefa sortowania (opcjonalnie)", obj => NativeJson.GetText(obj, "name"));
        var employeeId = await ChooseIdAsync(employees, "Operator (opcjonalnie)", obj => NativeJson.GetText(obj, "displayName"));
        var notes = await PromptAsync("Uwagi", "Uwagi do zdarzenia początkowego");
        await _api.PostAsync("/api/shipments", new
        {
            packageId,
            carrierId,
            sortingZoneId = zoneId,
            employeeId,
            eventNotes = notes,
        });
    }

    private async Task CreateExceptionAsync()
    {
        var reasons = await _api.GetArrayAsync("/api/lookups/exception-reasons");
        var shipments = await _api.GetArrayAsync("/api/lookups/shipments");
        var reasonId = await ChooseIdAsync(reasons, "Powód incydentu", obj =>
            NativeJson.GetText(obj, "name") + " (" + NativeJson.GetText(obj, "code") + ")");
        if (reasonId is null) return;
        var shipmentId = await ChooseIdAsync(shipments, "Powiązana przesyłka (opcjonalnie)", obj =>
            NativeJson.GetText(obj, "trackingNumber") + " · " + NativeJson.GetText(obj, "packageNumber"));
        var notes = await PromptAsync("Opis", "Opis incydentu");
        await _api.PostAsync("/api/exceptions", new
        {
            exceptionReasonCodeId = reasonId,
            shipmentId,
            notes,
        });
    }

    private async Task<string?> ChooseIdAsync(
        JsonArray options,
        string title,
        Func<JsonObject, string> label)
    {
        if (options.Count == 0)
        {
            await DisplayAlert(title, "API nie zwróciło dostępnych pozycji.", "OK");
            return null;
        }

        var map = options.OfType<JsonObject>()
            .Select(obj => (Id: NativeJson.GetText(obj, "id", string.Empty), Label: label(obj)))
            .Where(item => !string.IsNullOrWhiteSpace(item.Id))
            .ToArray();

        var selected = await DisplayActionSheet(title, "Anuluj", null, map.Select(item => item.Label).ToArray());
        if (string.IsNullOrWhiteSpace(selected) || selected == "Anuluj") return null;
        return map.FirstOrDefault(item => item.Label == selected).Id;
    }

    private Task<string?> PromptAsync(
        string title,
        string message,
        bool required = false,
        string? defaultValue = null) =>
        DisplayPromptAsync(
            title,
            message,
            "Dalej",
            "Anuluj",
            initialValue: defaultValue,
            maxLength: 512,
            keyboard: Keyboard.Default);

    private async Task<decimal> PromptDecimalAsync(string title, string message, string defaultValue)
    {
        var value = await DisplayPromptAsync(title, message, "OK", "Anuluj",
            initialValue: defaultValue, keyboard: Keyboard.Numeric);
        if (value is null) return decimal.Parse(defaultValue, CultureInfo.InvariantCulture);
        if (!decimal.TryParse(value, NumberStyles.Number, CultureInfo.CurrentCulture, out var result) &&
            !decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out result))
        {
            throw new InvalidOperationException("Wartość musi być liczbą.");
        }
        return result;
    }

    private async Task<int> PromptIntegerAsync(string title, string message, string defaultValue)
    {
        var value = await DisplayPromptAsync(title, message, "OK", "Anuluj",
            initialValue: defaultValue, keyboard: Keyboard.Numeric);
        return int.TryParse(value, out var result) && result > 0
            ? result
            : int.Parse(defaultValue, CultureInfo.InvariantCulture);
    }

    private static string FormatPropertyName(string name)
    {
        var text = System.Text.RegularExpressions.Regex.Replace(name, "([a-z])([A-Z])", "$1 $2");
        return text switch
        {
            "Created At Utc" => "Data utworzenia",
            "Ordered At Utc" => "Data zamówienia",
            "Packed At Utc" => "Data pakowania",
            "Shipped At Utc" => "Data wysyłki",
            "Delivered At Utc" => "Data dostarczenia",
            _ => text,
        };
    }

    private sealed record ResourceDefinition(
        string Title,
        string Description,
        string Endpoint,
        string DetailEndpoint,
        string TitleField,
        string[] SubtitleFields,
        string StatusField,
        string? MetaField,
        string SortBy,
        bool Paged,
        bool HasDetail,
        bool CanCreate,
        string CreateLabel)
    {
        public static ResourceDefinition For(string kind) => kind switch
        {
            "customers" => new("Klienci", "Kartoteka odbiorców i dane do zamówień.", "/api/customers", string.Empty, "name", ["code", "city"], "isActive", "orderCount", "name", true, false, true, "Nowy klient"),
            "products" => new("Produkty", "Katalog SKU, ceny, wagi i kategorie.", "/api/products", string.Empty, "name", ["sku", "categoryName"], "isActive", "unitPrice", "sku", true, false, true, "Nowy produkt"),
            "orders" => new("Zamówienia", "Rejestr zamówień i ich pozycje.", "/api/orders", "/api/orders/", "orderNumber", ["customerName"], "status", "totalAmount", "orderedAtUtc", true, true, true, "Nowe zamówienie"),
            "packages" => new("Paczki", "Paczki, typy opakowań i zawartość.", "/api/packages", "/api/packages/", "packageNumber", ["orderNumber", "packageTypeName"], "status", "itemCount", "packedAtUtc", true, true, true, "Nowa paczka"),
            "shipments" => new("Wysyłki", "Przesyłki, przewoźnicy i historia zdarzeń.", "/api/shipments", "/api/shipments/", "trackingNumber", ["packageNumber", "carrierName"], "status", "eventCount", "trackingNumber", true, true, true, "Nowa wysyłka"),
            "exceptions" => new("Incydenty", "Sprawy operacyjne wymagające obsługi.", "/api/exceptions", "/api/exceptions/", "caseNumber", ["reason", "packageNumber"], "status", "openedAtUtc", "openedAtUtc", true, true, true, "Nowy incydent"),
            "conveyors" => new("Sortownia", "Linie sortujące, ich status i ręczna symulacja przypisania.", "/api/conveyors", string.Empty, "name", ["code"], "status", "zoneCount", "code", false, false, false, string.Empty),
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Nieznany rejestr ParcelFlow."),
        };
    }
}

public static class NativeStatusLabel
{
    public static string Translate(string status) => status switch
    {
        "true" => "Aktywny",
        "false" => "Nieaktywny",
        "Received" => "Przyjęte",
        "Packing" => "W pakowaniu",
        "Packed" => "Spakowane",
        "Created" => "Utworzona",
        "HandedOver" => "Przekazana",
        "InTransit" => "W transporcie",
        "Delivered" => "Dostarczona",
        "Returned" => "Zwrócona",
        "Open" => "Otwarte",
        "InProgress" => "W realizacji",
        "Resolved" => "Rozwiązane",
        "Running" => "Praca",
        "Idle" => "Bezczynna",
        "Faulted" => "Awaria",
        "Offline" => "Offline",
        _ => status,
    };
}
