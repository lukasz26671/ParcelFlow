using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;

namespace ParcelFlow.Maui;

public partial class App : Application
{
    private readonly AppShell _appShell;
    private string _themePreference = "dark";

    public App(AppShell appShell)
    {
        InitializeComponent();
        _appShell = appShell;

        _themePreference = Preferences.Default.Get("ParcelFlow.Theme", "dark");
        ApplyTheme(_themePreference);
        RequestedThemeChanged += (_, args) =>
        {
            if (_themePreference == "system")
            {
                ReplaceThemeDictionary(args.RequestedTheme);
            }
        };
    }

    public void SetTheme(string theme)
    {
        _themePreference = theme is "light" or "system" ? theme : "dark";
        Preferences.Default.Set("ParcelFlow.Theme", _themePreference);
        ApplyTheme(_themePreference);
    }

    private void ApplyTheme(string theme)
    {
        UserAppTheme = theme switch
        {
            "light" => AppTheme.Light,
            "system" => AppTheme.Unspecified,
            _ => AppTheme.Dark,
        };

        var selectedTheme = theme == "system" ? RequestedTheme : theme == "light" ? AppTheme.Light : AppTheme.Dark;
        ReplaceThemeDictionary(selectedTheme);
    }

    private void ReplaceThemeDictionary(AppTheme theme)
    {
        var dictionaries = Resources.MergedDictionaries;
        var current = dictionaries.FirstOrDefault(dictionary => dictionary is LightTheme or DarkTheme);
        if (current is not null)
        {
            dictionaries.Remove(current);
        }

        dictionaries.Insert(1, theme == AppTheme.Light ? new LightTheme() : new DarkTheme());
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(_appShell)
        {
            Title = "ParcelFlow | Native",
        };
    }
}
