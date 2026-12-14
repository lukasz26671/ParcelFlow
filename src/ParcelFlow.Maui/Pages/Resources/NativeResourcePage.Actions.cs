using System.Globalization;
using System.Text.Json.Nodes;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Storage;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls.Shapes;
using Path = System.IO.Path;

namespace ParcelFlow.Maui;

public partial class NativeResourcePage
{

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
}
