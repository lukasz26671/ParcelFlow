using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Warehouse;

namespace ParcelFlow.Infrastructure.Persistence.Configurations;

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
        AuditableEntityConfiguration.ConfigureAuditProperties(builder);
    }
}
