using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Orders;

namespace ParcelFlow.Infrastructure.Persistence.Configurations;

internal sealed class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable("OrderItems", table =>
        {
            table.HasCheckConstraint("CK_OrderItems_QuantityPositive", "[Quantity] > 0");
            table.HasCheckConstraint(
                "CK_OrderItems_DiscountConfiguration",
                "([DiscountType] IS NULL AND [DiscountValue] IS NULL) OR " +
                "([DiscountType] IS NOT NULL AND [DiscountType] = N'FixedAmount' AND [DiscountValue] IS NOT NULL AND [DiscountValue] >= 0) OR " +
                "([DiscountType] IS NOT NULL AND [DiscountType] = N'Percentage' AND [DiscountValue] IS NOT NULL AND [DiscountValue] BETWEEN 0 AND 100)");
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.ProductSkuSnapshot).HasMaxLength(64).IsRequired();
        builder.Property(x => x.ProductNameSnapshot).HasMaxLength(200).IsRequired();
        builder.Property(x => x.UnitPrice).HasPrecision(18, 2);
        builder.Property(x => x.DiscountType).HasConversion<string>().HasMaxLength(32);
        builder.Property(x => x.DiscountValue).HasPrecision(18, 2);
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
