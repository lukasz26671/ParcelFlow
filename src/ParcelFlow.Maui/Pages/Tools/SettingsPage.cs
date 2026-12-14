using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;

namespace ParcelFlow.Maui;

public sealed class SettingsPage : NativeToolsPage
{
    private SettingsFormView? _form;
    private IReadOnlyList<NativePersona> _personas = [];

    public SettingsPage(ParcelFlowApiClient api, NativeSessionService session)
        : base("settings", api, session)
    {
    }

    protected override async Task LoadContentAsync()
    {
        _form = new SettingsFormView();
        _form.ApiUrl.Text = _api.BaseUrl;
        _form.Theme.SelectedIndex = Preferences.Default.Get("ParcelFlow.Theme", "dark") switch
        {
            "light" => 1,
            "system" => 0,
            _ => 2,
        };
        _form.Density.SelectedIndex = Preferences.Default.Get("ParcelFlow.Density", "comfortable") == "compact" ? 1 : 0;
        _form.ShowCodes.IsToggled = Preferences.Default.Get("ParcelFlow.ShowErrorCodes", false);
        _form.SaveClicked += OnSaveClicked;
        _form.RefreshClicked += OnRefreshClicked;
        _body.Add(_form);

        try
        {
            _personas = await _session.GetPersonasAsync();
            var currentPersona = Preferences.Default.Get(ParcelFlowApiClient.DemoPersonaPreferenceKey, "admin");
            var impersonation = Preferences.Default.Get(ParcelFlowApiClient.ImpersonationPreferenceKey, string.Empty);
            _form.SetPersonas(_personas, currentPersona, impersonation);
            _form.SetCanImpersonate(_session.Current?.Permissions.Contains(
                "Users.Manage", StringComparer.OrdinalIgnoreCase) == true);
            if (_personas.Count == 0)
            {
                _form.ShowPersonaMessage("API nie udostępnia listy person demo w tym środowisku.");
            }
        }
        catch (Exception exception)
        {
            _form.ShowPersonaMessage("Persony demo niedostępne: " + exception.GetBaseException().Message);
        }

        _feedback.Text = "Ustawienia są lokalne. Operacje biznesowe i autoryzacja nadal przechodzą przez API.";
    }

    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        if (_form is null) return;
        _form.SetBusy(true);
        try
        {
            if (!Uri.TryCreate(_form.ApiUrl.Text?.Trim(), UriKind.Absolute, out var apiUri) ||
                (apiUri.Scheme != Uri.UriSchemeHttp && apiUri.Scheme != Uri.UriSchemeHttps))
            {
                _form.ApiUrl.Focus();
                throw new InvalidOperationException("Podaj poprawny adres API, np. https://localhost:7183.");
            }

            _api.SetBaseUrl(apiUri.ToString());
            var theme = _form.Theme.SelectedIndex switch
            {
                1 => "light",
                0 => "system",
                _ => "dark",
            };
            Preferences.Default.Set("ParcelFlow.Density", _form.Density.SelectedIndex == 1 ? "compact" : "comfortable");
            Preferences.Default.Set("ParcelFlow.ShowErrorCodes", _form.ShowCodes.IsToggled);
            if (Application.Current is App app)
            {
                app.SetTheme(theme);
            }

            var canManageUsers = _session.Current?.Permissions.Contains(
                "Users.Manage", StringComparer.OrdinalIgnoreCase) == true;
            var currentPersona = Preferences.Default.Get(ParcelFlowApiClient.DemoPersonaPreferenceKey, "admin");
            var selectedPersona = _form.Persona.SelectedItem as NativePersona;
            var personaChanged = selectedPersona is not null && selectedPersona.Key != currentPersona;

            if (personaChanged)
            {
                _session.SwitchPersona(selectedPersona!.Key);
            }
            else if (canManageUsers)
            {
                if (_form.Impersonation.SelectedItem is NativePersona impersonated)
                {
                    _session.StartImpersonation(impersonated.Key);
                }
                else
                {
                    _session.StopImpersonation();
                }
            }

            await RefreshSessionAsync();
            _feedback.Text = "Ustawienia zapisane.";
            _feedback.TextColor = (Color)Application.Current!.Resources["AppSuccess"];
        }
        catch (Exception exception)
        {
            _feedback.Text = "Nie udało się zapisać ustawień: " + exception.GetBaseException().Message;
            _feedback.TextColor = (Color)Application.Current!.Resources["AppDanger"];
        }
        finally
        {
            _form.SetBusy(false);
        }
    }

    private async void OnRefreshClicked(object? sender, EventArgs e)
    {
        if (_form is null) return;
        _form.SetBusy(true);
        try
        {
            await RefreshSessionAsync();
            _feedback.Text = "Sesja odświeżona.";
            _feedback.TextColor = (Color)Application.Current!.Resources["AppSuccess"];
        }
        catch (Exception exception)
        {
            _feedback.Text = "Nie udało się odświeżyć sesji: " + exception.GetBaseException().Message;
            _feedback.TextColor = (Color)Application.Current!.Resources["AppDanger"];
        }
        finally
        {
            _form.SetBusy(false);
        }
    }

    private async Task RefreshSessionAsync()
    {
        await _session.RefreshAsync();
        if (Shell.Current is AppShell shell)
        {
            await shell.RefreshNavigationAsync(navigateToDefault: false);
        }
    }
}
