using System.Globalization;
using System.Text.Json.Nodes;
using Microsoft.Maui.Storage;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Controls;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls.Shapes;
using Path = System.IO.Path;

namespace ParcelFlow.Maui;

public partial class NativeToolsPage
{
    private async Task LoadWorkspacesAsync()
    {
        var current = _session.Current ?? await _session.RefreshAsync();
        var available = NativeWorkspaces.All.Where(workspace => workspace.IsAvailable(current.Permissions)).ToArray();

        AddSection("Witaj", string.IsNullOrWhiteSpace(current.DisplayName)
            ? "Wybierz obszar pracy dostępny dla tej sesji."
            : current.DisplayName + " · " + (current.JobTitle ?? "ParcelFlow"));

        foreach (var workspace in available)
        {
            AddRowCard(
                workspace.Title,
                workspace.Description,
                "Otwórz obszar pracy",
                async () => await Shell.Current.GoToAsync(workspace.Route),
                workspace.Id);
        }

        if (available.Length == 0)
        {
            AddText("Brak dostępnych obszarów dla tej persony.", true);
            AddButton("Otwórz ustawienia", async () => await Shell.Current.GoToAsync("//tools/settings-section/settings"));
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
                async () => await PackOrderAsync(id),
                "orders");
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
                AddRowCard(name, subtitle, meta, async () => await ChangeLineStatusAsync(id), "conveyors");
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
                AddRowCard(title, subtitle, meta, async () => await ShipPackageAsync(packageId), "packages");
            else
                AddStaticRow(title, subtitle, meta, "packages");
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
                },
                "exceptions");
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
}
