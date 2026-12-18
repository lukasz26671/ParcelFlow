using Microsoft.Maui.Controls;

namespace ParcelFlow.Maui.Pages.Tools.Views;

public partial class SettingsFormView : ContentView
{
    public static readonly BindableProperty ThemeOptionsProperty =
        BindableProperty.Create(nameof(ThemeOptions), typeof(IReadOnlyList<string>), typeof(SettingsFormView),
            new[] { "Systemowy", "Jasny", "Ciemny" });

    public static readonly BindableProperty DensityOptionsProperty =
        BindableProperty.Create(nameof(DensityOptions), typeof(IReadOnlyList<string>), typeof(SettingsFormView),
            new[] { "Wygodny", "Zwarty" });

    public IReadOnlyList<string> ThemeOptions
    {
        get => (IReadOnlyList<string>)GetValue(ThemeOptionsProperty);
        set => SetValue(ThemeOptionsProperty, value);
    }

    public IReadOnlyList<string> DensityOptions
    {
        get => (IReadOnlyList<string>)GetValue(DensityOptionsProperty);
        set => SetValue(DensityOptionsProperty, value);
    }

    public Entry ApiUrl => ApiUrlEntry;
    public Picker Theme => ThemePicker;
    public Picker Density => DensityPicker;
    public Switch ShowCodes => ShowCodesSwitch;
    public Picker Persona => PersonaPicker;
    public Picker Impersonation => ImpersonationPicker;

    public event EventHandler? SaveClicked;
    public event EventHandler? RefreshClicked;

    public SettingsFormView()
    {
        InitializeComponent();
        SaveButton.Clicked += (_, args) => SaveClicked?.Invoke(this, args);
        RefreshButton.Clicked += (_, args) => RefreshClicked?.Invoke(this, args);
    }

    public void SetPersonas(IReadOnlyList<Persona> personas, string currentKey, string impersonationKey)
    {
        var items = personas.ToList();
        PersonaPicker.ItemsSource = items;
        PersonaPicker.ItemDisplayBinding = new Binding(nameof(ParcelFlow.Maui.Models.Persona.DisplayName));
        PersonaPicker.SelectedItem = items.FirstOrDefault(x => x.Key == currentKey) ?? items.FirstOrDefault();

        ImpersonationPicker.ItemsSource = items;
        ImpersonationPicker.ItemDisplayBinding = new Binding(nameof(ParcelFlow.Maui.Models.Persona.DisplayName));
        ImpersonationPicker.SelectedItem = items.FirstOrDefault(x => x.Key == impersonationKey);
    }

    public void SetCanImpersonate(bool canImpersonate) =>
        ImpersonationSection.IsVisible = canImpersonate;

    public void ShowPersonaMessage(string message)
    {
        PersonaFeedback.Text = message;
        PersonaFeedback.IsVisible = !string.IsNullOrWhiteSpace(message);
    }

    public void SetBusy(bool busy)
    {
        SaveButton.IsEnabled = !busy;
        RefreshButton.IsEnabled = !busy;
        SaveButton.Text = busy ? "Zapisywanie..." : "Zapisz ustawienia";
    }
}
