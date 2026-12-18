using System.Globalization;
using System.Text.Json.Nodes;

namespace ParcelFlow.Maui.Pages.Tools;

public sealed class ShippingWorkstationPage : ToolsPage
{
    public ShippingWorkstationPage(ParcelFlowApiClient api, SessionService session)
        : base(ToolKind.ShippingWorkstation, api, session)
    {
    }

    protected override Task LoadContentAsync() => LoadShippingWorkstationAsync();

    private async Task LoadShippingWorkstationAsync()
    {
        AddSection("Stanowisko wysyłek", "Kolejka paczek gotowych do utworzenia przesyłki.", AppIcon.Shipments);
        var packages = await _api.GetArrayAsync(ApiRoutes.Lookups.Packages);
        var available = packages.OfType<JsonObject>()
            .Where(WorkflowGuards.IsShippablePackage)
            .ToArray();

        AddMetric("Paczki bez aktywnej wysyłki", available.Length.ToString(CultureInfo.InvariantCulture), AppIcon.Packages);
        if (available.Length == 0)
            AddText("Brak paczek oczekujących na wysyłkę.", false);

        foreach (var package in available.Take(20))
        {
            var packageId = Json.GetText(package, JsonFields.Id, string.Empty);
            AddRowCard(
                Json.GetText(package, JsonFields.PackageNumber),
                "Zamówienie " + Json.GetText(package, JsonFields.OrderNumber),
                StatusLabel.Translate(Json.GetText(package, JsonFields.Status, string.Empty), ResourceKind.Packages),
                async () => await ShipPackageAsync(packageId),
                AppIcon.Packages);
        }

        if (_session.Can(AppPermissions.ShipmentsCreate))
            AddButton("Utwórz wysyłkę", async () => await ShipPackageAsync(null), AppIcon.Add);
        else
            AddText("Sesja ma dostęp tylko do odczytu wysyłek.", false);

        Feedback.Text = "Dane paczek, przewoźników i stref pochodzą z API.";
    }

    private async Task ShipPackageAsync(string? preferredPackageId)
    {
        var packages = (await _api.GetArrayAsync(ApiRoutes.Lookups.Packages))
            .OfType<JsonObject>()
            .Where(WorkflowGuards.IsShippablePackage)
            .Select(item => new FormOption
            {
                Id = Json.GetText(item, JsonFields.Id, string.Empty),
                Label = Json.GetText(item, JsonFields.PackageNumber) + " · " + Json.GetText(item, JsonFields.OrderNumber),
            })
            .Where(item => !string.IsNullOrWhiteSpace(item.Id))
            .ToArray();
        var carriers = ApiLookups.ToOptions(
            await _api.GetArrayAsync(ApiRoutes.Lookups.Carriers),
            obj => Json.GetText(obj, JsonFields.Name));
        var zones = ApiLookups.ToOptions(
            await _api.GetArrayAsync(ApiRoutes.Lookups.SortingZones),
            obj => Json.GetText(obj, JsonFields.Name));
        var employees = ApiLookups.ToOptions(
            await _api.GetArrayAsync(ApiRoutes.Lookups.Employees),
            obj => Json.GetText(obj, JsonFields.DisplayName));
        if (packages.Length == 0 || carriers.Count == 0)
            throw new InvalidOperationException(
                "Do wysyłki potrzebna jest paczka w statusie Gotowa do przekazania (bez aktywnej wysyłki) oraz co najmniej jeden przewoźnik.");

        var packageField = FormFieldFactory.Choice("packageId", "Paczka", packages, required: true);
        packageField.SelectedOption = packages.FirstOrDefault(option => option.Id == preferredPackageId);
        var fields = new[]
        {
            packageField,
            FormFieldFactory.Choice("carrierId", "Przewoźnik", carriers, required: true),
            FormFieldFactory.Choice("sortingZoneId", "Strefa sortowania (opcjonalnie)", zones, optional: true),
            FormFieldFactory.Choice("employeeId", "Operator (opcjonalnie)", employees, optional: true),
            FormFieldFactory.Text("eventNotes", "Uwagi do początkowego zdarzenia", kind: FormFieldKind.Multiline),
        };

        var values = FormValues.From(await EntityFormPage.ShowAsync(
            this,
            "Nowa wysyłka",
            "Wybierz przewoźnika i uzupełnij opcjonalne dane początkowego zdarzenia.",
            Icons.Key(AppIcon.Shipments),
            fields));
        if (values is null)
            return;

        await _api.PostAsync(ApiRoutes.Shipments, new
        {
            packageId = values.String("packageId"),
            carrierId = values.String("carrierId"),
            sortingZoneId = values.String("sortingZoneId"),
            employeeId = values.String("employeeId"),
            eventNotes = values.String("eventNotes"),
        });

        await DisplayAlertAsync("Wysyłka", "Przesyłka została utworzona.", UiText.Ok);
        await LoadAsync(force: true);
    }
}
