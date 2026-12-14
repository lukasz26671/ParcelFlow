using System.Globalization;
using System.Text.Json.Nodes;
using Microsoft.Maui.Storage;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Controls;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls.Shapes;
using Path = System.IO.Path;

namespace ParcelFlow.Maui;

public sealed class SystemStatusPage : NativeToolsPage
{
    public SystemStatusPage(ParcelFlowApiClient api, NativeSessionService session)
        : base("system", api, session)
    {
    }

    protected override Task LoadContentAsync()
    {
        return LoadSystemAsync();
    }

    private async Task LoadSystemAsync()
    {
        AddSection("Połączenie z API", "Stan usług i informacje o kliencie natywnym.");
        AddMetric("Adres API", _api.BaseUrl);
        AddMetric("Aplikacja", "ParcelFlow Native · 1.0");
        try
        {
            var health = await _api.GetAsync("/health");
            AddMetric("Health check", NativeJson.Flatten(health));
        }
        catch (Exception exception)
        {
            AddText("Health check nieudany: " + exception.GetBaseException().Message, true);
        }

        try
        {
            var session = _session.Current ?? await _session.RefreshAsync();
            AddMetric("Sesja", session.IsAuthenticated ? "Aktywna" : "Niezalogowana");
            AddMetric("Persona", session.DisplayName ?? session.PersonaKey ?? "—");
            AddMetric("Tryb autoryzacji", session.AuthMode ?? "—");
            AddMetric("Role", string.Join(", ", session.Roles));
            AddMetric("Uprawnienia", session.Permissions.Length.ToString(CultureInfo.InvariantCulture));
        }
        catch (Exception exception)
        {
            AddText("Nie udało się pobrać sesji: " + exception.GetBaseException().Message, true);
        }

        AddButton("Odśwież status", LoadAsync);
        _feedback.Text = "Informacje diagnostyczne aktualizowane na żądanie.";
    }
}
