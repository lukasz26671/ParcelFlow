using System.Text.Json.Nodes;

namespace ParcelFlow.Maui;

public sealed class SortingWorkstationPage : NativeToolsPage
{
    public SortingWorkstationPage(ParcelFlowApiClient api, NativeSessionService session)
        : base("sorting-workstation", api, session)
    {
    }

    protected override Task LoadContentAsync() => LoadSortingWorkstationAsync();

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
        var statuses = new[]
        {
            new NativeFormOption { Id = "Running", Label = "Praca" },
            new NativeFormOption { Id = "Idle", Label = "Bezczynna" },
            new NativeFormOption { Id = "Faulted", Label = "Awaria" },
            new NativeFormOption { Id = "Offline", Label = "Offline" },
        };
        var field = new NativeFormField
        {
            Key = "status",
            Label = "Status linii",
            Kind = NativeFormFieldKind.Choice,
            Options = statuses,
            IsRequired = true,
        };
        var values = await NativeEntityFormPage.ShowAsync(
            this,
            "Zmień status linii",
            "Wybierz nowy status wskazanej linii sortującej.",
            "conveyors",
            [field],
            "Zapisz");
        if (values is null) return;

        await _api.PostAsync("/api/conveyors/" + lineId + "/status", new
        {
            status = ReadString(values, "status"),
        });
        await LoadAsync();
    }

    private async Task AssignPackageAsync()
    {
        var packages = ToOptions(await _api.GetArrayAsync("/api/lookups/packages"), obj =>
            NativeJson.GetText(obj, "packageNumber") + " · " + NativeJson.GetText(obj, "orderNumber"));
        var zones = ToOptions(await _api.GetArrayAsync("/api/lookups/sorting-zones"), obj =>
            NativeJson.GetText(obj, "name") + " (" + NativeJson.GetText(obj, "code") + ")");
        if (packages.Count == 0 || zones.Count == 0)
            throw new InvalidOperationException("Brak dostępnych paczek lub stref sortowania.");

        var fields = new[]
        {
            new NativeFormField
            {
                Key = "packageId",
                Label = "Paczka",
                Kind = NativeFormFieldKind.Choice,
                Options = packages,
                IsRequired = true,
            },
            new NativeFormField
            {
                Key = "sortingZoneId",
                Label = "Strefa sortowania",
                Kind = NativeFormFieldKind.Choice,
                Options = zones,
                IsRequired = true,
            },
        };
        var values = await NativeEntityFormPage.ShowAsync(
            this,
            "Przypisz paczkę",
            "Wybierz paczkę i docelową strefę sortowania.",
            "conveyors",
            fields);
        if (values is null) return;

        await _api.PostAsync("/api/conveyors/simulate/sort", new
        {
            packageId = ReadString(values, "packageId"),
            sortingZoneId = ReadString(values, "sortingZoneId"),
        });
        await DisplayAlert("Sortowanie", "Paczka została przypisana do strefy.", "OK");
        await LoadAsync();
    }

    private static IReadOnlyList<NativeFormOption> ToOptions(JsonArray options, Func<JsonObject, string> label) =>
        options.OfType<JsonObject>()
            .Select(obj => new NativeFormOption
            {
                Id = NativeJson.GetText(obj, "id", string.Empty),
                Label = label(obj),
            })
            .Where(item => !string.IsNullOrWhiteSpace(item.Id))
            .ToArray();

    private static string? ReadString(IReadOnlyDictionary<string, object?> values, string key) =>
        values.TryGetValue(key, out var value) ? value as string : null;
}
