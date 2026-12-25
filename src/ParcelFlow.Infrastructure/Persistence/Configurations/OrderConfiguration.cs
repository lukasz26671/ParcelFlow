using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Orders;

namespace ParcelFlow.Infrastructure.Persistence.Configurations;

internal sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders", table => table.HasCheckConstraint(
            "CK_Orders_DiscountConfiguration",
            "([DiscountType] IS NULL AND [DiscountValue] IS NULL) OR " +
            "([DiscountType] IS NOT NULL AND [DiscountType] = N'FixedAmount' AND [DiscountValue] IS NOT NULL AND [DiscountValue] >= 0) OR " +
            "([DiscountType] IS NOT NULL AND [DiscountType] = N'Percentage' AND [DiscountValue] IS NOT NULL AND [DiscountValue] BETWEEN 0 AND 100)"));
        builder.HasKey(x => x.Id);
        builder.Property(x => x.OrderNumber).HasMaxLength(32).IsRequired();
        builder.Property(x => x.CustomerCodeSnapshot).HasMaxLength(32).IsRequired();
        builder.Property(x => x.CustomerNameSnapshot).HasMaxLength(200).IsRequired();
        builder.Property(x => x.CustomerEmailSnapshot).HasMaxLength(256);
        builder.Property(x => x.CustomerPhoneSnapshot).HasMaxLength(64);
        builder.Property(x => x.CustomerAddressLine1Snapshot).HasMaxLength(256);
        builder.Property(x => x.CustomerCitySnapshot).HasMaxLength(128);
        builder.Property(x => x.CustomerPostalCodeSnapshot).HasMaxLength(32);
        builder.Property(x => x.CustomerCountrySnapshot).HasMaxLength(64);
        builder.Property(x => x.CustomerNipSnapshot).HasMaxLength(128);
        builder.Property(x => x.CustomerContactPersonSnapshot).HasMaxLength(200);
        StatusDictionaryMapping.MapOrderStatus(builder);
        builder.Property(x => x.Priority)
            .HasConversion<string>()
            .HasMaxLength(32)
            .HasDefaultValue(OrderPriority.Normal);
        builder.Property(x => x.SaleType)
            .HasConversion<string>()
            .HasMaxLength(32)
            .HasDefaultValue(SaleType.Receipt);
        builder.Property(x => x.DiscountType).HasConversion<string>().HasMaxLength(32);
        builder.Property(x => x.DiscountValue).HasPrecision(18, 2);
        builder.Property(x => x.RequestedDeliveryDate).HasColumnType("date");
        builder.Property(x => x.Notes).HasMaxLength(1024);
        builder.Property(x => x.RecipientName).HasMaxLength(200);
        builder.Property(x => x.RecipientPhone).HasMaxLength(64);
        builder.Property(x => x.DeliveryAddressLine1).HasMaxLength(520);
        builder.Property(x => x.DeliveryCity).HasMaxLength(128);
        builder.Property(x => x.DeliveryPostalCode).HasMaxLength(32);
        builder.Property(x => x.DeliveryCountry).HasMaxLength(64);
        builder.Property(x => x.RowVersion).IsRowVersion();
        builder.HasIndex(x => x.OrderNumber).IsUnique();
        builder.HasOne(x => x.Customer)
            .WithMany(x => x.Orders)
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);
        AuditableEntityConfiguration.ConfigureAuditProperties(builder);
    }
}
