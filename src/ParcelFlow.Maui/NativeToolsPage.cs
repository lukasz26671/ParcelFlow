using System.Globalization;
using System.Text.Json.Nodes;
using Microsoft.Maui.Storage;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Controls;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls.Shapes;
using Path = System.IO.Path;

namespace ParcelFlow.Maui;

public sealed class NativeToolsPage : ContentPage
{
    private readonly string _mode;
    private readonly ParcelFlowApiClient _api;
    private readonly NativeSessionService _session;
    private readonly VerticalStackLayout _body = new() { Spacing = 14 };
    private readonly Label _feedback = new() { FontSize = 12, TextColor = Color.FromArgb("#94A3B8") };
    private DatePicker? _fromDate;
    private DatePicker? _toDate;
    private Entry? _apiUrlEntry;
    private Picker? _themePicker;
    private Picker? _densityPicker;
    private Switch? _showCodesSwitch;
    private Picker? _personaPicker;
    private Picker? _impersonationPicker;
    private IReadOnlyList<NativePersona> _personas = [];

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

        var header = new VerticalStackLayout
        {
            Padding = new Thickness(22, 18, 22, 8),
            Spacing = 4,
            Children =
            {
                new Label { Text = Title, FontSize = 28, FontAttributes = FontAttributes.Bold, TextColor = Colors.White },
                new Label { Text = DescriptionFor(mode), FontSize = 13, TextColor = Color.FromArgb("#94A3B8") },
            },
        };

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

    private async Task LoadAsync()
    {
        _body.Children.Clear();
        _feedback.Text = "Ładowanie...";
        try
        {
            switch (_mode)
            {
                case "work":
                    await LoadWorkspacesAsync();
                    break;
                case "packing-workstation":
                    await LoadPackingWorkstationAsync();
                    break;
                case "sorting-workstation":
                    await LoadSortingWorkstationAsync();
                    break;
                case "shipping-workstation":
                    await LoadShippingWorkstationAsync();
                    break;
                case "supervisor":
                    await LoadSupervisorAsync();
                    break;
                case "simulator":
                    await LoadSimulatorAsync();
                    break;
                case "reports":
                    BuildReportsForm();
                    _feedback.Text = "Wybierz zakres dat, aby pobrać raporty z API.";
                    break;
                case "system":
                    await LoadSystemAsync();
                    break;
                case "settings":
                    await LoadSettingsAsync();
                    break;
            }
        }
        catch (Exception exception)
        {
            _feedback.Text = "Błąd: " + exception.GetBaseException().Message;
            _feedback.TextColor = Color.FromArgb("#FCA5A5");
        }
    }

    private async Task LoadWorkspacesAsync()
    {
        var current = _session.Current ?? await _session.RefreshAsync();
        var available = NativeWorkspaces.All.Where(workspace => workspace.IsAvailable(current.Permissions)).ToArray();

        AddSection("Witaj", string.IsNullOrWhiteSpace(current.DisplayName)
            ? "Wybierz obszar pracy dostępny dla tej sesji."
            : current.DisplayName + " · " + (current.JobTitle ?? "ParcelFlow"));

        foreach (var workspace in available)
        {
            var button = new Button
            {
                Text = workspace.Title + "    ›",
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Color.FromArgb("#111C2D"),
                BorderColor = Color.FromArgb("#263449"),
                BorderWidth = 1,
                TextColor = Colors.White,
                CornerRadius = 10,
                HeightRequest = 64,
                FontAttributes = FontAttributes.Bold,
            };
            button.Clicked += async (_, _) => await Shell.Current.GoToAsync(workspace.Route);
            _body.Add(button);
            _body.Add(new Label
            {
                Text = workspace.Description,
                FontSize = 12,
                TextColor = Color.FromArgb("#94A3B8"),
                Margin = new Thickness(4, -8, 4, 6),
            });
        }

        if (available.Length == 0)
        {
            AddText("Brak dostępnych obszarów dla tej persony.", true);
            AddButton("Otwórz ustawienia", async () => await Shell.Current.GoToAsync("//settings"));
        }

        _feedback.Text = "Dostępne obszary: " + available.Length;
    }

    private async Task LoadPackingWorkstationAsync()
    {
        AddSection("Stanowisko pakowania", "Zamówienia w statusie Przyjęte oraz W pakowaniu.");
        var received = await _api.GetArrayAsync("/api/orders?status=Received&page=1&pageSize=50&sortBy=orderedAtUtc&sortDir=asc");
        var packing = await _api.GetArrayAsync("/api/orders?status=Packing&page=1&pageSize=50&sortBy=orderedAtUtc&sortDir=asc");
        var orders = received.OfType<JsonObject>().Concat(packing.OfType<JsonObject>()).ToArray();

        AddMetric("Kolejka pakowania", orders.Length.ToString(CultureInfo.InvariantCulture));
        if (orders.Length == 0)
        {
            AddText("Brak zamówień gotowych do pakowania.", false);
        }

        foreach (var order in orders)
        {
            var id = NativeJson.GetText(order, "id", string.Empty);
            AddRowCard(
                NativeJson.GetText(order, "orderNumber"),
                NativeJson.GetText(order, "customerName") + " · " + NativeStatusLabel.Translate(NativeJson.GetText(order, "status", string.Empty)),
                "Pozycje: " + NativeJson.GetText(order, "itemCount"),
                async () => await PackOrderAsync(id));
        }

        _feedback.Text = "Kolejka pobrana z API. Odśwież, aby zobaczyć nowe zamówienia.";
        AddButton("Odśwież kolejkę", LoadAsync);
    }

    private async Task PackOrderAsync(string orderId)
    {
        var order = await _api.GetAsync("/api/orders/" + orderId) as JsonObject
            ?? throw new InvalidOperationException("Nie udało się pobrać zamówienia.");
        var items = order["items"] as JsonArray ?? new JsonArray();
        if (items.Count == 0) throw new InvalidOperationException("Zamówienie nie ma pozycji.");

        var itemId = await ChooseIdAsync(items, "Pozycja do spakowania", obj =>
            NativeJson.GetText(obj, "productSku") + " · " + NativeJson.GetText(obj, "productName") +
            " (" + NativeJson.GetText(obj, "quantity") + ")");
        if (itemId is null) return;

        var typeId = await ChooseIdAsync(await _api.GetArrayAsync("/api/lookups/package-types"),
            "Typ paczki", obj => NativeJson.GetText(obj, "name"));
        var stationId = await ChooseIdAsync(await _api.GetArrayAsync("/api/lookups/packing-stations"),
            "Stanowisko", obj => NativeJson.GetText(obj, "name"));
        var employeeId = await ChooseIdAsync(await _api.GetArrayAsync("/api/lookups/employees"),
            "Operator", obj => NativeJson.GetText(obj, "displayName"));
        if (typeId is null || stationId is null || employeeId is null) return;

        var item = items.OfType<JsonObject>().First(x => NativeJson.GetText(x, "id") == itemId);
        var qty = await PromptPositiveIntegerAsync("Ilość", "Ilość do spakowania", NativeJson.GetText(item, "quantity", "1"));
        await _api.PostAsync("/api/packages", new
        {
            orderId,
            packageTypeId = typeId,
            packingStationId = stationId,
            packedByEmployeeId = employeeId,
            weightKg = (decimal?)null,
            items = new[] { new { orderItemId = itemId, quantity = qty } },
        });
        await DisplayAlert("Pakowanie", "Paczka została utworzona.", "OK");
        await LoadAsync();
    }

    private async Task LoadSortingWorkstationAsync()
    {
        AddSection("Stan sortowni", "Sterowanie statusem linii i przypisywanie paczek do stref.");
        var lines = await _api.GetArrayAsync("/api/conveyors");
        foreach (var line in lines.OfType<JsonObject>())
        {
            var id = NativeJson.GetText(line, "id", string.Empty);
            var name = NativeJson.GetText(line, "name") + " · " + NativeJson.GetText(line, "code");
            var subtitle = "Status: " + NativeStatusLabel.Translate(NativeJson.GetText(line, "status", string.Empty));
            var meta = "Strefy: " + NativeJson.GetText(line, "zoneCount");
            if (_session.Can("Sortation.Assign"))
                AddRowCard(name, subtitle, meta, async () => await ChangeLineStatusAsync(id));
            else
                AddStaticRow(name, subtitle, meta);
        }

        AddSection("Przypisanie paczki", "Wybierz paczkę i docelową strefę.");
        if (_session.Can("Sortation.Assign"))
            AddButton("Przypisz paczkę do strefy", AssignPackageAsync);
        else
            AddText("Sesja ma dostęp tylko do odczytu sortowni.", false);
        _feedback.Text = "Statusy linii i operacje sortowania są przesyłane do API.";
    }

    private async Task ChangeLineStatusAsync(string lineId)
    {
        var status = await DisplayActionSheet("Status linii", "Anuluj", null, "Running", "Idle", "Faulted", "Offline");
        if (string.IsNullOrWhiteSpace(status) || status == "Anuluj") return;
        await _api.PostAsync("/api/conveyors/" + lineId + "/status", new { status });
        await LoadAsync();
    }

    private async Task AssignPackageAsync()
    {
        var packages = await _api.GetArrayAsync("/api/lookups/packages");
        var zones = await _api.GetArrayAsync("/api/lookups/sorting-zones");
        var packageId = await ChooseIdAsync(packages, "Paczka", obj =>
            NativeJson.GetText(obj, "packageNumber") + " · " + NativeJson.GetText(obj, "orderNumber"));
        var zoneId = await ChooseIdAsync(zones, "Strefa", obj =>
            NativeJson.GetText(obj, "name") + " (" + NativeJson.GetText(obj, "code") + ")");
        if (packageId is null || zoneId is null) return;
        await _api.PostAsync("/api/conveyors/simulate/sort", new { packageId, sortingZoneId = zoneId });
        await DisplayAlert("Sortowanie", "Paczka została przypisana do strefy.", "OK");
        await LoadAsync();
    }

    private async Task LoadShippingWorkstationAsync()
    {
        AddSection("Stanowisko wysyłek", "Kolejka paczek gotowych do utworzenia przesyłki.");
        var packages = await _api.GetArrayAsync("/api/lookups/packages");
        var available = packages.OfType<JsonObject>()
            .Where(item => !string.Equals(NativeJson.GetText(item, "hasActiveShipment", "false"), "true", StringComparison.OrdinalIgnoreCase))
            .ToArray();

        AddMetric("Paczki bez aktywnej wysyłki", available.Length.ToString(CultureInfo.InvariantCulture));
        foreach (var package in available.Take(20))
        {
            var packageId = NativeJson.GetText(package, "id", string.Empty);
            var title = NativeJson.GetText(package, "packageNumber");
            var subtitle = "Zamówienie " + NativeJson.GetText(package, "orderNumber");
            var meta = NativeStatusLabel.Translate(NativeJson.GetText(package, "status", string.Empty));
            if (_session.Can("Shipments.Create"))
                AddRowCard(title, subtitle, meta, async () => await ShipPackageAsync(packageId));
            else
                AddStaticRow(title, subtitle, meta);
        }

        if (_session.Can("Shipments.Create"))
            AddButton("Utwórz wysyłkę", async () => await ShipPackageAsync(null));
        else
            AddText("Sesja ma dostęp tylko do odczytu wysyłek.", false);
        _feedback.Text = "Dane paczek, przewoźników i stref pochodzą z API.";
    }

    private async Task ShipPackageAsync(string? preferredPackageId)
    {
        var packages = await _api.GetArrayAsync("/api/lookups/packages");
        var carriers = await _api.GetArrayAsync("/api/lookups/carriers");
        var zones = await _api.GetArrayAsync("/api/lookups/sorting-zones");
        var employees = await _api.GetArrayAsync("/api/lookups/employees");
        var eligible = new JsonArray(packages.OfType<JsonObject>()
            .Where(item => !string.Equals(NativeJson.GetText(item, "hasActiveShipment", "false"), "true", StringComparison.OrdinalIgnoreCase))
            .Select(item => item.DeepClone()).ToArray());

        string? packageId = preferredPackageId;
        if (packageId is null)
        {
            packageId = await ChooseIdAsync(eligible, "Wybierz paczkę", obj =>
                NativeJson.GetText(obj, "packageNumber") + " · " + NativeJson.GetText(obj, "orderNumber"));
        }

        var carrierId = await ChooseIdAsync(carriers, "Przewoźnik", obj => NativeJson.GetText(obj, "name"));
        if (packageId is null || carrierId is null) return;
        var zoneId = await ChooseIdAsync(zones, "Strefa (opcjonalnie)", obj => NativeJson.GetText(obj, "name"));
        var employeeId = await ChooseIdAsync(employees, "Operator (opcjonalnie)", obj => NativeJson.GetText(obj, "displayName"));
        var notes = await DisplayPromptAsync("Uwagi", "Uwagi do początkowego zdarzenia", "OK", "Pomiń");
        await _api.PostAsync("/api/shipments", new
        {
            packageId,
            carrierId,
            sortingZoneId = zoneId,
            employeeId,
            eventNotes = notes,
        });
        await DisplayAlert("Wysyłka", "Przesyłka została utworzona.", "OK");
        await LoadAsync();
    }

    private async Task LoadSupervisorAsync()
    {
        AddSection("Nadzór operacyjny", "Skrót kolejek i wyjątków wymagających decyzji.");
        var received = await SafeArrayAsync("/api/orders?status=Received&page=1&pageSize=100");
        var packing = await SafeArrayAsync("/api/orders?status=Packing&page=1&pageSize=100");
        var packages = await SafeArrayAsync("/api/lookups/packages");
        var incidents = await SafeArrayAsync("/api/exceptions?status=Open&page=1&pageSize=100");
        var shipments = await SafeArrayAsync("/api/shipments?page=1&pageSize=8&sortBy=trackingNumber&sortDir=desc");
        var conveyors = await SafeArrayAsync("/api/conveyors");

        var queueCount = received.Count + packing.Count;
        var awaitingShipment = packages.OfType<JsonObject>()
            .Count(item => !string.Equals(NativeJson.GetText(item, "hasActiveShipment", "false"), "true", StringComparison.OrdinalIgnoreCase));
        var faulted = conveyors.OfType<JsonObject>()
            .Count(item => string.Equals(NativeJson.GetText(item, "status", string.Empty), "Faulted", StringComparison.OrdinalIgnoreCase));

        AddMetric("Zamówienia do pakowania", queueCount.ToString(CultureInfo.InvariantCulture));
        AddMetric("Paczki oczekujące na wysyłkę", awaitingShipment.ToString(CultureInfo.InvariantCulture));
        AddMetric("Otwarte incydenty", incidents.Count.ToString(CultureInfo.InvariantCulture));
        AddMetric("Linie w awarii", faulted.ToString(CultureInfo.InvariantCulture));

        AddSection("Otwarte incydenty", "Incydenty można rozwiązać bez opuszczania widoku nadzoru.");
        foreach (var item in incidents.OfType<JsonObject>())
        {
            var id = NativeJson.GetText(item, "id", string.Empty);
            AddRowCard(
                NativeJson.GetText(item, "caseNumber"),
                NativeJson.GetText(item, "reason") + " · " + NativeJson.GetText(item, "packageNumber"),
                NativeStatusLabel.Translate(NativeJson.GetText(item, "status", string.Empty)),
                async () =>
                {
                    await _api.PostAsync("/api/exceptions/" + id + "/resolve");
                    await LoadAsync();
                });
        }

        AddSection("Ostatnie wysyłki", "Najnowsze rekordy przesyłek.");
        foreach (var item in shipments.OfType<JsonObject>().Take(8))
        {
            AddStaticRow(
                NativeJson.GetText(item, "trackingNumber"),
                NativeJson.GetText(item, "packageNumber") + " · " + NativeJson.GetText(item, "carrierName"),
                NativeStatusLabel.Translate(NativeJson.GetText(item, "status", string.Empty)));
        }

        _feedback.Text = "Nadzór pobiera dane z aktualnych endpointów API.";
    }

    private async Task LoadSimulatorAsync()
    {
        AddSection("Symulator przesyłek", "Steruj symulacją domenową uruchomioną po stronie API.");
        var status = await _api.GetAsync("/api/shipment-simulation/status") as JsonObject
            ?? throw new InvalidOperationException("API nie zwróciło statusu symulatora.");

        AddMetric("Status", NativeStatusLabel.Translate(NativeJson.GetText(status, "status", "Idle")));
        AddMetric("Aktywne przesyłki", NativeJson.GetText(status, "eligibleShipmentCount"));
        AddMetric("Dostarczone", NativeJson.GetText(status, "deliveredCount"));
        AddMetric("Zwroty", NativeJson.GetText(status, "returnedCount"));
        AddMetric("Incydenty", NativeJson.GetText(status, "exceptionCount"));
        AddMetric("Wykonane kroki", NativeJson.GetText(status, "stepsCompleted"));

        AddSection("Sterowanie", "Start uruchamia symulację na serwerze. Tick wykonuje pojedynczy krok.");
        AddButton("Start · Live", async () => await StartSimulationAsync("Live"));
        AddButton("Start · Historyczny", async () => await StartSimulationAsync("Historical"));
        AddButton("Pauza", async () => await SimulationActionAsync("pause"));
        AddButton("Wznów", async () => await SimulationActionAsync("resume"));
        AddButton("Pojedynczy krok", async () => await SimulationActionAsync("tick"));
        AddButton("Zatrzymaj", async () => await SimulationActionAsync("stop"));

        var lastError = NativeJson.GetText(status, "lastError", string.Empty);
        if (!string.IsNullOrWhiteSpace(lastError))
        {
            AddText("Ostatni błąd: " + lastError, true);
        }

        if (status["recentDecisions"] is JsonArray decisions)
        {
            AddSection("Ostatnie decyzje symulacji", "Ostatnie zmiany statusów zwrócone przez API.");
            foreach (var decision in decisions.OfType<JsonObject>().Take(12))
            {
                AddStaticRow(
                    NativeJson.GetText(decision, "trackingNumber", NativeJson.GetText(decision, "shipmentId")),
                    NativeJson.GetText(decision, "statusBefore") + " → " + NativeJson.GetText(decision, "statusAfter"),
                    NativeJson.FormatDate(NativeJson.GetText(decision, "occurredAtUtc")));
            }
        }

        _feedback.Text = "Ostatni odczyt: " + DateTime.Now.ToString("HH:mm");
    }

    private async Task StartSimulationAsync(string mode)
    {
        var payload = new
        {
            mode,
            rangeFromUtc = mode == "Historical" ? DateTimeOffset.UtcNow.AddDays(-7) : (DateTimeOffset?)null,
            rangeToUtc = mode == "Historical" ? DateTimeOffset.UtcNow : (DateTimeOffset?)null,
            seed = (int)(DateTimeOffset.UtcNow.ToUnixTimeSeconds() % int.MaxValue),
            speedMultiplier = 1d,
            maxShipmentsPerTick = 25,
        };
        await _api.PostAsync("/api/shipment-simulation/start", payload);
        await LoadAsync();
    }

    private async Task SimulationActionAsync(string action)
    {
        await _api.PostAsync("/api/shipment-simulation/" + action);
        await LoadAsync();
    }

    private void BuildReportsForm()
    {
        AddSection("Zakres raportów", "Domyślnie ostatnie 30 dni. Dane pobierane są z API.");
        _fromDate = new DatePicker { Date = DateTime.Today.AddDays(-30), Format = "yyyy-MM-dd" };
        _toDate = new DatePicker { Date = DateTime.Today, Format = "yyyy-MM-dd" };
        AddLabeledControl("Od", _fromDate);
        AddLabeledControl("Do", _toDate);
        AddButton("Pobierz raporty", LoadReportsAsync);
    }

    private async Task LoadReportsAsync()
    {
        if (_fromDate is null || _toDate is null) return;
        if (_fromDate.Date > _toDate.Date)
        {
            await DisplayAlert("Zakres dat", "Data początkowa nie może być późniejsza niż końcowa.", "OK");
            return;
        }

        _body.Children.Clear();
        var from = _fromDate.Date!.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var to = _toDate.Date!.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        AddSection("Raport realizacji", from + " – " + to);
        var fulfillment = await _api.GetAsync("/api/reports/fulfillment?from=" + from + "&to=" + to) as JsonObject
            ?? throw new InvalidOperationException("Brak raportu realizacji.");
        AddMetric("Zamówienia przyjęte", NativeJson.GetText(fulfillment, "ordersReceived"));
        AddMetric("Zamówienia ukończone", NativeJson.GetText(fulfillment, "ordersCompleted"));
        AddMetric("Średni czas realizacji (h)", NativeJson.GetText(fulfillment, "averageOrderToPackageHours"));

        var packing = await _api.GetAsync("/api/reports/packing-stations?from=" + from + "&to=" + to) as JsonObject;
        AddSection("Stanowiska pakowania", "Wydajność operatorów i stanowisk.");
        if (packing?["stations"] is JsonArray stations)
        {
            foreach (var station in stations.OfType<JsonObject>())
            {
                AddStaticRow(
                    NativeJson.GetText(station, "stationName"),
                    "Operator: " + NativeJson.GetText(station, "operatorName") +
                    " · Średnio: " + NativeJson.GetText(station, "averagePackMinutes") + " min",
                    "Paczek: " + NativeJson.GetText(station, "packageCount"));
            }
        }

        var conveyor = await _api.GetAsync("/api/reports/conveyor-sorting?from=" + from + "&to=" + to) as JsonObject;
        AddSection("Sortownia", "Przepływ przesyłek przez linie i strefy.");
        if (conveyor is not null)
        {
            AddMetric("Przesyłki bez przypisania", NativeJson.GetText(conveyor, "unassignedShipments"));
            AddMetric("Paczki powiązane z incydentami", NativeJson.GetText(conveyor, "exceptionLinkedPackages"));
            if (conveyor["lines"] is JsonArray lines)
            {
                foreach (var line in lines.OfType<JsonObject>())
                {
                    AddStaticRow(
                        NativeJson.GetText(line, "code") + " · " + NativeJson.GetText(line, "name"),
                        NativeStatusLabel.Translate(NativeJson.GetText(line, "status", string.Empty)),
                        "Przesyłki: " + NativeJson.GetText(line, "shipmentCount"));
                }
            }
        }

        var exceptions = await _api.GetAsync("/api/reports/exceptions-sla?from=" + from + "&to=" + to) as JsonObject;
        AddSection("SLA incydentów", "Terminowość obsługi zgłoszeń.");
        if (exceptions is not null)
        {
            AddMetric("Otwarte", NativeJson.GetText(exceptions, "openCount"));
            AddMetric("W realizacji", NativeJson.GetText(exceptions, "inProgressCount"));
            AddMetric("Rozwiązane", NativeJson.GetText(exceptions, "resolvedCount"));
            AddMetric("Po SLA", NativeJson.GetText(exceptions, "overdueOpenCount"));
            AddMetric("Średni czas rozwiązania (h)", NativeJson.GetText(exceptions, "averageResolutionHours"));
        }

        AddButton("Eksport CSV realizacji", DownloadFulfillmentCsvAsync);
        AddButton("Zmień zakres", () =>
        {
            _body.Children.Clear();
            BuildReportsForm();
            return Task.CompletedTask;
        });
        _feedback.Text = "Raporty pobrane z API.";
    }

    private async Task DownloadFulfillmentCsvAsync()
    {
        if (_fromDate is null || _toDate is null) return;
        var from = _fromDate.Date!.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var to = _toDate.Date!.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var bytes = await _api.DownloadAsync("/api/reports/fulfillment/export.csv?from=" + from + "&to=" + to);
        var path = Path.Combine(FileSystem.CacheDirectory, "parcelflow-fulfillment-" + from + "-" + to + ".csv");
        await File.WriteAllBytesAsync(path, bytes);
        await Launcher.Default.OpenAsync(new OpenFileRequest("Raport realizacji CSV", new ReadOnlyFile(path)));
    }

    private async Task LoadSystemAsync()
    {
        AddSection("Połączenie z API", "Stan usług i informacje o kliencie natywnym.");
        AddMetric("Adres API", _api.BaseUrl);
        AddMetric("Aplikacja", "ParcelFlow Native · 1.0");
        try
        {
            var health = await _api.GetAsync("/health");
            AddMetric("Health check", NativeJson.Flatten(health));
        }
        catch (Exception exception)
        {
            AddText("Health check nieudany: " + exception.GetBaseException().Message, true);
        }

        try
        {
            var session = _session.Current ?? await _session.RefreshAsync();
            AddMetric("Sesja", session.IsAuthenticated ? "Aktywna" : "Niezalogowana");
            AddMetric("Persona", session.DisplayName ?? session.PersonaKey ?? "—");
            AddMetric("Tryb autoryzacji", session.AuthMode ?? "—");
            AddMetric("Role", string.Join(", ", session.Roles));
            AddMetric("Uprawnienia", session.Permissions.Length.ToString(CultureInfo.InvariantCulture));
        }
        catch (Exception exception)
        {
            AddText("Nie udało się pobrać sesji: " + exception.GetBaseException().Message, true);
        }

        AddButton("Odśwież status", LoadAsync);
        _feedback.Text = "Informacje diagnostyczne aktualizowane na żądanie.";
    }

    private async Task LoadSettingsAsync()
    {
        AddSection("Połączenie", "Adres serwera API jest przechowywany lokalnie na tym urządzeniu.");
        _apiUrlEntry = new Entry
        {
            Text = _api.BaseUrl,
            Placeholder = "https://localhost:7183",
            TextColor = Colors.White,
            BackgroundColor = Color.FromArgb("#172235"),
        };
        AddLabeledControl("Adres bazowy API", _apiUrlEntry);

        AddSection("Wygląd", "Preferencje interfejsu nie są wysyłane na serwer.");
        _themePicker = new Picker
        {
            Title = "Motyw",
            ItemsSource = new[] { "Systemowy", "Jasny", "Ciemny" },
            SelectedIndex = Preferences.Default.Get("ParcelFlow.Theme", "dark") switch
            {
                "light" => 1,
                "system" => 0,
                _ => 2,
            },
            TextColor = Colors.White,
        };
        AddLabeledControl("Motyw", _themePicker);

        _densityPicker = new Picker
        {
            Title = "Gęstość",
            ItemsSource = new[] { "Wygodny", "Zwarty" },
            SelectedIndex = Preferences.Default.Get("ParcelFlow.Density", "comfortable") == "compact" ? 1 : 0,
            TextColor = Colors.White,
        };
        AddLabeledControl("Gęstość list", _densityPicker);

        _showCodesSwitch = new Switch
        {
            IsToggled = Preferences.Default.Get("ParcelFlow.ShowErrorCodes", false),
            OnColor = Color.FromArgb("#2563EB"),
        };
        AddLabeledControl("Pokazuj techniczne kody błędów", _showCodesSwitch);

        AddSection("Użytkownicy demo", "Zmiana persony jest lokalna. API nadal egzekwuje uprawnienia.");
        try
        {
            _personas = await _session.GetPersonasAsync();
            if (_personas.Count > 0)
            {
                var currentKey = Preferences.Default.Get(ParcelFlowApiClient.DemoPersonaPreferenceKey, "admin");
                _personaPicker = new Picker
                {
                    Title = "Persona",
                    ItemsSource = _personas.ToList(),
                    ItemDisplayBinding = new Binding(nameof(NativePersona.DisplayName)),
                    SelectedItem = _personas.FirstOrDefault(x => x.Key == currentKey) ?? _personas[0],
                    TextColor = Colors.White,
                };
                AddLabeledControl("Zaloguj jako", _personaPicker);

                _impersonationPicker = new Picker
                {
                    Title = "Impersonacja",
                    ItemsSource = _personas.ToList(),
                    ItemDisplayBinding = new Binding(nameof(NativePersona.DisplayName)),
                    SelectedItem = _personas.FirstOrDefault(x =>
                        x.Key == Preferences.Default.Get(ParcelFlowApiClient.ImpersonationPreferenceKey, string.Empty)),
                    TextColor = Colors.White,
                };
                if (_session.Current?.Permissions.Contains("Users.Manage", StringComparer.OrdinalIgnoreCase) == true)
                {
                    AddLabeledControl("Impersonuj (admin)", _impersonationPicker);
                }
            }
            else
            {
                AddText("API nie udostępnia listy person demo w tym środowisku.", false);
            }
        }
        catch (Exception exception)
        {
            AddText("Persony demo niedostępne: " + exception.GetBaseException().Message, false);
        }

        AddButton("Zapisz ustawienia", SaveSettingsAsync);
        AddButton("Odśwież sesję", RefreshSessionAsync);
        _feedback.Text = "Ustawienia interfejsu są lokalne. Operacje biznesowe nadal przechodzą przez API.";
    }

    private async Task SaveSettingsAsync()
    {
        if (_apiUrlEntry is not null && !string.IsNullOrWhiteSpace(_apiUrlEntry.Text))
        {
            _api.SetBaseUrl(_apiUrlEntry.Text);
        }

        var theme = _themePicker?.SelectedIndex switch
        {
            1 => "light",
            0 => "system",
            _ => "dark",
        };
        Preferences.Default.Set("ParcelFlow.Theme", theme);
        Preferences.Default.Set("ParcelFlow.Density", _densityPicker?.SelectedIndex == 1 ? "compact" : "comfortable");
        Preferences.Default.Set("ParcelFlow.ShowErrorCodes", _showCodesSwitch?.IsToggled ?? false);

        if (Application.Current is not null)
        {
            Application.Current.UserAppTheme = theme switch
            {
                "light" => AppTheme.Light,
                "dark" => AppTheme.Dark,
                _ => AppTheme.Unspecified,
            };
        }

        var canManageUsers = _session.Current?.Permissions.Contains(
            "Users.Manage", StringComparer.OrdinalIgnoreCase) == true;
        var currentPersona = Preferences.Default.Get(ParcelFlowApiClient.DemoPersonaPreferenceKey, "admin");
        var selectedPersona = _personaPicker?.SelectedItem as NativePersona;
        var personaChanged = selectedPersona is not null && selectedPersona.Key != currentPersona;

        if (personaChanged)
        {
            _session.SwitchPersona(selectedPersona!.Key);
        }
        else if (canManageUsers && _impersonationPicker is not null)
        {
            if (_impersonationPicker.SelectedItem is NativePersona impersonated)
            {
                _session.StartImpersonation(impersonated.Key);
            }
            else
            {
                _session.StopImpersonation();
            }
        }

        await RefreshSessionAsync();
        await DisplayAlert("Ustawienia", "Zapisano ustawienia lokalne.", "OK");
    }

    private async Task RefreshSessionAsync()
    {
        await _session.RefreshAsync();
        if (Shell.Current is AppShell shell)
        {
            await shell.RefreshNavigationAsync(navigateToDefault: true);
        }
        _feedback.Text = "Sesja odświeżona.";
    }

    private async Task<JsonArray> SafeArrayAsync(string path)
    {
        try
        {
            return await _api.GetArrayAsync(path);
        }
        catch
        {
            return new JsonArray();
        }
    }

    private async Task<string?> ChooseIdAsync(JsonArray options, string title, Func<JsonObject, string> label)
    {
        var values = options.OfType<JsonObject>()
            .Select(obj => (Id: NativeJson.GetText(obj, "id", string.Empty), Label: label(obj)))
            .Where(item => !string.IsNullOrWhiteSpace(item.Id))
            .ToArray();
        if (values.Length == 0)
        {
            await DisplayAlert(title, "Brak dostępnych pozycji w API.", "OK");
            return null;
        }

        var selected = await DisplayActionSheet(title, "Anuluj", null, values.Select(item => item.Label).ToArray());
        if (string.IsNullOrWhiteSpace(selected) || selected == "Anuluj") return null;
        return values.FirstOrDefault(item => item.Label == selected).Id;
    }

    private async Task<int> PromptPositiveIntegerAsync(string title, string message, string defaultValue)
    {
        var value = await DisplayPromptAsync(title, message, "OK", "Anuluj", initialValue: defaultValue, keyboard: Keyboard.Numeric);
        if (value is null) return int.Parse(defaultValue, CultureInfo.InvariantCulture);
        if (!int.TryParse(value, out var result) || result <= 0)
            throw new InvalidOperationException("Wartość musi być dodatnią liczbą całkowitą.");
        return result;
    }

    private void AddSection(string title, string subtitle)
    {
        _body.Add(new Label
        {
            Text = title,
            FontSize = 17,
            FontAttributes = FontAttributes.Bold,
            TextColor = Colors.White,
            Margin = new Thickness(0, 10, 0, 0),
        });
        _body.Add(new Label { Text = subtitle, FontSize = 12, TextColor = Color.FromArgb("#94A3B8") });
    }

    private void AddMetric(string label, string value)
    {
        var card = new Border
        {
            Padding = 14,
            BackgroundColor = Color.FromArgb("#111C2D"),
            Stroke = Color.FromArgb("#263449"),
            StrokeShape = new RoundRectangle { CornerRadius = 10 },
            Content = new VerticalStackLayout
            {
                Spacing = 4,
                Children =
                {
                    new Label { Text = label, FontSize = 11, TextColor = Color.FromArgb("#94A3B8") },
                    new Label { Text = value, FontSize = 18, FontAttributes = FontAttributes.Bold, TextColor = Colors.White },
                },
            },
        };
        _body.Add(card);
    }

    private void AddText(string text, bool isWarning)
    {
        _body.Add(new Label
        {
            Text = text,
            FontSize = 13,
            TextColor = isWarning ? Color.FromArgb("#FCA5A5") : Color.FromArgb("#CBD5E1"),
            LineBreakMode = LineBreakMode.WordWrap,
        });
    }

    private void AddStaticRow(string title, string subtitle, string meta)
    {
        _body.Add(new Border
        {
            Padding = 12,
            BackgroundColor = Color.FromArgb("#111C2D"),
            Stroke = Color.FromArgb("#263449"),
            StrokeShape = new RoundRectangle { CornerRadius = 9 },
            Content = new VerticalStackLayout
            {
                Spacing = 3,
                Children =
                {
                    new Label { Text = title, FontSize = 13, FontAttributes = FontAttributes.Bold, TextColor = Colors.White },
                    new Label { Text = subtitle, FontSize = 12, TextColor = Color.FromArgb("#94A3B8") },
                    new Label { Text = meta, FontSize = 11, TextColor = Color.FromArgb("#60A5FA") },
                },
            },
        });
    }

    private void AddRowCard(string title, string subtitle, string meta, Func<Task> onClick)
    {
        var button = new Button
        {
            Text = title + Environment.NewLine + subtitle + Environment.NewLine + meta,
            FontSize = 12,
            HorizontalOptions = LayoutOptions.Fill,
            BackgroundColor = Color.FromArgb("#111C2D"),
            BorderColor = Color.FromArgb("#263449"),
            BorderWidth = 1,
            TextColor = Colors.White,
            CornerRadius = 9,
            Padding = new Thickness(14, 10),
        };
        button.Clicked += async (_, _) =>
        {
            try
            {
                await onClick();
            }
            catch (Exception exception)
            {
                await DisplayAlert("Operacja nieudana", exception.GetBaseException().Message, "OK");
            }
        };
        _body.Add(button);
    }

    private void AddButton(string title, Func<Task> onClick)
    {
        var button = new Button
        {
            Text = title,
            BackgroundColor = Color.FromArgb("#1D4ED8"),
            TextColor = Colors.White,
            CornerRadius = 9,
        };
        button.Clicked += async (_, _) =>
        {
            try
            {
                await onClick();
            }
            catch (Exception exception)
            {
                await DisplayAlert("Błąd", exception.GetBaseException().Message, "OK");
            }
        };
        _body.Add(button);
    }

    private void AddLabeledControl(string label, View control)
    {
        _body.Add(new VerticalStackLayout
        {
            Spacing = 5,
            Children =
            {
                new Label { Text = label, FontSize = 12, TextColor = Color.FromArgb("#CBD5E1") },
                control,
            },
        });
    }

    private static string TitleFor(string mode) => mode switch
    {
        "work" => "Obszar pracy",
        "packing-workstation" => "Stanowisko pakowania",
        "sorting-workstation" => "Stanowisko sortowania",
        "shipping-workstation" => "Stanowisko wysyłek",
        "supervisor" => "Nadzór",
        "simulator" => "Symulator wysyłek",
        "reports" => "Raporty operacyjne",
        "system" => "System",
        "settings" => "Ustawienia",
        _ => "ParcelFlow",
    };

    private static string DescriptionFor(string mode) => mode switch
    {
        "work" => "Wybierz stanowisko lub obszar zgodnie z uprawnieniami sesji.",
        "packing-workstation" => "Kolejka zamówień, weryfikacja pozycji i tworzenie paczek.",
        "sorting-workstation" => "Status linii sortujących i symulacja przypisania paczek.",
        "shipping-workstation" => "Paczki oczekujące na wysyłkę i tworzenie przesyłek.",
        "supervisor" => "Kolejki operacyjne, incydenty i stan infrastruktury hali.",
        "simulator" => "Kontrola przebiegu symulacji przesyłek po stronie serwera.",
        "reports" => "Realizacja, pakowanie, sortownia i SLA incydentów.",
        "system" => "Stan połączenia, sesja oraz informacje o kliencie.",
        "settings" => "Ustawienia lokalne i konfiguracja sesji demo.",
        _ => string.Empty,
    };
}
