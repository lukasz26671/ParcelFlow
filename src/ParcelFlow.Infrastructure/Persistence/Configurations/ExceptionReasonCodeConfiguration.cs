using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Exceptions;

namespace ParcelFlow.Infrastructure.Persistence.Configurations;

internal sealed class ExceptionReasonCodeConfiguration : IEntityTypeConfiguration<ExceptionReasonCode>
{
    public void Configure(EntityTypeBuilder<ExceptionReasonCode> builder)
    {
        builder.ToTable("ExceptionReasonCodes");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasMaxLength(32).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(128).IsRequired();
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.HasIndex(x => x.Code).IsUnique();
        AuditableEntityConfiguration.ConfigureAuditProperties(builder);
    }
}
