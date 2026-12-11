using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Warehouse;

namespace ParcelFlow.Infrastructure.Persistence.Configurations;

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
        AuditableEntityConfiguration.ConfigureAuditProperties(builder);
    }
}
