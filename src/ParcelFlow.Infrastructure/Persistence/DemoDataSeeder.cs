using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ParcelFlow.Application.Common.Numbering;
using ParcelFlow.Domain.Entities;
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

        var customer = new Customer
        {
            Id = CustomerId,
            Code = "K00001",
            Name = "Nordic Trade Sp. z o.o.",
            Email = "zamowienia@nordic-trade.pl",
            Phone = "+48 22 345 67 89",
            AddressLine1 = "ul. Logistyczna 18",
            City = "Warszawa",
            PostalCode = "02-822",
            Country = "PL",
            CreatedAtUtc = DateTimeOffset.Parse("2026-01-01T08:00:00Z"),
        };

        var employee = new Employee
        {
            Id = EmployeeId,
            EmployeeNumber = "P001",
            FirstName = "Anna",
            LastName = "Kowalska",
            Email = "anna.kowalska@parcelflow.pl",
            HiredOn = new DateOnly(2024, 3, 1),
        };

        var operators = CreateDemoOperatorEmployees();
        var categories = CreateDemoProductCategories();

        var carrier = new Carrier
        {
            Id = CarrierId,
            Code = "DPD",
            Name = "DPD Polska",
            TrackingUrlTemplate = "https://track.dpd.com.pl/?parcelNumber={trackingNumber}",
        };

        var packageType = new PackageType
        {
            Id = PackageTypeId,
            Code = "KRT-M",
            Name = "Karton M",
            LengthCm = 40,
            WidthCm = 30,
            HeightCm = 20,
            MaxWeightKg = 15,
            IsActive = true,
        };

        var conveyor = new ConveyorLine
        {
            Id = ConveyorLineId,
            Code = "L1",
            Name = "Linia 1 — sortowanie krajowe",
            Status = ConveyorLineStatus.Idle,
        };

        var product = new Product
        {
            Id = ProductId,
            Sku = "RTR-AX1800",
            Name = "Router Wi-Fi 6 AX1800",
            ProductCategoryId = CategoryId,
            UnitPrice = 249.99m,
            WeightKg = 0.850m,
        };

        var order = new Order
        {
            Id = OrderId,
            OrderNumber = "ZAM-2026-000001",
            CustomerId = CustomerId,
            Status = OrderStatus.Packed,
            OrderedAtUtc = DateTimeOffset.Parse("2026-01-02T09:15:00Z"),
            Notes = "Dostawa do magazynu centralnego",
        };

        var orderItem = new OrderItem
        {
            Id = OrderItemId,
            OrderId = OrderId,
            ProductId = ProductId,
            Quantity = 2,
            UnitPrice = 249.99m,
        };

        var station = new PackingStation
        {
            Id = PackingStationId,
            Code = "ST-1",
            Name = "Stanowisko 1",
            AssignedEmployeeId = EmployeeId,
        };

        var package = new Package
        {
            Id = PackageId,
            PackageNumber = "PAC-2026-000001",
            OrderId = OrderId,
            PackageTypeId = PackageTypeId,
            PackingStationId = PackingStationId,
            PackedByEmployeeId = EmployeeId,
            Status = PackageStatus.ReadyForHandover,
            WeightKg = 1.700m,
            PackedAtUtc = DateTimeOffset.Parse("2026-01-02T10:05:00Z"),
        };

        var packageItem = new PackageItem
        {
            Id = PackageItemId,
            PackageId = PackageId,
            OrderItemId = OrderItemId,
            Quantity = 2,
        };

        var zone = new SortingZone
        {
            Id = SortingZoneId,
            Code = "PL-1",
            Name = "Strefa PL — mazowieckie",
            ConveyorLineId = ConveyorLineId,
            SortOrder = 1,
        };

        var shipment = new Shipment
        {
            Id = ShipmentId,
            TrackingNumber = "152600000001",
            PackageId = PackageId,
            CarrierId = CarrierId,
            SortingZoneId = SortingZoneId,
            Status = ShipmentStatus.Created,
        };

        var shipmentEvent = new ShipmentEvent
        {
            Id = ShipmentEventId,
            ShipmentId = ShipmentId,
            EmployeeId = EmployeeId,
            EventType = ShipmentEventType.Created,
            OccurredAtUtc = DateTimeOffset.Parse("2026-01-02T10:20:00Z"),
            Notes = "Przygotowano do przekazania kurierowi",
        };

        var exceptionCase = new ExceptionCase
        {
            Id = ExceptionCaseId,
            CaseNumber = "WYJ-2026-000001",
            PackageId = PackageId,
            AssignedEmployeeId = EmployeeId,
            ExceptionReasonCodeId = await RequireExceptionReasonIdAsync("DAMAGED_OUTER", cancellationToken),
            Status = ExceptionCaseStatus.Open,
            Reason = "Uszkodzone opakowanie zewnętrzne",
            Notes = "Wymaga przepakowania",
            OpenedAtUtc = DateTimeOffset.Parse("2026-01-02T11:00:00Z"),
        };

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
        new ProductCategory
        {
            Id = CategoryId,
            Code = "ELEC",
            Name = "Elektronika",
            Description = "Urządzenia sieciowe i peryferia",
        },
        new ProductCategory
        {
            Id = CategoryAccessoriesId,
            Code = "ACC",
            Name = "Akcesoria",
            Description = "Kable, uchwyty, zasilacze",
        },
        new ProductCategory
        {
            Id = CategoryOfficeId,
            Code = "OFF",
            Name = "Biuro",
            Description = "Materiały i sprzęt biurowy",
        },
        new ProductCategory
        {
            Id = CategoryHomeId,
            Code = "HOME",
            Name = "Dom i ogród",
            Description = "Artykuły gospodarstwa domowego",
        },
        new ProductCategory
        {
            Id = CategorySportsId,
            Code = "SPORT",
            Name = "Sport",
            Description = "Sprzęt i odzież sportowa",
        },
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

            existing.Code = category.Code;
            existing.Name = category.Name;
            existing.Description = category.Description;
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static IReadOnlyList<Employee> CreateDemoOperatorEmployees() =>
    [
        new Employee
        {
            Id = EmployeeSorterId,
            EmployeeNumber = "S001",
            FirstName = "Piotr",
            LastName = "Nowak",
            Email = "piotr.nowak@parcelflow.pl",
            HiredOn = new DateOnly(2024, 5, 12),
        },
        new Employee
        {
            Id = EmployeeShippingId,
            EmployeeNumber = "W001",
            FirstName = "Marta",
            LastName = "Wiśniewska",
            Email = "marta.wisniewska@parcelflow.pl",
            HiredOn = new DateOnly(2023, 11, 2),
        },
        new Employee
        {
            Id = EmployeeSupervisorId,
            EmployeeNumber = "K001",
            FirstName = "Tomasz",
            LastName = "Zieliński",
            Email = "tomasz.zielinski@parcelflow.pl",
            HiredOn = new DateOnly(2022, 8, 20),
        },
        new Employee
        {
            Id = EmployeeAdminId,
            EmployeeNumber = "A001",
            FirstName = "Ewa",
            LastName = "Adamska",
            Email = "ewa.adamska@parcelflow.pl",
            HiredOn = new DateOnly(2021, 1, 15),
        },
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

            existing.EmployeeNumber = staff.EmployeeNumber;
            existing.FirstName = staff.FirstName;
            existing.LastName = staff.LastName;
            existing.Email = staff.Email;
            existing.HiredOn = staff.HiredOn;
            existing.IsActive = true;
        }

        var packer = await dbContext.Employees.FirstOrDefaultAsync(x => x.Id == EmployeeId, cancellationToken);
        if (packer is not null)
        {
            packer.FirstName = "Anna";
            packer.LastName = "Kowalska";
            packer.EmployeeNumber = "P001";
            packer.Email = "anna.kowalska@parcelflow.pl";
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
            dbContext.DocumentNumberSeries.Add(new DocumentNumberSeries
            {
                Series = series,
                PeriodYear = periodYear,
                NextValue = next,
            });
            return;
        }

        if (row.NextValue < next)
        {
            row.NextValue = next;
        }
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
            customer.Code = "K00001";
            customer.Name = "Nordic Trade Sp. z o.o.";
            customer.Email = "zamowienia@nordic-trade.pl";
        }

        var employee = await dbContext.Employees.FirstOrDefaultAsync(x => x.Id == EmployeeId, cancellationToken);
        if (employee is not null)
        {
            employee.EmployeeNumber = "P001";
            employee.Email = "anna.kowalska@parcelflow.pl";
        }

        var product = await dbContext.Products.FirstOrDefaultAsync(x => x.Id == ProductId, cancellationToken);
        if (product is not null)
        {
            product.Sku = "RTR-AX1800";
            product.Name = "Router Wi-Fi 6 AX1800";
        }

        var packageType = await dbContext.PackageTypes.FirstOrDefaultAsync(x => x.Id == PackageTypeId, cancellationToken);
        if (packageType is not null)
        {
            packageType.Code = "KRT-M";
            packageType.Name = "Karton M";
            packageType.IsActive = true;
            packageType.MaxWeightKg = 15;
        }

        var conveyor = await dbContext.ConveyorLines.FirstOrDefaultAsync(x => x.Id == ConveyorLineId, cancellationToken);
        if (conveyor is not null)
        {
            conveyor.Code = "L1";
            conveyor.Name = "Linia 1 — sortowanie krajowe";
            conveyor.Status = ConveyorLineStatus.Idle;
        }

        var station = await dbContext.PackingStations.FirstOrDefaultAsync(x => x.Id == PackingStationId, cancellationToken);
        if (station is not null)
        {
            station.Code = "ST-1";
            station.Name = "Stanowisko 1";
        }

        var zone = await dbContext.SortingZones.FirstOrDefaultAsync(x => x.Id == SortingZoneId, cancellationToken);
        if (zone is not null)
        {
            zone.Code = "PL-1";
            zone.Name = "Strefa PL — mazowieckie";
        }

        var order = await dbContext.Orders.FirstOrDefaultAsync(x => x.Id == OrderId, cancellationToken);
        if (order is not null)
        {
            order.OrderNumber = "ZAM-2026-000001";
            order.Notes = "Dostawa do magazynu centralnego";
            order.Status = OrderStatus.Packed;
        }

        var package = await dbContext.Packages.FirstOrDefaultAsync(x => x.Id == PackageId, cancellationToken);
        if (package is not null)
        {
            package.PackageNumber = "PAC-2026-000001";
            package.Status = PackageStatus.ReadyForHandover;
        }

        var shipment = await dbContext.Shipments.FirstOrDefaultAsync(x => x.Id == ShipmentId, cancellationToken);
        if (shipment is not null)
        {
            shipment.TrackingNumber = "152600000001";
            shipment.Status = ShipmentStatus.Created;
            shipment.SortingZoneId = SortingZoneId;
        }

        var exceptionCase = await dbContext.ExceptionCases.FirstOrDefaultAsync(x => x.Id == ExceptionCaseId, cancellationToken);
        if (exceptionCase is not null)
        {
            exceptionCase.CaseNumber = "WYJ-2026-000001";
            exceptionCase.ExceptionReasonCodeId = await RequireExceptionReasonIdAsync("DAMAGED_OUTER", cancellationToken);
            exceptionCase.Reason = "Uszkodzone opakowanie zewnętrzne";
            exceptionCase.Notes = "Wymaga przepakowania";
            exceptionCase.Status = ExceptionCaseStatus.Open;
            exceptionCase.ResolvedAtUtc = null;
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task<ExceptionReasonCodeId> RequireExceptionReasonIdAsync(string code, CancellationToken cancellationToken) =>
        await dbContext.ExceptionReasonCodes
            .Where(r => r.Code == code)
            .Select(r => r.Id)
            .SingleAsync(cancellationToken);
}
