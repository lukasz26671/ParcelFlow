using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Shipments;

namespace ParcelFlow.Infrastructure.Persistence.Configurations;

internal sealed class ShipmentConfiguration : IEntityTypeConfiguration<Shipment>
{
    public void Configure(EntityTypeBuilder<Shipment> builder)
    {
        builder.ToTable("Shipments");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.TrackingNumber).HasMaxLength(64).IsRequired();
        StatusDictionaryMapping.MapShipmentStatus(builder);
        builder.Property(x => x.RowVersion).IsRowVersion();
        builder.HasIndex(x => x.TrackingNumber).IsUnique();
        builder.HasIndex(x => x.PackageId)
            .IsUnique()
            .HasFilter(ShipmentStatuses.SqlActiveFilter);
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
        AuditableEntityConfiguration.ConfigureAuditProperties(builder);
    }
}
