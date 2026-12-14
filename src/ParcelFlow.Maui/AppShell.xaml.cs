namespace ParcelFlow.Maui;

public partial class AppShell : Shell
{
    public AppShell(LabDataService dataService)
    {
        InitializeComponent();

        AddHome(dataService);
        AddGroup(
            "Dane podstawowe",
            dataService,
            ("Customer", "Klienci"),
            ("Employee", "Pracownicy"),
            ("ProductCategory", "Kategorie produktów"),
            ("Carrier", "Przewoźnicy"),
            ("PackageType", "Typy paczek"),
            ("ConveyorLine", "Linie sortujące"),
            ("ExceptionReasonCode", "Powody wyjątków"),
            ("DictionaryItem", "Elementy słowników"),
            ("DocumentNumberSeries", "Serie numeracji"));

        AddGroup(
            "Operacje magazynowe",
            dataService,
            ("Product", "Produkty"),
            ("Order", "Zamówienia"),
            ("OrderItem", "Pozycje zamówień"),
            ("PackingStation", "Stanowiska pakowania"),
            ("Package", "Paczki"),
            ("PackageItem", "Zawartość paczek"),
            ("SortingZone", "Strefy sortowania"),
            ("Shipment", "Przesyłki"),
            ("ShipmentEvent", "Zdarzenia przesyłek"));

        AddGroup(
            "System i raportowanie",
            dataService,
            ("ExceptionCase", "Obsługa wyjątków"),
            ("ShipmentSimulationRun", "Symulacje przesyłek"),
            ("ShipmentSimulationDecisionLog", "Decyzje symulacji"),
            ("AuditEntry", "Dziennik audytowy"));
    }

    private void AddHome(LabDataService dataService)
    {
        var item = new FlyoutItem { Title = "Pulpit", Route = "home" };
        var section = new ShellSection { Title = "Pulpit" };
        section.Items.Add(new ShellContent
        {
            Title = "Pulpit",
            Route = "dashboard",
            ContentTemplate = new DataTemplate(() => new MainPage(dataService))
        });
        item.Items.Add(section);
        Items.Add(item);
    }

    private void AddGroup(
        string groupName,
        LabDataService dataService,
        params (string Name, string Title)[] tables)
    {
        var group = new FlyoutItem { Title = groupName, Route = groupName.Replace(" ", "-").ToLowerInvariant() };

        foreach (var table in tables)
        {
            var section = new ShellSection { Title = table.Title };
            section.Items.Add(new ShellContent
            {
                Title = table.Title,
                Route = table.Name.ToLowerInvariant(),
                ContentTemplate = new DataTemplate(() => new LabTablePage(table.Name, table.Title, dataService))
            });
            group.Items.Add(section);
        }

        Items.Add(group);
    }
}