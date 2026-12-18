using Microsoft.Maui.Storage;

namespace ParcelFlow.Maui.Pages.Tools;

public sealed class SettingsPage : ToolsPage
{
    private SettingsFormView? _form;
    private IReadOnlyList<Persona> _personas = [];

    public SettingsPage(ParcelFlowApiClient api, SessionService session)
        : base(ToolKind.Settings, api, session)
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
        Body.Add(_form);

        try
        {
            _personas = await _session.GetPersonasAsync();
            var currentPersona = Preferences.Default.Get(ParcelFlowApiClient.DemoPersonaPreferenceKey, "admin");
            var impersonation = Preferences.Default.Get(ParcelFlowApiClient.ImpersonationPreferenceKey, string.Empty);
            _form.SetPersonas(_personas, currentPersona, impersonation);
            _form.SetCanImpersonate(_session.Can(AppPermissions.UsersManage));
            if (_personas.Count == 0)
                _form.ShowPersonaMessage("API nie udostępnia listy person demo w tym środowisku.");
        }
        catch (Exception exception)
        {
            _form.ShowPersonaMessage("Persony demo niedostępne: " + exception.GetBaseException().Message);
        }

        Feedback.Text = "Ustawienia są lokalne. Operacje biznesowe i autoryzacja nadal przechodzą przez API.";
    }

    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        if (_form is null)
            return;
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
                app.SetTheme(theme);

            var canManageUsers = _session.Can(AppPermissions.UsersManage);
            var currentPersona = Preferences.Default.Get(ParcelFlowApiClient.DemoPersonaPreferenceKey, "admin");
            var selectedPersona = _form.Persona.SelectedItem as Persona;
            var personaChanged = selectedPersona is not null && selectedPersona.Key != currentPersona;

            if (personaChanged)
                _session.SwitchPersona(selectedPersona!.Key);
            else if (canManageUsers)
            {
                if (_form.Impersonation.SelectedItem is Persona impersonated)
                    _session.StartImpersonation(impersonated.Key);
                else
                    _session.StopImpersonation();
            }

            await RefreshSessionAsync();
            Feedback.Text = "Ustawienia zapisane.";
            Feedback.SetDynamicResource(Label.TextColorProperty, "AppSuccess");
        }
        catch (Exception exception)
        {
            Feedback.Text = "Nie udało się zapisać ustawień: " + exception.GetBaseException().Message;
            Feedback.SetDynamicResource(Label.TextColorProperty, "AppDanger");
        }
        finally
        {
            _form.SetBusy(false);
        }
    }

    private async void OnRefreshClicked(object? sender, EventArgs e)
    {
        if (_form is null)
            return;
        _form.SetBusy(true);
        try
        {
            await RefreshSessionAsync();
            Feedback.Text = "Sesja odświeżona.";
            Feedback.SetDynamicResource(Label.TextColorProperty, "AppSuccess");
        }
        catch (Exception exception)
        {
            Feedback.Text = "Nie udało się odświeżyć sesji: " + exception.GetBaseException().Message;
            Feedback.SetDynamicResource(Label.TextColorProperty, "AppDanger");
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
            await shell.RefreshNavigationAsync(navigateToDefault: false);
    }
}
