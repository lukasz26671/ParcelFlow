using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.Storage;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Infrastructure.Auth;
using ParcelFlow.Infrastructure.Persistence;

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

        var connectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__ParcelFlow")
            ?? Preferences.Default.Get(
                "ParcelFlow.ConnectionString",
                @"Server=(localdb)\MSSQLLocalDB;Database=ParcelFlow;Trusted_Connection=True;TrustServerCertificate=True;");

        builder.Services.AddSingleton<ICurrentUser, SystemCurrentUser>();
        builder.Services.AddDbContextFactory<ParcelFlowDbContext>(options =>
            options.UseSqlServer(connectionString));

        builder.Services.AddSingleton<LabDataService>();
        builder.Services.AddSingleton<AppShell>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}