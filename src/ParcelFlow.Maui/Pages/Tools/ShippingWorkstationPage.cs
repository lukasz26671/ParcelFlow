using System.Globalization;
using System.Text.Json.Nodes;

namespace ParcelFlow.Maui;

public sealed class ShippingWorkstationPage : NativeToolsPage
{
    public ShippingWorkstationPage(ParcelFlowApiClient api, NativeSessionService session)
        : base("shipping-workstation", api, session)
    {
    }

    protected override Task LoadContentAsync() => LoadShippingWorkstationAsync();

    private async Task LoadShippingWorkstationAsync()
    {
        AddSection("Stanowisko wysyłek", "Kolejka paczek gotowych do utworzenia przesyłki.");
        var packages = await _api.GetArrayAsync("/api/lookups/packages");
        var available = packages.OfType<JsonObject>()
            .Where(item => !string.Equals(NativeJson.GetText(item, "hasActiveShipment", "false"), "true", StringComparison.OrdinalIgnoreCase))
            .ToArray();

        AddMetric("Paczki bez aktywnej wysyłki", available.Length.ToString(CultureInfo.InvariantCulture));
        if (available.Length == 0)
            AddText("Brak paczek oczekujących na wysyłkę.", false);

        foreach (var package in available.Take(20))
        {
            var packageId = NativeJson.GetText(package, "id", string.Empty);
            AddRowCard(
                NativeJson.GetText(package, "packageNumber"),
                "Zamówienie " + NativeJson.GetText(package, "orderNumber"),
                NativeStatusLabel.Translate(NativeJson.GetText(package, "status", string.Empty)),
                async () => await ShipPackageAsync(packageId),
                "packages");
        }

        if (_session.Can("Shipments.Create"))
            AddButton("Utwórz wysyłkę", async () => await ShipPackageAsync(null));
        else
            AddText("Sesja ma dostęp tylko do odczytu wysyłek.", false);

        _feedback.Text = "Dane paczek, przewoźników i stref pochodzą z API.";
    }

    private async Task ShipPackageAsync(string? preferredPackageId)
    {
        var packages = (await _api.GetArrayAsync("/api/lookups/packages"))
            .OfType<JsonObject>()
            .Where(item => !string.Equals(NativeJson.GetText(item, "hasActiveShipment", "false"), "true", StringComparison.OrdinalIgnoreCase))
            .Select(item => new NativeFormOption
            {
                Id = NativeJson.GetText(item, "id", string.Empty),
                Label = NativeJson.GetText(item, "packageNumber") + " · " + NativeJson.GetText(item, "orderNumber"),
            })
            .Where(item => !string.IsNullOrWhiteSpace(item.Id))
            .ToArray();
        var carriers = ToOptions(await _api.GetArrayAsync("/api/lookups/carriers"), obj => NativeJson.GetText(obj, "name"));
        var zones = ToOptions(await _api.GetArrayAsync("/api/lookups/sorting-zones"), obj => NativeJson.GetText(obj, "name"));
        var employees = ToOptions(await _api.GetArrayAsync("/api/lookups/employees"), obj => NativeJson.GetText(obj, "displayName"));
        if (packages.Length == 0 || carriers.Count == 0)
            throw new InvalidOperationException("Do wysyłki potrzebna jest gotowa paczka i co najmniej jeden przewoźnik.");

        var packageField = new NativeFormField
        {
            Key = "packageId",
            Label = "Paczka",
            Kind = NativeFormFieldKind.Choice,
            Options = packages,
            IsRequired = true,
            SelectedOption = packages.FirstOrDefault(option => option.Id == preferredPackageId),
        };
        var fields = new[]
        {
            packageField,
            Choice("carrierId", "Przewoźnik", carriers),
            Choice("sortingZoneId", "Strefa sortowania (opcjonalnie)", zones, optional: true),
            Choice("employeeId", "Operator (opcjonalnie)", employees, optional: true),
            new NativeFormField
            {
                Key = "eventNotes",
                Label = "Uwagi do początkowego zdarzenia",
                Kind = NativeFormFieldKind.Multiline,
                MaxLength = 512,
            },
        };

        var values = await NativeEntityFormPage.ShowAsync(
            this,
            "Nowa wysyłka",
            "Wybierz przewoźnika i uzupełnij opcjonalne dane początkowego zdarzenia.",
            "shipments",
            fields);
        if (values is null) return;

        await _api.PostAsync("/api/shipments", new
        {
            packageId = ReadString(values, "packageId"),
            carrierId = ReadString(values, "carrierId"),
            sortingZoneId = ReadString(values, "sortingZoneId"),
            employeeId = ReadString(values, "employeeId"),
            eventNotes = ReadString(values, "eventNotes"),
        });

        await DisplayAlert("Wysyłka", "Przesyłka została utworzona.", "OK");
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

    private static NativeFormField Choice(
        string key,
        string label,
        IReadOnlyList<NativeFormOption> options,
        bool optional = false) =>
        new()
        {
            Key = key,
            Label = label,
            Kind = optional ? NativeFormFieldKind.OptionalChoice : NativeFormFieldKind.Choice,
            Options = options,
            IsRequired = !optional,
            Placeholder = optional ? "Nie wybieraj" : "Wybierz pozycję",
        };

    private static string? ReadString(IReadOnlyDictionary<string, object?> values, string key) =>
        values.TryGetValue(key, out var value) ? value as string : null;
}
