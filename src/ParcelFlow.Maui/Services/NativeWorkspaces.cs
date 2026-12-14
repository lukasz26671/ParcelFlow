namespace ParcelFlow.Maui;

public static class NativeWorkspaces
{
    public static IReadOnlyList<NativeWorkspace> All { get; } =
    [
        new()
        {
            Id = "office", Title = "Biuro",
            Description = "Rejestry, klienci, produkty i pełna nawigacja desktopowa.",
            Route = "//operations/dashboard-section/dashboard",
            AllOf = ["Orders.Read"],
        },
        new()
        {
            Id = "packing", Title = "Pakowanie",
            Description = "Kolejka zamówień, kontrola ilości i tworzenie paczek.",
            Route = "//workstations/packing-workstation-section/packing-workstation",
            AllOf = ["Orders.Read", "Packages.Pack"],
        },
        new()
        {
            Id = "sorting", Title = "Sortownia",
            Description = "Przypisywanie paczek do stref sortowania.",
            Route = "//workstations/sorting-workstation-section/sorting-workstation",
            AnyOf = ["Sortation.Read", "Sortation.Assign"],
        },
        new()
        {
            Id = "shipping", Title = "Wysyłki",
            Description = "Kolejka gotowych paczek i tworzenie przesyłek.",
            Route = "//workstations/shipping-workstation-section/shipping-workstation",
            AnyOf = ["Shipments.Create"],
        },
        new()
        {
            Id = "supervisor", Title = "Nadzór",
            Description = "Kolejki operacyjne, incydenty i stan sortowni.",
            Route = "//workstations/supervisor-section/supervisor",
            AllOf = ["Orders.Read", "Incidents.Read", "Shipments.Read", "Sortation.Read"],
            AnyOf = ["Packages.Read", "Shipments.Create"],
        },
    ];
}
