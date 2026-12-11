using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Packages;

namespace ParcelFlow.Infrastructure.Persistence.Configurations;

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
        AuditableEntityConfiguration.ConfigureAuditProperties(builder);
    }
}
