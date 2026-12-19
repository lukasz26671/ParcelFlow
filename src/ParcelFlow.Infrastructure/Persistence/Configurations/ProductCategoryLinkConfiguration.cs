using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParcelFlow.Domain.Entities.Catalog;

namespace ParcelFlow.Infrastructure.Persistence.Configurations;

internal sealed class ProductCategoryLinkConfiguration : IEntityTypeConfiguration<ProductCategoryLink>
{
    public void Configure(EntityTypeBuilder<ProductCategoryLink> builder)
    {
        builder.ToTable("ProductCategoryLinks");
        builder.HasKey(x => new { x.ProductId, x.ProductCategoryId });
        builder.HasOne(x => x.Product)
            .WithMany(x => x.CategoryLinks)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.ProductCategory)
            .WithMany(x => x.ProductLinks)
            .HasForeignKey(x => x.ProductCategoryId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => x.ProductCategoryId);
    }
}
