using Microsoft.Maui.Storage;

namespace ParcelFlow.Maui;

public partial class MainPage : ContentPage
{
    private readonly LabDataService _dataService;

    public MainPage(LabDataService dataService)
    {
        InitializeComponent();
        _dataService = dataService;
    }

    private async void OnCheckConnectionClicked(object? sender, EventArgs e)
    {
        ConnectionStatusLabel.Text = "Łączenie z SQL Server...";
        try
        {
            var connected = await _dataService.CanConnectAsync();
            ConnectionStatusLabel.Text = connected
                ? "Połączenie z bazą ParcelFlow działa."
                : "Nie udało się połączyć z bazą. Sprawdź SQL Server i connection string.";
            ConnectionStatusLabel.TextColor = connected ? Color.FromArgb("#4ADE80") : Color.FromArgb("#FCA5A5");
        }
        catch (Exception exception)
        {
            ConnectionStatusLabel.Text = $"Błąd połączenia: {exception.GetBaseException().Message}";
            ConnectionStatusLabel.TextColor = Color.FromArgb("#FCA5A5");
        }
    }

    private async void OnConfigureConnectionClicked(object? sender, EventArgs e)
    {
        var current = Environment.GetEnvironmentVariable("ConnectionStrings__ParcelFlow")
            ?? Preferences.Default.Get(
                "ParcelFlow.ConnectionString",
                @"Server=(localdb)\MSSQLLocalDB;Database=ParcelFlow;Trusted_Connection=True;TrustServerCertificate=True;");

        var connectionString = await DisplayPromptAsync(
            "SQL Server",
            "Podaj connection string ParcelFlow. Zmiana zacznie działać po ponownym uruchomieniu aplikacji.",
            "Zapisz",
            "Anuluj",
            initialValue: current,
            maxLength: 1000);

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return;
        }

        Preferences.Default.Set("ParcelFlow.ConnectionString", connectionString.Trim());
        await DisplayAlert(
            "Zapisano",
            "Connection string zapisano lokalnie. Uruchom ponownie aplikację, aby użyć nowego połączenia.",
            "OK");
    }
}