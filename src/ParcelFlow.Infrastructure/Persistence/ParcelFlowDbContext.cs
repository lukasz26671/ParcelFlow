using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Auditing;
using ParcelFlow.Domain.Entities.Catalog;
using ParcelFlow.Domain.Entities.Customers;
using ParcelFlow.Domain.Entities.Employees;
using ParcelFlow.Domain.Entities.Exceptions;
using ParcelFlow.Domain.Entities.Numbering;
using ParcelFlow.Domain.Entities.Orders;
using ParcelFlow.Domain.Entities.Packages;
using ParcelFlow.Domain.Entities.Shipments;
using ParcelFlow.Domain.Entities.Shipments.Simulation;
using ParcelFlow.Domain.Entities.Warehouse;

namespace ParcelFlow.Infrastructure.Persistence;

public sealed class ParcelFlowDbContext(DbContextOptions<ParcelFlowDbContext> options)
    : DbContext(options), IParcelFlowDbContext
{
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
    public DbSet<DocumentNumberSeries> DocumentNumberSeries => Set<DocumentNumberSeries>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder) =>
        StronglyTypedIdConventions.Apply(configurationBuilder);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ParcelFlowDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
