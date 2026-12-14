using Microsoft.Extensions.Logging;
using Microsoft.Maui.Storage;

namespace ParcelFlow.Maui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        var apiUrl = Preferences.Default.Get(
            ParcelFlowApiClient.ApiBaseUrlPreferenceKey,
            Environment.GetEnvironmentVariable("PARCELFLOW_API_BASE_URL") ?? "https://localhost:7183");

        if (!Uri.TryCreate(apiUrl, UriKind.Absolute, out var baseAddress))
        {
            baseAddress = new Uri("https://localhost:7183");
        }

        builder.Services.AddSingleton(new HttpClient
        {
            BaseAddress = new Uri(baseAddress.ToString().TrimEnd('/') + "/"),
            Timeout = TimeSpan.FromSeconds(30),
        });
        builder.Services.AddSingleton<ParcelFlowApiClient>();
        builder.Services.AddSingleton<NativeSessionService>();
        builder.Services.AddSingleton<AppShell>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
