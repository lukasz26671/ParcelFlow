using System.Globalization;
using System.Text.Json.Nodes;
using Microsoft.Maui.Storage;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Controls;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls.Shapes;
using Path = System.IO.Path;

namespace ParcelFlow.Maui;

public partial class NativeToolsPage
{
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

    private async Task LoadSettingsAsync()
    {
        AddSection("Połączenie", "Adres serwera API jest przechowywany lokalnie na tym urządzeniu.");
        _apiUrlEntry = new Entry
        {
            Text = _api.BaseUrl,
            Placeholder = "https://localhost:7183",
            TextColor = Colors.White,
            BackgroundColor = Color.FromArgb("#172235"),
        };
        AddLabeledControl("Adres bazowy API", _apiUrlEntry);

        AddSection("Wygląd", "Preferencje interfejsu nie są wysyłane na serwer.");
        _themePicker = new Picker
        {
            Title = "Motyw",
            ItemsSource = new[] { "Systemowy", "Jasny", "Ciemny" },
            SelectedIndex = Preferences.Default.Get("ParcelFlow.Theme", "dark") switch
            {
                "light" => 1,
                "system" => 0,
                _ => 2,
            },
            TextColor = Colors.White,
        };
        AddLabeledControl("Motyw", _themePicker);

        _densityPicker = new Picker
        {
            Title = "Gęstość",
            ItemsSource = new[] { "Wygodny", "Zwarty" },
            SelectedIndex = Preferences.Default.Get("ParcelFlow.Density", "comfortable") == "compact" ? 1 : 0,
            TextColor = Colors.White,
        };
        AddLabeledControl("Gęstość list", _densityPicker);

        _showCodesSwitch = new Switch
        {
            IsToggled = Preferences.Default.Get("ParcelFlow.ShowErrorCodes", false),
            OnColor = Color.FromArgb("#2563EB"),
        };
        AddLabeledControl("Pokazuj techniczne kody błędów", _showCodesSwitch);

        AddSection("Użytkownicy demo", "Zmiana persony jest lokalna. API nadal egzekwuje uprawnienia.");
        try
        {
            _personas = await _session.GetPersonasAsync();
            if (_personas.Count > 0)
            {
                var currentKey = Preferences.Default.Get(ParcelFlowApiClient.DemoPersonaPreferenceKey, "admin");
                _personaPicker = new Picker
                {
                    Title = "Persona",
                    ItemsSource = _personas.ToList(),
                    ItemDisplayBinding = new Binding(nameof(NativePersona.DisplayName)),
                    SelectedItem = _personas.FirstOrDefault(x => x.Key == currentKey) ?? _personas[0],
                    TextColor = Colors.White,
                };
                AddLabeledControl("Zaloguj jako", _personaPicker);

                _impersonationPicker = new Picker
                {
                    Title = "Impersonacja",
                    ItemsSource = _personas.ToList(),
                    ItemDisplayBinding = new Binding(nameof(NativePersona.DisplayName)),
                    SelectedItem = _personas.FirstOrDefault(x =>
                        x.Key == Preferences.Default.Get(ParcelFlowApiClient.ImpersonationPreferenceKey, string.Empty)),
                    TextColor = Colors.White,
                };
                if (_session.Current?.Permissions.Contains("Users.Manage", StringComparer.OrdinalIgnoreCase) == true)
                {
                    AddLabeledControl("Impersonuj (admin)", _impersonationPicker);
                }
            }
            else
            {
                AddText("API nie udostępnia listy person demo w tym środowisku.", false);
            }
        }
        catch (Exception exception)
        {
            AddText("Persony demo niedostępne: " + exception.GetBaseException().Message, false);
        }

        AddButton("Zapisz ustawienia", SaveSettingsAsync);
        AddButton("Odśwież sesję", RefreshSessionAsync);
        _feedback.Text = "Ustawienia interfejsu są lokalne. Operacje biznesowe nadal przechodzą przez API.";
    }

    private async Task SaveSettingsAsync()
    {
        if (_apiUrlEntry is not null && !string.IsNullOrWhiteSpace(_apiUrlEntry.Text))
        {
            _api.SetBaseUrl(_apiUrlEntry.Text);
        }

        var theme = _themePicker?.SelectedIndex switch
        {
            1 => "light",
            0 => "system",
            _ => "dark",
        };
        Preferences.Default.Set("ParcelFlow.Theme", theme);
        Preferences.Default.Set("ParcelFlow.Density", _densityPicker?.SelectedIndex == 1 ? "compact" : "comfortable");
        Preferences.Default.Set("ParcelFlow.ShowErrorCodes", _showCodesSwitch?.IsToggled ?? false);

        if (Application.Current is not null)
        {
            Application.Current.UserAppTheme = theme switch
            {
                "light" => AppTheme.Light,
                "dark" => AppTheme.Dark,
                _ => AppTheme.Unspecified,
            };
        }

        var canManageUsers = _session.Current?.Permissions.Contains(
            "Users.Manage", StringComparer.OrdinalIgnoreCase) == true;
        var currentPersona = Preferences.Default.Get(ParcelFlowApiClient.DemoPersonaPreferenceKey, "admin");
        var selectedPersona = _personaPicker?.SelectedItem as NativePersona;
        var personaChanged = selectedPersona is not null && selectedPersona.Key != currentPersona;

        if (personaChanged)
        {
            _session.SwitchPersona(selectedPersona!.Key);
        }
        else if (canManageUsers && _impersonationPicker is not null)
        {
            if (_impersonationPicker.SelectedItem is NativePersona impersonated)
            {
                _session.StartImpersonation(impersonated.Key);
            }
            else
            {
                _session.StopImpersonation();
            }
        }

        await RefreshSessionAsync();
        await DisplayAlert("Ustawienia", "Zapisano ustawienia lokalne.", "OK");
    }

    private async Task RefreshSessionAsync()
    {
        await _session.RefreshAsync();
        if (Shell.Current is AppShell shell)
        {
            await shell.RefreshNavigationAsync(navigateToDefault: true);
        }
        _feedback.Text = "Sesja odświeżona.";
    }

    private async Task<JsonArray> SafeArrayAsync(string path)
    {
        try
        {
            return await _api.GetArrayAsync(path);
        }
        catch
        {
            return new JsonArray();
        }
    }

    private async Task<string?> ChooseIdAsync(JsonArray options, string title, Func<JsonObject, string> label)
    {
        var values = options.OfType<JsonObject>()
            .Select(obj => (Id: NativeJson.GetText(obj, "id", string.Empty), Label: label(obj)))
            .Where(item => !string.IsNullOrWhiteSpace(item.Id))
            .ToArray();
        if (values.Length == 0)
        {
            await DisplayAlert(title, "Brak dostępnych pozycji w API.", "OK");
            return null;
        }

        var selected = await DisplayActionSheet(title, "Anuluj", null, values.Select(item => item.Label).ToArray());
        if (string.IsNullOrWhiteSpace(selected) || selected == "Anuluj") return null;
        return values.FirstOrDefault(item => item.Label == selected).Id;
    }

    private async Task<int> PromptPositiveIntegerAsync(string title, string message, string defaultValue)
    {
        var value = await DisplayPromptAsync(title, message, "OK", "Anuluj", initialValue: defaultValue, keyboard: Keyboard.Numeric);
        if (value is null) return int.Parse(defaultValue, CultureInfo.InvariantCulture);
        if (!int.TryParse(value, out var result) || result <= 0)
            throw new InvalidOperationException("Wartość musi być dodatnią liczbą całkowitą.");
        return result;
    }
}
