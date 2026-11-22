using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParcelFlow.Domain.Entities;

namespace ParcelFlow.Infrastructure.Persistence.Configurations;

internal sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasMaxLength(32).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(256);
        builder.Property(x => x.Phone).HasMaxLength(64);
        builder.Property(x => x.AddressLine1).HasMaxLength(256);
        builder.Property(x => x.City).HasMaxLength(128);
        builder.Property(x => x.PostalCode).HasMaxLength(32);
        builder.Property(x => x.Country).HasMaxLength(64);
        builder.HasIndex(x => x.Code).IsUnique();
    }
}

internal sealed class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.ToTable("Employees");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.EmployeeNumber).HasMaxLength(32).IsRequired();
        builder.Property(x => x.FirstName).HasMaxLength(100).IsRequired();
        builder.Property(x => x.LastName).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(256);
        builder.HasIndex(x => x.EmployeeNumber).IsUnique();
    }
}

internal sealed class ProductCategoryConfiguration : IEntityTypeConfiguration<ProductCategory>
{
    public void Configure(EntityTypeBuilder<ProductCategory> builder)
    {
        builder.ToTable("ProductCategories");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasMaxLength(32).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(128).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(512);
        builder.HasIndex(x => x.Code).IsUnique();
    }
}

internal sealed class CarrierConfiguration : IEntityTypeConfiguration<Carrier>
{
    public void Configure(EntityTypeBuilder<Carrier> builder)
    {
        builder.ToTable("Carriers");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasMaxLength(32).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(128).IsRequired();
        builder.Property(x => x.TrackingUrlTemplate).HasMaxLength(512);
        builder.HasIndex(x => x.Code).IsUnique();
    }
}

internal sealed class PackageTypeConfiguration : IEntityTypeConfiguration<PackageType>
{
    public void Configure(EntityTypeBuilder<PackageType> builder)
    {
        builder.ToTable("PackageTypes");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasMaxLength(32).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(128).IsRequired();
        builder.Property(x => x.LengthCm).HasPrecision(10, 2);
        builder.Property(x => x.WidthCm).HasPrecision(10, 2);
        builder.Property(x => x.HeightCm).HasPrecision(10, 2);
        builder.Property(x => x.MaxWeightKg).HasPrecision(10, 3);
        builder.HasIndex(x => x.Code).IsUnique();
    }
}

internal sealed class ConveyorLineConfiguration : IEntityTypeConfiguration<ConveyorLine>
{
    public void Configure(EntityTypeBuilder<ConveyorLine> builder)
    {
        builder.ToTable("ConveyorLines");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasMaxLength(32).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(128).IsRequired();
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(32);
        builder.HasIndex(x => x.Code).IsUnique();
    }
}

internal sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Sku).HasMaxLength(64).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.UnitPrice).HasPrecision(18, 2);
        builder.Property(x => x.WeightKg).HasPrecision(10, 3);
        builder.HasIndex(x => x.Sku).IsUnique();
        builder.HasOne(x => x.ProductCategory)
            .WithMany(x => x.Products)
            .HasForeignKey(x => x.ProductCategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.OrderNumber).HasMaxLength(32).IsRequired();
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(32);
        builder.Property(x => x.Notes).HasMaxLength(1024);
        builder.Property(x => x.RowVersion).IsRowVersion();
        builder.HasIndex(x => x.OrderNumber).IsUnique();
        builder.HasOne(x => x.Customer)
            .WithMany(x => x.Orders)
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable("OrderItems", t => t.HasCheckConstraint("CK_OrderItems_QuantityPositive", "[Quantity] > 0"));
        builder.HasKey(x => x.Id);
        builder.Property(x => x.UnitPrice).HasPrecision(18, 2);
        builder.HasIndex(x => new { x.OrderId, x.ProductId }).IsUnique();
        builder.HasOne(x => x.Order)
            .WithMany(x => x.Items)
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Product)
            .WithMany(x => x.OrderItems)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class PackingStationConfiguration : IEntityTypeConfiguration<PackingStation>
{
    public void Configure(EntityTypeBuilder<PackingStation> builder)
    {
        builder.ToTable("PackingStations");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasMaxLength(32).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(128).IsRequired();
        builder.HasIndex(x => x.Code).IsUnique();
        builder.HasOne(x => x.AssignedEmployee)
            .WithMany(x => x.AssignedPackingStations)
            .HasForeignKey(x => x.AssignedEmployeeId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

internal sealed class PackageConfiguration : IEntityTypeConfiguration<Package>
{
    public void Configure(EntityTypeBuilder<Package> builder)
    {
        builder.ToTable("Packages");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.PackageNumber).HasMaxLength(32).IsRequired();
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(32);
        builder.Property(x => x.WeightKg).HasPrecision(10, 3);
        builder.Property(x => x.RowVersion).IsRowVersion();
        builder.HasIndex(x => x.PackageNumber).IsUnique();
        builder.HasOne(x => x.Order)
            .WithMany(x => x.Packages)
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.PackageType)
            .WithMany(x => x.Packages)
            .HasForeignKey(x => x.PackageTypeId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.PackingStation)
            .WithMany(x => x.Packages)
            .HasForeignKey(x => x.PackingStationId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.PackedByEmployee)
            .WithMany(x => x.PackedPackages)
            .HasForeignKey(x => x.PackedByEmployeeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class PackageItemConfiguration : IEntityTypeConfiguration<PackageItem>
{
    public void Configure(EntityTypeBuilder<PackageItem> builder)
    {
        builder.ToTable("PackageItems", t => t.HasCheckConstraint("CK_PackageItems_QuantityPositive", "[Quantity] > 0"));
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => new { x.PackageId, x.OrderItemId }).IsUnique();
        builder.HasOne(x => x.Package)
            .WithMany(x => x.Items)
            .HasForeignKey(x => x.PackageId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.OrderItem)
            .WithMany(x => x.PackageItems)
            .HasForeignKey(x => x.OrderItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class SortingZoneConfiguration : IEntityTypeConfiguration<SortingZone>
{
    public void Configure(EntityTypeBuilder<SortingZone> builder)
    {
        builder.ToTable("SortingZones");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasMaxLength(32).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(128).IsRequired();
        builder.HasIndex(x => new { x.ConveyorLineId, x.Code }).IsUnique();
        builder.HasOne(x => x.ConveyorLine)
            .WithMany(x => x.SortingZones)
            .HasForeignKey(x => x.ConveyorLineId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class ShipmentConfiguration : IEntityTypeConfiguration<Shipment>
{
    public void Configure(EntityTypeBuilder<Shipment> builder)
    {
        builder.ToTable("Shipments");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.TrackingNumber).HasMaxLength(64).IsRequired();
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(32);
        builder.Property(x => x.RowVersion).IsRowVersion();
        builder.HasIndex(x => x.TrackingNumber).IsUnique();
        builder.HasIndex(x => x.PackageId)
            .IsUnique()
            .HasFilter("[Status] IN (N'Created', N'HandedOver', N'InTransit')");
        builder.HasOne(x => x.Package)
            .WithMany(x => x.Shipments)
            .HasForeignKey(x => x.PackageId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Carrier)
            .WithMany(x => x.Shipments)
            .HasForeignKey(x => x.CarrierId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.SortingZone)
            .WithMany(x => x.Shipments)
            .HasForeignKey(x => x.SortingZoneId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

internal sealed class ShipmentEventConfiguration : IEntityTypeConfiguration<ShipmentEvent>
{
    public void Configure(EntityTypeBuilder<ShipmentEvent> builder)
    {
        builder.ToTable("ShipmentEvents");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.EventType).HasConversion<string>().HasMaxLength(32);
        builder.Property(x => x.Notes).HasMaxLength(1024);
        builder.HasIndex(x => new { x.ShipmentId, x.OccurredAtUtc });
        builder.HasOne(x => x.Shipment)
            .WithMany(x => x.Events)
            .HasForeignKey(x => x.ShipmentId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Employee)
            .WithMany(x => x.ShipmentEvents)
            .HasForeignKey(x => x.EmployeeId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

internal sealed class ExceptionCaseConfiguration : IEntityTypeConfiguration<ExceptionCase>
{
    public void Configure(EntityTypeBuilder<ExceptionCase> builder)
    {
        builder.ToTable("ExceptionCases", t =>
            t.HasCheckConstraint(
                "CK_ExceptionCases_PackageOrShipment",
                "[PackageId] IS NOT NULL OR [ShipmentId] IS NOT NULL"));
        builder.HasKey(x => x.Id);
        builder.Property(x => x.CaseNumber).HasMaxLength(32).IsRequired();
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(32);
        builder.Property(x => x.Reason).HasMaxLength(512).IsRequired();
        builder.HasIndex(x => x.CaseNumber).IsUnique();
        builder.HasOne(x => x.Package)
            .WithMany(x => x.ExceptionCases)
            .HasForeignKey(x => x.PackageId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Shipment)
            .WithMany(x => x.ExceptionCases)
            .HasForeignKey(x => x.ShipmentId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.AssignedEmployee)
            .WithMany(x => x.AssignedExceptionCases)
            .HasForeignKey(x => x.AssignedEmployeeId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
