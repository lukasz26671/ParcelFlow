using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using ParcelFlow.Domain.Entities;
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

namespace ParcelFlow.Application.Abstractions;

public interface IParcelFlowDbContext
{
    DbSet<Customer> Customers { get; }
    DbSet<Employee> Employees { get; }
    DbSet<ProductCategory> ProductCategories { get; }
    DbSet<Carrier> Carriers { get; }
    DbSet<PackageType> PackageTypes { get; }
    DbSet<ConveyorLine> ConveyorLines { get; }
    DbSet<Product> Products { get; }
    DbSet<Order> Orders { get; }
    DbSet<OrderItem> OrderItems { get; }
    DbSet<PackingStation> PackingStations { get; }
    DbSet<Package> Packages { get; }
    DbSet<PackageItem> PackageItems { get; }
    DbSet<SortingZone> SortingZones { get; }
    DbSet<Shipment> Shipments { get; }
    DbSet<ShipmentEvent> ShipmentEvents { get; }
    DbSet<ShipmentSimulationRun> ShipmentSimulationRuns { get; }
    DbSet<ShipmentSimulationDecisionLog> ShipmentSimulationDecisionLogs { get; }
    DbSet<ExceptionCase> ExceptionCases { get; }
    DbSet<ExceptionReasonCode> ExceptionReasonCodes { get; }
    DbSet<AuditEntry> AuditEntries { get; }
    DbSet<DictionaryItem> DictionaryItems { get; }
    DbSet<DocumentNumberSeries> DocumentNumberSeries { get; }
    DatabaseFacade Database { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
