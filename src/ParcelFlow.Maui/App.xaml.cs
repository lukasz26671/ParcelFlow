namespace ParcelFlow.Maui;

public partial class App : Microsoft.Maui.Controls.Application
{
    private readonly AppShell _appShell;

    public App(AppShell appShell)
    {
        InitializeComponent();
        _appShell = appShell;

        var theme = Microsoft.Maui.Storage.Preferences.Default.Get("ParcelFlow.Theme", "dark");
        UserAppTheme = theme switch
        {
            "light" => AppTheme.Light,
            "system" => AppTheme.Unspecified,
            _ => AppTheme.Dark,
        };
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(_appShell)
        {
            Title = "ParcelFlow | Native",
        };
    }
}
