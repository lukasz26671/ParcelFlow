namespace ParcelFlow.Maui.Pages.Tools;

public sealed class WorkspacesPage : ToolsPage
{
    public WorkspacesPage(ParcelFlowApiClient api, SessionService session)
        : base(ToolKind.Workspaces, api, session)
    {
    }

    protected override Task LoadContentAsync() => LoadWorkspacesAsync();

    private async Task LoadWorkspacesAsync()
    {
        var current = _session.Current ?? await _session.RefreshAsync();
        var available = Workspaces.All.Where(workspace => workspace.IsAvailable(current.Permissions)).ToArray();

        AddSection(
            "Witaj",
            string.IsNullOrWhiteSpace(current.DisplayName)
                ? "Wybierz obszar pracy dostępny dla tej sesji."
                : current.DisplayName + " · " + (current.JobTitle ?? "ParcelFlow"),
            AppIcon.Work);

        foreach (var workspace in available)
        {
            AddRowCard(
                workspace.Title,
                workspace.Description,
                "Otwórz obszar pracy",
                async () => await Shell.Current.GoToAsync(workspace.Route),
                Icons.ForRouteIcon(workspace.Id));
        }

        if (available.Length == 0)
        {
            AddText("Brak dostępnych obszarów dla tej persony.", true);
            AddButton("Otwórz ustawienia", async () => await Shell.Current.GoToAsync(ShellRoutes.Settings), AppIcon.Settings);
        }

        Feedback.Text = "Dostępne obszary: " + available.Length;
    }
}
