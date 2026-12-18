using System.Globalization;

namespace ParcelFlow.Maui.Pages.Tools;

public sealed class SystemStatusPage : ToolsPage
{
    public SystemStatusPage(ParcelFlowApiClient api, SessionService session)
        : base(ToolKind.System, api, session)
    {
    }

    protected override Task LoadContentAsync() => LoadSystemAsync();

    private async Task LoadSystemAsync()
    {
        AddSection("Połączenie z API", "Stan usług i informacje o kliencie natywnym.", AppIcon.Network);
        AddMetric("Adres API", _api.BaseUrl, AppIcon.Cloud);
        AddMetric("Aplikacja", "ParcelFlow Native · 1.0", AppIcon.System);
        try
        {
            var health = await _api.GetAsync(ApiRoutes.Health);
            AddMetric("Health check", Json.Flatten(health), AppIcon.Activity);
        }
        catch (Exception exception)
        {
            AddText("Health check nieudany: " + exception.GetBaseException().Message, true);
        }

        try
        {
            var session = _session.Current ?? await _session.RefreshAsync();
            AddMetric("Sesja", session.IsAuthenticated ? "Aktywna" : "Niezalogowana", AppIcon.Activity);
            AddMetric("Persona", session.DisplayName ?? session.PersonaKey ?? "—", AppIcon.People);
            AddMetric("Tryb autoryzacji", session.AuthMode ?? "—", AppIcon.System);
            AddMetric("Role", string.Join(", ", session.Roles), AppIcon.People);
            AddMetric("Uprawnienia", session.Permissions.Length.ToString(CultureInfo.InvariantCulture), AppIcon.Check);
        }
        catch (Exception exception)
        {
            AddText("Nie udało się pobrać sesji: " + exception.GetBaseException().Message, true);
        }

        AddButton("Odśwież status", () => LoadAsync(), AppIcon.Refresh);
        Feedback.Text = "Informacje diagnostyczne aktualizowane na żądanie.";
    }
}
