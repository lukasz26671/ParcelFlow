using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.DependencyInjection;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Domain.Entities.Auditing;
using ParcelFlow.Domain.Entities.Catalog;
using ParcelFlow.Domain.Entities.Customers;
using ParcelFlow.Domain.Entities.Dictionaries;
using ParcelFlow.Domain.Entities.Employees;
using ParcelFlow.Domain.Entities.Exceptions;
using ParcelFlow.Domain.Entities.Numbering;
using ParcelFlow.Domain.Entities.Orders;
using ParcelFlow.Domain.Entities.Packages;
using ParcelFlow.Domain.Entities.Shipments;
using ParcelFlow.Domain.Entities.Shipments.Simulation;
using ParcelFlow.Domain.Entities.Warehouse;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Infrastructure.Persistence;

public sealed class ParcelFlowDbContext : DbContext, IParcelFlowDbContext
{
    private static readonly HashSet<string> AuditPropertyNames =
    [
        nameof(IAuditableEntity.CreatedAtUtc),
        nameof(IAuditableEntity.CreatedById),
        nameof(IAuditableEntity.UpdatedAtUtc),
        nameof(IAuditableEntity.UpdatedById),
    ];

    private readonly ICurrentUser? _currentUser;

    public ParcelFlowDbContext(DbContextOptions<ParcelFlowDbContext> options)
        : base(options)
    {
    }

    [ActivatorUtilitiesConstructor]
    public ParcelFlowDbContext(
        DbContextOptions<ParcelFlowDbContext> options,
        ICurrentUser currentUser)
        : base(options)
    {
        _currentUser = currentUser;
    }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
    public DbSet<Carrier> Carriers => Set<Carrier>();
    public DbSet<PackageType> PackageTypes => Set<PackageType>();
    public DbSet<ConveyorLine> ConveyorLines => Set<ConveyorLine>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<PackingStation> PackingStations => Set<PackingStation>();
    public DbSet<Package> Packages => Set<Package>();
    public DbSet<PackageItem> PackageItems => Set<PackageItem>();
    public DbSet<SortingZone> SortingZones => Set<SortingZone>();
    public DbSet<Shipment> Shipments => Set<Shipment>();
    public DbSet<ShipmentEvent> ShipmentEvents => Set<ShipmentEvent>();
    public DbSet<ShipmentSimulationRun> ShipmentSimulationRuns => Set<ShipmentSimulationRun>();
    public DbSet<ShipmentSimulationDecisionLog> ShipmentSimulationDecisionLogs => Set<ShipmentSimulationDecisionLog>();
    public DbSet<ExceptionCase> ExceptionCases => Set<ExceptionCase>();
    public DbSet<ExceptionReasonCode> ExceptionReasonCodes => Set<ExceptionReasonCode>();
    public DbSet<AuditEntry> AuditEntries => Set<AuditEntry>();
    public DbSet<DictionaryItem> DictionaryItems => Set<DictionaryItem>();
    public DbSet<DocumentNumberSeries> DocumentNumberSeries => Set<DocumentNumberSeries>();

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ApplyAuditInfo();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        ApplyAuditInfo();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder) =>
        StronglyTypedIdConventions.Apply(configurationBuilder);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ParcelFlowDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }

    private void ApplyAuditInfo()
    {
        var now = DateTimeOffset.UtcNow;
        var actor = ResolveActorEmployeeId();

        foreach (var entry in ChangeTracker.Entries<IAuditableEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                StampCreated(entry, now, actor);
                continue;
            }

            if (entry.State != EntityState.Modified)
            {
                continue;
            }

            entry.Property(nameof(IAuditableEntity.CreatedAtUtc)).IsModified = false;
            entry.Property(nameof(IAuditableEntity.CreatedById)).IsModified = false;

            if (!HasNonAuditModifications(entry))
            {
                entry.Property(nameof(IAuditableEntity.UpdatedAtUtc)).IsModified = false;
                entry.Property(nameof(IAuditableEntity.UpdatedById)).IsModified = false;
                continue;
            }

            entry.Property(nameof(IAuditableEntity.UpdatedAtUtc)).CurrentValue = now;
            entry.Property(nameof(IAuditableEntity.UpdatedById)).CurrentValue = actor;
        }
    }

    private static void StampCreated(EntityEntry entry, DateTimeOffset now, EmployeeId? actor)
    {
        var createdAt = entry.Property(nameof(IAuditableEntity.CreatedAtUtc));
        if (createdAt.CurrentValue is null
            || createdAt.CurrentValue is DateTimeOffset dt && dt == default)
        {
            createdAt.CurrentValue = now;
        }

        var createdBy = entry.Property(nameof(IAuditableEntity.CreatedById));
        if (createdBy.CurrentValue is null)
        {
            createdBy.CurrentValue = actor;
        }
    }

    private static bool HasNonAuditModifications(EntityEntry entry) =>
        entry.Properties.Any(property =>
            property.IsModified && !AuditPropertyNames.Contains(property.Metadata.Name));

    private EmployeeId? ResolveActorEmployeeId()
    {
        if (_currentUser is null || !_currentUser.IsAuthenticated)
        {
            return null;
        }

        return _currentUser.EmployeeId;
    }
}
