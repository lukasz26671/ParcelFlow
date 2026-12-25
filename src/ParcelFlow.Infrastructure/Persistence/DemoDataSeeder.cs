using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ParcelFlow.Application.Common.Numbering;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Catalog;
using ParcelFlow.Domain.Entities.Customers;
using ParcelFlow.Domain.Entities.Employees;
using ParcelFlow.Domain.Entities.Exceptions;
using ParcelFlow.Domain.Entities.Numbering;
using ParcelFlow.Domain.Entities.Orders;
using ParcelFlow.Domain.Entities.Packages;
using ParcelFlow.Domain.Entities.Shipments;
using ParcelFlow.Domain.Entities.Warehouse;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Infrastructure.Persistence;

public sealed class DemoDataSeeder(ParcelFlowDbContext dbContext, ILogger<DemoDataSeeder> logger)
{
    public static readonly CustomerId CustomerId = CustomerId.From(Guid.Parse("ad8ad255-b70a-4dad-ad89-59789bdbc4b4"));
    /// <summary>Packer — Anna Kowalska.</summary>
    public static readonly EmployeeId EmployeeId = EmployeeId.From(Guid.Parse("94cd9db3-629a-418a-9678-7039b8e367f3"));
    public static readonly ProductCategoryId CategoryId = ProductCategoryId.From(Guid.Parse("b5b65c57-43ab-4019-9e2c-eb09a7e11af5"));
    public static readonly ProductCategoryId CategoryAccessoriesId = ProductCategoryId.From(Guid.Parse("8c32ec51-e76f-4b52-9cf2-fb147440a2e1"));
    public static readonly ProductCategoryId CategoryOfficeId = ProductCategoryId.From(Guid.Parse("a4c87a4b-f8a8-4823-9d17-3d35ad0ad187"));
    public static readonly ProductCategoryId CategoryHomeId = ProductCategoryId.From(Guid.Parse("a1cb3a4b-8558-42c5-84b0-273179185a18"));
    public static readonly ProductCategoryId CategorySportsId = ProductCategoryId.From(Guid.Parse("61aa98b9-f704-4998-81c5-02fef7ac8a7d"));
    public static readonly CarrierId CarrierId = CarrierId.From(Guid.Parse("c793d7ce-d470-48ae-83f4-255bc308baf0"));
    public static readonly PackageTypeId PackageTypeId = PackageTypeId.From(Guid.Parse("b8a2938b-bb0a-40a6-b81b-1b1b798d18b4"));
    public static readonly ConveyorLineId ConveyorLineId = ConveyorLineId.From(Guid.Parse("34cf1019-b53a-4bab-b32b-9cb4e5f520f3"));
    public static readonly ProductId ProductId = ProductId.From(Guid.Parse("0b301d88-c18f-4b48-a265-d86c18a08974"));
    public static readonly OrderId OrderId = OrderId.From(Guid.Parse("d276b7c5-9351-404d-99af-5211c1eaf371"));
    public static readonly OrderItemId OrderItemId = OrderItemId.From(Guid.Parse("75a28d03-fff1-4e8d-a3da-7dc5f811229b"));
    public static readonly PackingStationId PackingStationId = PackingStationId.From(Guid.Parse("7c30c1ac-e97f-4056-a646-3050e6e731c0"));
    public static readonly PackageId PackageId = PackageId.From(Guid.Parse("b83c6dfc-ba29-42ae-ae2c-868528446c92"));
    public static readonly PackageItemId PackageItemId = PackageItemId.From(Guid.Parse("23b4a1d7-3669-48a3-9a13-aaf608dece77"));
    public static readonly SortingZoneId SortingZoneId = SortingZoneId.From(Guid.Parse("e1d0983f-224a-4afa-8e0d-8ff21ef12712"));
    public static readonly ShipmentId ShipmentId = ShipmentId.From(Guid.Parse("59a53d2d-b7b0-4947-86c0-fb1fc590576d"));
    public static readonly ShipmentEventId ShipmentEventId = ShipmentEventId.From(Guid.Parse("18c92ea1-bbd7-4e85-b3b2-2e3d49be5c5a"));
    public static readonly ExceptionCaseId ExceptionCaseId = ExceptionCaseId.From(Guid.Parse("872a3012-5085-4dc2-9bc1-7bdd5b933eff"));
    public static readonly EmployeeId EmployeeSorterId = EmployeeId.From(Guid.Parse("16f020b5-f512-4e7f-b00f-aeace604e7fc"));
    public static readonly EmployeeId EmployeeShippingId = EmployeeId.From(Guid.Parse("d1034f33-ec6c-4491-84e9-8772dbcbc847"));
    public static readonly EmployeeId EmployeeSupervisorId = EmployeeId.From(Guid.Parse("2c73c065-4d17-4197-bbb4-ef6bbf27f64f"));
    public static readonly EmployeeId EmployeeAdminId = EmployeeId.From(Guid.Parse("18384e39-891a-4577-b885-7960bf543795"));

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (await dbContext.Customers.AnyAsync(cancellationToken))
        {
            logger.LogInformation("Database already contains data; demo seed skipped.");
            return;
        }

        var customer = Customer.Create(
            "K00001",
            "Nordic Trade Sp. z o.o.",
            "zamowienia@nordic-trade.pl",
            "+48 22 345 67 89",
            "ul. Logistyczna 18",
            "Warszawa",
            "02-822",
            "PL",
            true,
            DateTimeOffset.Parse("2026-01-01T08:00:00Z"),
            CustomerId);

        var employee = Employee.Create(
            "P001",
            "Anna",
            "Kowalska",
            "anna.kowalska@parcelflow.pl",
            new DateOnly(2024, 3, 1),
            id: EmployeeId);

        var operators = CreateDemoOperatorEmployees();
        var categories = CreateDemoProductCategories();

        var carrier = Carrier.Create(
            "DPD",
            "DPD Polska",
            "https://track.dpd.com.pl/?parcelNumber={trackingNumber}",
            id: CarrierId);

        var packageType = PackageType.Create(
            "KRT-M",
            "Karton M",
            40,
            30,
            20,
            15,
            id: PackageTypeId);

        var conveyor = ConveyorLine.Create(
            "L1",
            "Linia 1 — sortowanie krajowe",
            id: ConveyorLineId);

        var product = Product.Create(
            "RTR-AX1800",
            "Router Wi-Fi 6 AX1800",
            [CategoryId, CategoryAccessoriesId],
            249.99m,
            Vat.Standard,
            0.850m,
            id: ProductId);

        var order = Order.Create(
            CustomerId,
            "ZAM-2026-000001",
            DateTimeOffset.Parse("2026-01-02T09:15:00Z"),
            "Dostawa do magazynu centralnego",
            OrderStatus.Packed,
            OrderId);
        order.CaptureCustomerSnapshot(customer);

        var orderItem = OrderItem.Create(OrderId, product, 2, OrderItemId);

        var station = PackingStation.Create("ST-1", "Stanowisko 1", EmployeeId, id: PackingStationId);

        var package = Package.Create(
            "PAC-2026-000001",
            OrderId,
            PackageTypeId,
            PackingStationId,
            EmployeeId,
            PackageStatus.ReadyForHandover,
            1.700m,
            DateTimeOffset.Parse("2026-01-02T10:05:00Z"),
            PackageId);

        var packageItem = PackageItem.Create(PackageId, OrderItemId, 2, PackageItemId);

        var zone = SortingZone.Create(
            "PL-1",
            "Strefa PL — mazowieckie",
            ConveyorLineId,
            1,
            SortingZoneId);

        var shipment = Shipment.Create(
            "152600000001",
            PackageId,
            CarrierId,
            SortingZoneId,
            id: ShipmentId);

        var shipmentEvent = ShipmentEvent.Create(
            ShipmentId,
            ShipmentEventType.Created,
            DateTimeOffset.Parse("2026-01-02T10:20:00Z"),
            "Przygotowano do przekazania kurierowi",
            EmployeeId,
            ShipmentEventId);

        var exceptionCase = ExceptionCase.Open(
            "WYJ-2026-000001",
            await RequireExceptionReasonIdAsync("DAMAGED_OUTER", cancellationToken),
            "Uszkodzone opakowanie zewnętrzne",
            DateTimeOffset.Parse("2026-01-02T11:00:00Z"),
            PackageId,
            null,
            EmployeeId,
            "Wymaga przepakowania",
            ExceptionCaseId);

        dbContext.AddRange(
            customer,
            employee,
            carrier,
            packageType,
            conveyor,
            product,
            order,
            orderItem,
            station,
            package,
            packageItem,
            zone,
            shipment,
            shipmentEvent,
            exceptionCase);
        dbContext.ProductCategories.AddRange(categories);
        dbContext.Employees.AddRange(operators);

        await dbContext.SaveChangesAsync(cancellationToken);
        await AlignDocumentNumberSeriesAsync(cancellationToken);
        logger.LogInformation("Seed data inserted.");
    }

    private static IReadOnlyList<ProductCategory> CreateDemoProductCategories() =>
    [
        ProductCategory.Create(
            "ELEC",
            "Elektronika",
            "Urządzenia sieciowe i peryferia",
            CategoryId),
        ProductCategory.Create(
            "ACC",
            "Akcesoria",
            "Kable, uchwyty, zasilacze",
            CategoryAccessoriesId),
        ProductCategory.Create(
            "OFF",
            "Biuro",
            "Materiały i sprzęt biurowy",
            CategoryOfficeId),
        ProductCategory.Create(
            "HOME",
            "Dom i ogród",
            "Artykuły gospodarstwa domowego",
            CategoryHomeId),
        ProductCategory.Create(
            "SPORT",
            "Sport",
            "Sprzęt i odzież sportowa",
            CategorySportsId),
    ];

    private static IReadOnlyList<Employee> CreateDemoOperatorEmployees() =>
    [
        Employee.Create(
            "S001",
            "Piotr",
            "Nowak",
            "piotr.nowak@parcelflow.pl",
            new DateOnly(2024, 5, 12),
            id: EmployeeSorterId),
        Employee.Create(
            "W001",
            "Marta",
            "Wiśniewska",
            "marta.wisniewska@parcelflow.pl",
            new DateOnly(2023, 11, 2),
            id: EmployeeShippingId),
        Employee.Create(
            "K001",
            "Tomasz",
            "Zieliński",
            "tomasz.zielinski@parcelflow.pl",
            new DateOnly(2022, 8, 20),
            id: EmployeeSupervisorId),
        Employee.Create(
            "A001",
            "Ewa",
            "Adamska",
            "ewa.adamska@parcelflow.pl",
            new DateOnly(2021, 1, 15),
            id: EmployeeAdminId),
    ];

    /// <summary>
    /// Ensures DocumentNumberSeries NextValue is above any existing business number
    /// so atomic allocation cannot collide with seed or historical rows. Gaps allowed.
    /// </summary>
    private async Task AlignDocumentNumberSeriesAsync(CancellationToken cancellationToken)
    {
        var year = DateTime.UtcNow.Year;
        await UpsertSeriesNextAsync(DocumentNumberSeriesKeys.Order, year, await MaxYearlySuffixAsync(
            dbContext.Orders.Select(o => o.OrderNumber), DocumentNumberSeriesKeys.Order, year, cancellationToken), cancellationToken);
        await UpsertSeriesNextAsync(DocumentNumberSeriesKeys.Package, year, await MaxYearlySuffixAsync(
            dbContext.Packages.Select(p => p.PackageNumber), DocumentNumberSeriesKeys.Package, year, cancellationToken), cancellationToken);
        await UpsertSeriesNextAsync(DocumentNumberSeriesKeys.ExceptionCase, year, await MaxYearlySuffixAsync(
            dbContext.ExceptionCases.Select(c => c.CaseNumber), DocumentNumberSeriesKeys.ExceptionCase, year, cancellationToken), cancellationToken);
        await UpsertSeriesNextAsync(DocumentNumberSeriesKeys.Tracking, year, await MaxTrackingSuffixAsync(year, cancellationToken), cancellationToken);
        await UpsertSeriesNextAsync(DocumentNumberSeriesKeys.Customer, 0, await MaxCustomerCodeAsync(cancellationToken), cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task UpsertSeriesNextAsync(string series, int periodYear, long maxAllocated, CancellationToken cancellationToken)
    {
        var next = Math.Max(1, maxAllocated + 1);
        var row = await dbContext.DocumentNumberSeries
            .FirstOrDefaultAsync(x => x.Series == series && x.PeriodYear == periodYear, cancellationToken);
        if (row is null)
        {
            dbContext.DocumentNumberSeries.Add(DocumentNumberSeries.Create(series, periodYear, next));
            return;
        }

        row.EnsureNextValueAtLeast(next);
    }

    private static async Task<long> MaxYearlySuffixAsync(
        IQueryable<string> numbers,
        string series,
        int year,
        CancellationToken cancellationToken)
    {
        var prefix = $"{series}-{year}-";
        var existing = await numbers.Where(n => n.StartsWith(prefix)).ToListAsync(cancellationToken);
        long max = 0;
        foreach (var value in existing)
        {
            if (long.TryParse(value.AsSpan(prefix.Length), out var seq) && seq > max)
            {
                max = seq;
            }
        }

        return max;
    }

    private async Task<long> MaxTrackingSuffixAsync(int year, CancellationToken cancellationToken)
    {
        var prefix = $"15{year % 100:D2}";
        var existing = await dbContext.Shipments
            .Where(s => s.TrackingNumber.StartsWith(prefix))
            .Select(s => s.TrackingNumber)
            .ToListAsync(cancellationToken);
        long max = 0;
        foreach (var value in existing)
        {
            if (value.Length == 12 && long.TryParse(value.AsSpan(4), out var seq) && seq > max)
            {
                max = seq;
            }
        }

        return max;
    }

    private async Task<long> MaxCustomerCodeAsync(CancellationToken cancellationToken)
    {
        var existing = await dbContext.Customers
            .Where(c => c.Code.StartsWith("K") && c.Code.Length == 6)
            .Select(c => c.Code)
            .ToListAsync(cancellationToken);
        long max = 0;
        foreach (var value in existing)
        {
            if (long.TryParse(value.AsSpan(1), out var seq) && seq > max)
            {
                max = seq;
            }
        }

        return max;
    }

    private async Task<ExceptionReasonCodeId> RequireExceptionReasonIdAsync(string code, CancellationToken cancellationToken) =>
        await dbContext.ExceptionReasonCodes
            .Where(r => r.Code == code)
            .Select(r => r.Id)
            .SingleAsync(cancellationToken);
}
