
namespace ParcelFlow.Maui.Services;

public static class Workspaces
{
    public static IReadOnlyList<Workspace> All { get; } =
    (Workspace[])
    [
        new()
        {
            Id = "office",
            Title = "Biuro",
            Description = "Rejestry, klienci, produkty i pełna nawigacja desktopowa.",
            Route = ShellRoutes.Dashboard,
            AllOf = [AppPermissions.OrdersRead],
        },
        new()
        {
            Id = "packing",
            Title = "Pakowanie",
            Description = "Kolejka zamówień, kontrola ilości i tworzenie paczek.",
            Route = ShellRoutes.PackingWorkstation,
            AllOf = [AppPermissions.OrdersRead, AppPermissions.PackagesPack],
        },
        new()
        {
            Id = "sorting",
            Title = "Sortownia",
            Description = "Przypisywanie paczek do stref sortowania.",
            Route = ShellRoutes.SortingWorkstation,
            AnyOf = [AppPermissions.SortationRead, AppPermissions.SortationAssign],
        },
        new()
        {
            Id = "shipping",
            Title = "Wysyłki",
            Description = "Kolejka gotowych paczek i tworzenie przesyłek.",
            Route = ShellRoutes.ShippingWorkstation,
            AnyOf = [AppPermissions.ShipmentsCreate],
        },
        new()
        {
            Id = "supervisor",
            Title = "Nadzór",
            Description = "Kolejki operacyjne, incydenty i stan sortowni.",
            Route = ShellRoutes.Supervisor,
            AllOf =
            [
                AppPermissions.OrdersRead,
                AppPermissions.IncidentsRead,
                AppPermissions.ShipmentsRead,
                AppPermissions.SortationRead,
            ],
            AnyOf = [AppPermissions.PackagesRead, AppPermissions.ShipmentsCreate],
        },
    ];
}
