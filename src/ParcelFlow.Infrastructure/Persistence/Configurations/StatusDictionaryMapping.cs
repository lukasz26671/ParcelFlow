using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParcelFlow.Domain.Entities.Dictionaries;
using ParcelFlow.Domain.Entities.Exceptions;
using ParcelFlow.Domain.Entities.Orders;
using ParcelFlow.Domain.Entities.Packages;
using ParcelFlow.Domain.Entities.Shipments;
using ParcelFlow.Domain.Entities.Warehouse;

namespace ParcelFlow.Infrastructure.Persistence.Configurations;

internal static class StatusDictionaryMapping
{
    public static void MapOrderStatus(EntityTypeBuilder<Order> builder) =>
        builder.Property(x => x.Status)
            .HasColumnName("StatusId")
            .HasConversion(
                status => DictionaryItemIds.For(status).Value,
                id => DictionaryItemIds.ToEnum<OrderStatus>(id));

    public static void MapPackageStatus(EntityTypeBuilder<Package> builder) =>
        builder.Property(x => x.Status)
            .HasColumnName("StatusId")
            .HasConversion(
                status => DictionaryItemIds.For(status).Value,
                id => DictionaryItemIds.ToEnum<PackageStatus>(id));

    public static void MapShipmentStatus(EntityTypeBuilder<Shipment> builder) =>
        builder.Property(x => x.Status)
            .HasColumnName("StatusId")
            .HasConversion(
                status => DictionaryItemIds.For(status).Value,
                id => DictionaryItemIds.ToEnum<ShipmentStatus>(id));

    public static void MapExceptionCaseStatus(EntityTypeBuilder<ExceptionCase> builder) =>
        builder.Property(x => x.Status)
            .HasColumnName("StatusId")
            .HasConversion(
                status => DictionaryItemIds.For(status).Value,
                id => DictionaryItemIds.ToEnum<ExceptionCaseStatus>(id));

    public static void MapConveyorLineStatus(EntityTypeBuilder<ConveyorLine> builder) =>
        builder.Property(x => x.Status)
            .HasColumnName("StatusId")
            .HasConversion(
                status => DictionaryItemIds.For(status).Value,
                id => DictionaryItemIds.ToEnum<ConveyorLineStatus>(id));
}
