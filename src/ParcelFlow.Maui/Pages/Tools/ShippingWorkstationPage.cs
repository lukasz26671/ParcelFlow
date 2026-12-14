using System.Globalization;
using System.Text.Json.Nodes;
using Microsoft.Maui.Storage;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Controls;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls.Shapes;
using Path = System.IO.Path;

namespace ParcelFlow.Maui;

public sealed class ShippingWorkstationPage : NativeToolsPage
{
    public ShippingWorkstationPage(ParcelFlowApiClient api, NativeSessionService session)
        : base("shipping-workstation", api, session)
    {
    }

    protected override Task LoadContentAsync()
    {
        return LoadShippingWorkstationAsync();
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
}
