using System.Text.Json.Nodes;
using ParcelFlow.Common;
using ParcelFlow.Domain.Entities.Warehouse;

namespace ParcelFlow.Maui.Pages.Tools;

public sealed class SortingWorkstationPage : ToolsPage
{
    public SortingWorkstationPage(ParcelFlowApiClient api, SessionService session)
        : base(ToolKind.SortingWorkstation, api, session)
    {
    }

    protected override Task LoadContentAsync() => LoadSortingWorkstationAsync();

    private async Task LoadSortingWorkstationAsync()
    {
        AddSection("Stan sortowni", "Sterowanie statusem linii i przypisywanie paczek do stref.", AppIcon.Conveyors);
        var lines = await _api.GetArrayAsync(ApiRoutes.Conveyors);
        foreach (var line in lines.OfType<JsonObject>())
        {
            var id = Json.GetText(line, JsonFields.Id, string.Empty);
            var name = Json.GetText(line, JsonFields.Name) + " · " + Json.GetText(line, JsonFields.Code);
            var subtitle = "Status: " + StatusLabel.Translate(
                Json.GetText(line, JsonFields.Status, string.Empty), ResourceKind.Conveyors);
            var meta = "Strefy: " + Json.GetText(line, JsonFields.ZoneCount);
            if (_session.Can(AppPermissions.SortationAssign))
                AddRowCard(name, subtitle, meta, async () => await ChangeLineStatusAsync(id), AppIcon.Conveyors);
            else
                AddStaticRow(name, subtitle, meta, AppIcon.Conveyors);
        }

        AddSection("Przypisanie paczki", "Wybierz paczkę i docelową strefę.", AppIcon.Packages);
        if (_session.Can(AppPermissions.SortationAssign))
            AddButton("Przypisz paczkę do strefy", AssignPackageAsync, AppIcon.Conveyors);
        else
            AddText("Sesja ma dostęp tylko do odczytu sortowni.", false);

        Feedback.Text = "Statusy linii i operacje sortowania są przesyłane do API.";
    }

    private async Task ChangeLineStatusAsync(string lineId)
    {
        var statuses = Enum.GetValues<ConveyorLineStatus>()
            .Select(status => new FormOption
            {
                Id = status.ToString(),
                Label = status.GetDisplayName(),
            })
            .ToArray();
        var field = FormFieldFactory.Choice(JsonFields.Status, "Status linii", statuses, required: true);
        var values = FormValues.From(await EntityFormPage.ShowAsync(
            this,
            UiText.ChangeConveyorStatusTitle,
            UiText.ChangeConveyorStatusSubtitle,
            Icons.Key(AppIcon.Conveyors),
            [field],
            UiText.Save));
        var status = values?.String(JsonFields.Status);
        if (string.IsNullOrWhiteSpace(status))
            return;

        await _api.PostAsync(ApiRoutes.ConveyorStatus(lineId), new { status });
        await LoadAsync(force: true);
    }

    private async Task AssignPackageAsync()
    {
        var packageRows = (await _api.GetArrayAsync(ApiRoutes.Lookups.Packages))
            .OfType<JsonObject>()
            .Where(WorkflowGuards.IsSortablePackage)
            .ToArray();
        var packages = ApiLookups.ToOptions(
            new JsonArray(packageRows.Select(obj => (JsonNode)obj.DeepClone()).ToArray()),
            obj => Json.GetText(obj, JsonFields.PackageNumber) + " · " + Json.GetText(obj, JsonFields.OrderNumber));
        var zones = ApiLookups.ToOptions(
            await _api.GetArrayAsync(ApiRoutes.Lookups.SortingZones),
            obj => Json.GetText(obj, JsonFields.Name) + " (" + Json.GetText(obj, JsonFields.Code) + ")");
        if (packages.Count == 0 || zones.Count == 0)
            throw new InvalidOperationException(
                "Brak paczek w statusie Utworzona/Spakowana albo brak stref sortowania.");

        var fields = new[]
        {
            FormFieldFactory.Choice("packageId", "Paczka", packages, required: true),
            FormFieldFactory.Choice("sortingZoneId", "Strefa sortowania", zones, required: true),
        };
        var values = FormValues.From(await EntityFormPage.ShowAsync(
            this,
            "Przypisz paczkę",
            "Wybierz paczkę i docelową strefę sortowania.",
            Icons.Key(AppIcon.Conveyors),
            fields));
        if (values is null)
            return;

        await _api.PostAsync(ApiRoutes.ConveyorsSimulateSort, new
        {
            packageId = values.String("packageId"),
            sortingZoneId = values.String("sortingZoneId"),
        });
        await DisplayAlertAsync(UiText.SortingTitle, UiText.SortingMessage, UiText.Ok);
        await LoadAsync(force: true);
    }
}
