namespace ParcelFlow.Maui.Services;


public static class ReferenceTableCatalog
{
    public static IReadOnlyList<ReferenceTableDefinition> All { get; } =
        (ReferenceTableDefinition[])
        [
            new(
                "AuditEntries",
                "Wpisy audytu",
                "Historia zmian encji (tylko dopisywanie).",
                ApiRoutes.Audit + "?page=1&pageSize=200",
                Paged: true,
                AppIcon.Activity,
                ReferenceTableKind.AuditEntries),
            new(
                "DictionaryItems",
                "Słowniki systemowe",
                "Pozycje DictionaryItems (statusy i typy).",
                ApiRoutes.Lookups.DictionaryItems,
                Paged: false,
                AppIcon.Database,
                ReferenceTableKind.DictionaryItems),
            new(
                "DocumentNumberSeries",
                "Serie numeracji",
                "Liczniki numerów dokumentów biznesowych.",
                ApiRoutes.DocumentNumberSeries,
                Paged: false,
                AppIcon.Orders,
                ReferenceTableKind.DocumentNumberSeries),
            new(
                "Carriers",
                "Przewoźnicy",
                "Słownik przewoźników (lookup).",
                ApiRoutes.Lookups.Carriers,
                Paged: false,
                AppIcon.Shipments,
                ReferenceTableKind.Carriers),
            new(
                "PackageTypes",
                "Typy paczek",
                "Słownik opakowań.",
                ApiRoutes.Lookups.PackageTypes,
                Paged: false,
                AppIcon.Packages,
                ReferenceTableKind.PackageTypes),
            new(
                "PackingStations",
                "Stanowiska pakowania",
                "Stanowiska używane przy pakowaniu.",
                ApiRoutes.Lookups.PackingStations,
                Paged: false,
                AppIcon.Packing,
                ReferenceTableKind.PackingStations),
            new(
                "Employees",
                "Pracownicy",
                "Operatorzy i personel operacyjny.",
                ApiRoutes.Lookups.Employees,
                Paged: false,
                AppIcon.People,
                ReferenceTableKind.Employees),
            new(
                "ExceptionReasonCodes",
                "Powody incydentów",
                "Kody powodów spraw operacyjnych.",
                ApiRoutes.Lookups.ExceptionReasons,
                Paged: false,
                AppIcon.Exceptions,
                ReferenceTableKind.ExceptionReasons),
            new(
                "ProductCategories",
                "Kategorie produktów",
                "Kategorie katalogowe SKU.",
                ApiRoutes.Lookups.ProductCategories,
                Paged: false,
                AppIcon.Products,
                ReferenceTableKind.ProductCategories),
            new(
                "SortingZones",
                "Strefy sortowania",
                "Strefy linii sortujących.",
                ApiRoutes.Lookups.SortingZones,
                Paged: false,
                AppIcon.Conveyors,
                ReferenceTableKind.SortingZones),
        ];
}
