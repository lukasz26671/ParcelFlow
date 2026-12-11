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
    public static readonly CustomerId CustomerId = CustomerId.From(Guid.Parse("11111111-1111-1111-1111-111111111101"));
    /// <summary>Packer — Anna Kowalska.</summary>
    public static readonly EmployeeId EmployeeId = EmployeeId.From(Guid.Parse("11111111-1111-1111-1111-111111111102"));
    public static readonly ProductCategoryId CategoryId = ProductCategoryId.From(Guid.Parse("11111111-1111-1111-1111-111111111103"));
    public static readonly ProductCategoryId CategoryAccessoriesId = ProductCategoryId.From(Guid.Parse("11111111-1111-1111-1111-111111111121"));
    public static readonly ProductCategoryId CategoryOfficeId = ProductCategoryId.From(Guid.Parse("11111111-1111-1111-1111-111111111122"));
    public static readonly ProductCategoryId CategoryHomeId = ProductCategoryId.From(Guid.Parse("11111111-1111-1111-1111-111111111123"));
    public static readonly ProductCategoryId CategorySportsId = ProductCategoryId.From(Guid.Parse("11111111-1111-1111-1111-111111111124"));
    public static readonly CarrierId CarrierId = CarrierId.From(Guid.Parse("11111111-1111-1111-1111-111111111104"));
    public static readonly PackageTypeId PackageTypeId = PackageTypeId.From(Guid.Parse("11111111-1111-1111-1111-111111111105"));
    public static readonly ConveyorLineId ConveyorLineId = ConveyorLineId.From(Guid.Parse("11111111-1111-1111-1111-111111111106"));
    public static readonly ProductId ProductId = ProductId.From(Guid.Parse("11111111-1111-1111-1111-111111111107"));
    public static readonly OrderId OrderId = OrderId.From(Guid.Parse("11111111-1111-1111-1111-111111111108"));
    public static readonly OrderItemId OrderItemId = OrderItemId.From(Guid.Parse("11111111-1111-1111-1111-111111111109"));
    public static readonly PackingStationId PackingStationId = PackingStationId.From(Guid.Parse("11111111-1111-1111-1111-111111111110"));
    public static readonly PackageId PackageId = PackageId.From(Guid.Parse("11111111-1111-1111-1111-111111111111"));
    public static readonly PackageItemId PackageItemId = PackageItemId.From(Guid.Parse("11111111-1111-1111-1111-111111111112"));
    public static readonly SortingZoneId SortingZoneId = SortingZoneId.From(Guid.Parse("11111111-1111-1111-1111-111111111113"));
    public static readonly ShipmentId ShipmentId = ShipmentId.From(Guid.Parse("11111111-1111-1111-1111-111111111114"));
    public static readonly ShipmentEventId ShipmentEventId = ShipmentEventId.From(Guid.Parse("11111111-1111-1111-1111-111111111115"));
    public static readonly ExceptionCaseId ExceptionCaseId = ExceptionCaseId.From(Guid.Parse("11111111-1111-1111-1111-111111111116"));
    public static readonly EmployeeId EmployeeSorterId = EmployeeId.From(Guid.Parse("11111111-1111-1111-1111-111111111117"));
    public static readonly EmployeeId EmployeeShippingId = EmployeeId.From(Guid.Parse("11111111-1111-1111-1111-111111111118"));
    public static readonly EmployeeId EmployeeSupervisorId = EmployeeId.From(Guid.Parse("11111111-1111-1111-1111-111111111119"));
    public static readonly EmployeeId EmployeeAdminId = EmployeeId.From(Guid.Parse("11111111-1111-1111-1111-111111111120"));

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (await dbContext.Customers.AnyAsync(x => x.Id == CustomerId, cancellationToken))
        {
            await AlignSeedBusinessKeysAsync(cancellationToken);
            await EnsureDemoOperatorsAsync(cancellationToken);
            await EnsureDemoCategoriesAsync(cancellationToken);
            await AlignDocumentNumberSeriesAsync(cancellationToken);
            logger.LogInformation("Seed data already present; business keys aligned.");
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
            CategoryId,
            249.99m,
            0.850m,
            id: ProductId);

        var order = Order.Create(
            CustomerId,
            "ZAM-2026-000001",
            DateTimeOffset.Parse("2026-01-02T09:15:00Z"),
            "Dostawa do magazynu centralnego",
            OrderStatus.Packed,
            OrderId);

        var orderItem = OrderItem.Create(OrderId, ProductId, 2, 249.99m, OrderItemId);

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

    /// <summary>Idempotent upsert of demo product categories for catalogue demos.</summary>
    private async Task EnsureDemoCategoriesAsync(CancellationToken cancellationToken)
    {
        foreach (var category in CreateDemoProductCategories())
        {
            var existing = await dbContext.ProductCategories
                .FirstOrDefaultAsync(x => x.Id == category.Id, cancellationToken);
            if (existing is null)
            {
                dbContext.ProductCategories.Add(category);
                continue;
            }

            existing.UpdateFrom(category);
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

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

    /// <summary>Idempotent upsert of demo operator employees for role-based workspace demos.</summary>
    private async Task EnsureDemoOperatorsAsync(CancellationToken cancellationToken)
    {
        foreach (var staff in CreateDemoOperatorEmployees())
        {
            var existing = await dbContext.Employees.FirstOrDefaultAsync(x => x.Id == staff.Id, cancellationToken);
            if (existing is null)
            {
                dbContext.Employees.Add(staff);
                continue;
            }

            existing.UpdateFrom(staff);
        }

        var packer = await dbContext.Employees.FirstOrDefaultAsync(x => x.Id == EmployeeId, cancellationToken);
        if (packer is not null)
        {
            packer.UpdateFrom(Employee.Create(
                "P001",
                "Anna",
                "Kowalska",
                "anna.kowalska@parcelflow.pl",
                packer.HiredOn,
                id: EmployeeId));
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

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

    /// <summary>
    /// Updates fixed-id seed rows when an older lab seed used CUST-/ORD-/PKG- style codes.
    /// </summary>
    private async Task AlignSeedBusinessKeysAsync(CancellationToken cancellationToken)
    {
        var customer = await dbContext.Customers.FirstOrDefaultAsync(x => x.Id == CustomerId, cancellationToken);
        if (customer is not null)
        {
            customer.UpdateFrom(Customer.Create(
                "K00001",
                "Nordic Trade Sp. z o.o.",
                "zamowienia@nordic-trade.pl",
                customer.Phone,
                customer.AddressLine1,
                customer.City,
                customer.PostalCode,
                customer.Country,
                customer.IsActive,
                customer.CreatedAtUtc ?? DateTimeOffset.UtcNow,
                CustomerId));
        }

        var employee = await dbContext.Employees.FirstOrDefaultAsync(x => x.Id == EmployeeId, cancellationToken);
        if (employee is not null)
        {
            employee.UpdateFrom(Employee.Create(
                "P001",
                employee.FirstName,
                employee.LastName,
                "anna.kowalska@parcelflow.pl",
                employee.HiredOn,
                employee.IsActive,
                EmployeeId));
        }

        var product = await dbContext.Products.FirstOrDefaultAsync(x => x.Id == ProductId, cancellationToken);
        if (product is not null)
        {
            product.UpdateFrom(Product.Create(
                "RTR-AX1800",
                "Router Wi-Fi 6 AX1800",
                product.ProductCategoryId,
                product.UnitPrice,
                product.WeightKg,
                product.IsActive,
                ProductId));
        }

        var packageType = await dbContext.PackageTypes.FirstOrDefaultAsync(x => x.Id == PackageTypeId, cancellationToken);
        if (packageType is not null)
        {
            packageType.UpdateFrom(PackageType.Create(
                "KRT-M",
                "Karton M",
                packageType.LengthCm,
                packageType.WidthCm,
                packageType.HeightCm,
                15,
                isActive: true,
                id: PackageTypeId));
        }

        var conveyor = await dbContext.ConveyorLines.FirstOrDefaultAsync(x => x.Id == ConveyorLineId, cancellationToken);
        if (conveyor is not null)
        {
            conveyor.UpdateFrom(ConveyorLine.Create(
                "L1",
                "Linia 1 — sortowanie krajowe",
                ConveyorLineStatus.Idle,
                conveyor.IsActive,
                ConveyorLineId));
        }

        var station = await dbContext.PackingStations.FirstOrDefaultAsync(x => x.Id == PackingStationId, cancellationToken);
        if (station is not null)
        {
            station.UpdateFrom(PackingStation.Create(
                "ST-1",
                "Stanowisko 1",
                station.AssignedEmployeeId,
                station.IsActive,
                PackingStationId));
        }

        var zone = await dbContext.SortingZones.FirstOrDefaultAsync(x => x.Id == SortingZoneId, cancellationToken);
        if (zone is not null)
        {
            zone.UpdateFrom(SortingZone.Create(
                "PL-1",
                "Strefa PL — mazowieckie",
                zone.ConveyorLineId,
                zone.SortOrder,
                SortingZoneId));
        }

        var order = await dbContext.Orders.FirstOrDefaultAsync(x => x.Id == OrderId, cancellationToken);
        if (order is not null)
        {
            order.UpdateFrom(Order.Create(
                order.CustomerId,
                "ZAM-2026-000001",
                order.OrderedAtUtc,
                "Dostawa do magazynu centralnego",
                OrderStatus.Packed,
                OrderId));
        }

        var package = await dbContext.Packages.FirstOrDefaultAsync(x => x.Id == PackageId, cancellationToken);
        if (package is not null)
        {
            package.UpdateFrom(Package.Create(
                "PAC-2026-000001",
                package.OrderId,
                package.PackageTypeId,
                package.PackingStationId,
                package.PackedByEmployeeId,
                PackageStatus.ReadyForHandover,
                package.WeightKg,
                package.PackedAtUtc,
                PackageId));
        }

        var shipment = await dbContext.Shipments.FirstOrDefaultAsync(x => x.Id == ShipmentId, cancellationToken);
        if (shipment is not null)
        {
            shipment.UpdateFrom(Shipment.Create(
                "152600000001",
                shipment.PackageId,
                shipment.CarrierId,
                SortingZoneId,
                ShipmentStatus.Created,
                ShipmentId));
        }

        var exceptionCase = await dbContext.ExceptionCases.FirstOrDefaultAsync(x => x.Id == ExceptionCaseId, cancellationToken);
        if (exceptionCase is not null)
        {
            exceptionCase.UpdateFrom(ExceptionCase.Open(
                "WYJ-2026-000001",
                await RequireExceptionReasonIdAsync("DAMAGED_OUTER", cancellationToken),
                "Uszkodzone opakowanie zewnętrzne",
                exceptionCase.OpenedAtUtc,
                exceptionCase.PackageId,
                exceptionCase.ShipmentId,
                exceptionCase.AssignedEmployeeId,
                "Wymaga przepakowania",
                ExceptionCaseId));
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task<ExceptionReasonCodeId> RequireExceptionReasonIdAsync(string code, CancellationToken cancellationToken) =>
        await dbContext.ExceptionReasonCodes
            .Where(r => r.Code == code)
            .Select(r => r.Id)
            .SingleAsync(cancellationToken);
}
