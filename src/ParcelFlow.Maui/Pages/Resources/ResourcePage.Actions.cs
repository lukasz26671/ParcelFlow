using System.Text.Json.Nodes;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Storage;
using ParcelFlow.Domain.Entities.Warehouse;
using Path = System.IO.Path;

namespace ParcelFlow.Maui.Pages.Resources;

public partial class ResourcePage
{
    private async Task BuildDetailActionsAsync(ListRow row, JsonObject detail)
    {
        var status = Json.GetText(detail, JsonFields.Status, string.Empty);

        if (_kind == ResourceKind.Exceptions &&
            HasPermission(AppPermissions.IncidentsResolve) &&
            WorkflowGuards.CanResolveException(status))
        {
            AddAction(UiText.ResolveIncident, AppIcon.Check, async () =>
            {
                await _api.PostAsync(ApiRoutes.ExceptionResolve(row.Id));
                await ReloadAfterMutationAsync(row.Id);
                await DisplayAlertAsync(UiText.IncidentResolvedTitle, UiText.IncidentResolvedMessage, UiText.Ok);
            });
        }

        if (_kind == ResourceKind.Conveyors && HasPermission(AppPermissions.SortationAssign))
        {
            AddAction(UiText.ChangeLineStatus, AppIcon.Activity, async () => await ChangeConveyorStatusAsync(row));
            if (WorkflowGuards.CanAssignSortingOnLine(status))
                AddAction(UiText.AssignSorting, AppIcon.Conveyors, SortPackageAsync);
        }

        if (_kind == ResourceKind.Packages && HasPermission(AppPermissions.PackagesLabelPrint))
        {
            AddAction(UiText.DownloadLabelPdf, AppIcon.Download, async () =>
            {
                var bytes = await _api.DownloadAsync(ApiRoutes.PackageLabel(row.Id));
                var filePath = Path.Combine(FileSystem.CacheDirectory, "parcelflow-label-" + row.Id + ".pdf");
                await File.WriteAllBytesAsync(filePath, bytes);
                await Launcher.Default.OpenAsync(new OpenFileRequest(
                    UiText.PackageLabelTitle,
                    new ReadOnlyFile(filePath)));
            });
            AddAction(UiText.RefreshDetails, AppIcon.Refresh, async () => await SelectAgainAsync(row));
        }

        AddRelationActions(detail);
        await Task.CompletedTask;
    }

    private void AddRelationActions(JsonObject detail)
    {
        foreach (var link in EntityRelations.FromDetail(detail))
        {
            if (link.Kind == _kind &&
                string.Equals(link.EntityId, Json.GetText(detail, JsonFields.Id, string.Empty),
                    StringComparison.OrdinalIgnoreCase))
                continue;

            var caption = link.ActionLabel + ": " + link.DisplayLabel;
            AddAction(caption, AppIcon.Open, async () =>
            {
                await ResourceNavigator.OpenAsync(
                    this,
                    link.Kind,
                    _api,
                    _session,
                    link.EntityId,
                    searchHint: link.DisplayLabel);
            }, primary: false);
        }
    }

    private void AddAction(string title, AppIcon icon, Func<Task> action, bool primary = true)
    {
        var button = new Button { Text = title };
        Icons.Apply(button, icon, primary);
        button.Clicked += async (_, _) =>
        {
            try
            {
                await action();
            }
            catch (Exception exception)
            {
                await DisplayAlertAsync(UiText.OperationFailedTitle, exception.GetBaseException().Message, UiText.Ok);
            }
        };
        DetailActions.Add(button);
    }

    private async Task SelectAgainAsync(ListRow row)
    {
        await ReloadAfterMutationAsync(row.Id);
        var refreshed = _rows.FirstOrDefault(x => x.Id == row.Id);
        if (refreshed is not null)
            ResourceCollection.SelectedItem = refreshed;
    }

    private async Task ChangeConveyorStatusAsync(ListRow row)
    {
        var statuses = Enum.GetValues<ConveyorLineStatus>()
            .Select(status => new FormOption
            {
                Id = status.ToString(),
                Label = ParcelFlow.Common.EnumExtensions.GetDisplayName(status) + " (" + status + ")",
            })
            .ToArray();
        var field = FormFieldFactory.Choice(JsonFields.Status, UiText.NewStatusLabel, statuses, required: true);
        var result = FormValues.From(await EntityFormPage.ShowAsync(
            this,
            UiText.ChangeConveyorStatusTitle,
            UiText.ChangeConveyorStatusSubtitle,
            Icons.Key(AppIcon.Conveyors),
            [field],
            UiText.Save));
        var status = result?.String(JsonFields.Status);
        if (string.IsNullOrWhiteSpace(status))
            return;

        await _api.PostAsync(ApiRoutes.ConveyorStatus(row.Id), new { status });
        await ReloadAfterMutationAsync(row.Id);
    }

    private async Task SortPackageAsync()
    {
        var packages = await _api.GetArrayAsync(ApiRoutes.Lookups.Packages);
        var sortable = new JsonArray(
            packages.OfType<JsonObject>()
                .Where(WorkflowGuards.IsSortablePackage)
                .Select(obj => (JsonNode)obj.DeepClone())
                .ToArray());
        if (sortable.Count == 0)
            throw new InvalidOperationException(
                "Brak paczek w statusie umożliwiającym sortowanie (Utworzona / Spakowana).");

        var zones = await _api.GetArrayAsync(ApiRoutes.Lookups.SortingZones);
        var packageId = await ApiLookups.ChooseIdAsync(this, sortable, UiText.ChoosePackage, obj =>
            Json.GetText(obj, JsonFields.PackageNumber) + " · " + Json.GetText(obj, JsonFields.OrderNumber));
        var zoneId = await ApiLookups.ChooseIdAsync(this, zones, UiText.ChooseZone, obj =>
            Json.GetText(obj, JsonFields.Name) + " (" + Json.GetText(obj, JsonFields.Code) + ")");
        if (packageId is null || zoneId is null)
            return;

        await _api.PostAsync(ApiRoutes.ConveyorsSimulateSort, new { packageId, sortingZoneId = zoneId });
        await ReloadAfterMutationAsync();
        await DisplayAlertAsync(UiText.SortingTitle, UiText.SortingMessage, UiText.Ok);
    }
}
