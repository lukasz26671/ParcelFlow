using Microsoft.Maui.Storage;

namespace ParcelFlow.Maui;

public partial class MainPage : ContentPage
{
    private readonly LabDataService _dataService;
    private bool _initialized;

    public MainPage(LabDataService dataService)
    {
        InitializeComponent();
        _dataService = dataService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await InitializeDatabaseAsync();
    }

    private async Task InitializeDatabaseAsync()
    {
        if (_initialized)
        {
            return;
        }

        ConnectionStatusLabel.Text = "Przygotowywanie schematu i danych demonstracyjnych...";
        try
        {
            await _dataService.InitializeAsync();
            _initialized = true;
            ConnectionStatusLabel.Text = "Baza gotowa. Migracje i dane demonstracyjne są aktualne.";
            ConnectionStatusLabel.TextColor = Color.FromArgb("#4ADE80");
        }
        catch (Exception exception)
        {
            ConnectionStatusLabel.Text = $"Nie udało się przygotować bazy: {exception.GetBaseException().Message}";
            ConnectionStatusLabel.TextColor = Color.FromArgb("#FCA5A5");
        }
    }

    private async void OnCheckConnectionClicked(object? sender, EventArgs e)
    {
        ConnectionStatusLabel.Text = "Łączenie z SQL Server...";
        try
        {
            await InitializeDatabaseAsync();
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