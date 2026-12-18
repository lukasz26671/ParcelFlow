using ParcelFlow.Maui.Services.Forms;

namespace ParcelFlow.Maui.Pages.Resources.Creators;

internal sealed class ShipmentCreator : IResourceCreator
{
    public async Task<ResourceCreateResult?> CreateAsync(Page host, ParcelFlowApiClient api)
    {
        var packageRows = (await api.GetArrayAsync(ApiRoutes.Lookups.Packages))
            .OfType<System.Text.Json.Nodes.JsonObject>()
            .Where(WorkflowGuards.IsShippablePackage)
            .ToArray();
        var packages = ApiLookups.ToOptions(
            new System.Text.Json.Nodes.JsonArray(packageRows.Select(obj => (System.Text.Json.Nodes.JsonNode)obj.DeepClone()).ToArray()),
            obj => Json.GetText(obj, JsonFields.PackageNumber) + " · " + Json.GetText(obj, JsonFields.OrderNumber));
        var carriers = ApiLookups.ToOptions(
            await api.GetArrayAsync(ApiRoutes.Lookups.Carriers),
            obj => Json.GetText(obj, JsonFields.Name));
        var zones = ApiLookups.ToOptions(
            await api.GetArrayAsync(ApiRoutes.Lookups.SortingZones),
            obj => Json.GetText(obj, JsonFields.Name));
        var employees = ApiLookups.ToOptions(
            await api.GetArrayAsync(ApiRoutes.Lookups.Employees),
            obj => Json.GetText(obj, JsonFields.DisplayName));
        if (packages.Count == 0 || carriers.Count == 0)
            throw new InvalidOperationException(
                "Do wysyłki potrzebna jest paczka w statusie Gotowa do przekazania (bez aktywnej wysyłki) oraz co najmniej jeden przewoźnik.");

        var fields = new[]
        {
            FormFieldFactory.Choice("packageId", "Paczka", packages, required: true),
            FormFieldFactory.Choice("carrierId", "Przewoźnik", carriers, required: true),
            FormFieldFactory.Choice("sortingZoneId", "Strefa sortowania (opcjonalnie)", zones, optional: true),
            FormFieldFactory.Choice("employeeId", "Operator (opcjonalnie)", employees, optional: true),
            FormFieldFactory.Text("eventNotes", "Uwagi do zdarzenia początkowego", kind: FormFieldKind.Multiline),
        };
        var values = FormValues.From(await EntityFormPage.ShowAsync(
            host,
            "Nowa wysyłka",
            "Przygotuj przesyłkę i wybierz przewoźnika.",
            Icons.Key(AppIcon.Shipments),
            fields));
        if (values is null)
            return null;

        var created = await api.PostAsync(ApiRoutes.Shipments, new
        {
            packageId = values.String("packageId"),
            carrierId = values.String("carrierId"),
            sortingZoneId = values.String("sortingZoneId"),
            employeeId = values.String("employeeId"),
            eventNotes = values.String("eventNotes"),
        });
        return new ResourceCreateResult(Json.TryGetEntityId(created));
    }
}
