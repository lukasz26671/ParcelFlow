using ParcelFlow.Common;

namespace ParcelFlow.Maui.Services;

public static class ToolCatalog
{
    public static string Title(ToolKind kind) => kind switch
    {
        ToolKind.Workspaces => "Obszar pracy",
        ToolKind.PackingWorkstation => "Stanowisko pakowania",
        ToolKind.SortingWorkstation => "Stanowisko sortowania",
        ToolKind.ShippingWorkstation => "Stanowisko wysyłek",
        ToolKind.Supervisor => "Nadzór",
        ToolKind.Simulator => "Symulator wysyłek",
        ToolKind.Reports => "Raporty operacyjne",
        ToolKind.System => "System",
        ToolKind.ReferenceData => "Dane referencyjne",
        ToolKind.Settings => "Ustawienia",
        _ => "ParcelFlow",
    };

    public static string Description(ToolKind kind) => kind switch
    {
        ToolKind.Workspaces => "Wybierz stanowisko lub obszar zgodnie z uprawnieniami sesji.",
        ToolKind.PackingWorkstation => "Kolejka zamówień, weryfikacja pozycji i tworzenie paczek.",
        ToolKind.SortingWorkstation => "Status linii sortujących i symulacja przypisania paczek.",
        ToolKind.ShippingWorkstation => "Paczki oczekujące na wysyłkę i tworzenie przesyłek.",
        ToolKind.Supervisor => "Kolejki operacyjne, incydenty i stan infrastruktury hali.",
        ToolKind.Simulator => "Kontrola przebiegu symulacji przesyłek po stronie serwera.",
        ToolKind.Reports => "Realizacja, pakowanie, sortownia i SLA incydentów.",
        ToolKind.System => "Stan połączenia, sesja oraz informacje o kliencie.",
        ToolKind.ReferenceData => "Podgląd tabel bez osobnego rejestru: audyt, słowniki, serie numeracji i lookupy.",
        ToolKind.Settings => "Ustawienia lokalne i konfiguracja sesji demo.",
        _ => string.Empty,
    };

    public static AppIcon Icon(ToolKind kind) => kind switch
    {
        ToolKind.Workspaces => AppIcon.Work,
        ToolKind.PackingWorkstation => AppIcon.Packing,
        ToolKind.SortingWorkstation => AppIcon.Conveyors,
        ToolKind.ShippingWorkstation => AppIcon.Shipments,
        ToolKind.Supervisor => AppIcon.Supervisor,
        ToolKind.Simulator => AppIcon.Simulator,
        ToolKind.Reports => AppIcon.Reports,
        ToolKind.System => AppIcon.System,
        ToolKind.ReferenceData => AppIcon.Database,
        ToolKind.Settings => AppIcon.Settings,
        _ => AppIcon.Work,
    };

    public static string RouteKey(ToolKind kind) => kind.GetDisplayName();
}
