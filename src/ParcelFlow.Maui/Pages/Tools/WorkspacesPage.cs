using System.Globalization;
using System.Text.Json.Nodes;
using Microsoft.Maui.Storage;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Controls;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls.Shapes;
using Path = System.IO.Path;

namespace ParcelFlow.Maui;

public sealed class WorkspacesPage : NativeToolsPage
{
    public WorkspacesPage(ParcelFlowApiClient api, NativeSessionService session)
        : base("work", api, session)
    {
    }

    protected override Task LoadContentAsync()
    {
        return LoadWorkspacesAsync();
    }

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
}
