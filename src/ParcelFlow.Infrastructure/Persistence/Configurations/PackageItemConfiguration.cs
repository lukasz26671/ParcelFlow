using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Packages;

namespace ParcelFlow.Infrastructure.Persistence.Configurations;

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
