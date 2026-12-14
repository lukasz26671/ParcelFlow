using System.Globalization;
using System.Text.Json.Nodes;
using Microsoft.Maui.Storage;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Controls;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls.Shapes;
using Path = System.IO.Path;

namespace ParcelFlow.Maui;

public sealed class SortingWorkstationPage : NativeToolsPage
{
    public SortingWorkstationPage(ParcelFlowApiClient api, NativeSessionService session)
        : base("sorting-workstation", api, session)
    {
    }

    protected override Task LoadContentAsync()
    {
        return LoadSortingWorkstationAsync();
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
}
