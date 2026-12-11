using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Numbering;

namespace ParcelFlow.Infrastructure.Persistence.Configurations;

public sealed class DocumentNumberSeriesConfiguration : IEntityTypeConfiguration<DocumentNumberSeries>
{
    public void Configure(EntityTypeBuilder<DocumentNumberSeries> builder)
    {
        builder.ToTable("DocumentNumberSeries");
        builder.HasKey(x => new { x.Series, x.PeriodYear });
        builder.Property(x => x.Series).HasMaxLength(16).IsRequired();
        builder.Property(x => x.NextValue).IsRequired();
    }
}
