using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using ParcelFlow.Domain.Entities.Dictionaries;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Infrastructure.Persistence.Configurations;

internal sealed class DictionaryItemConfiguration : IEntityTypeConfiguration<DictionaryItem>
{
    public void Configure(EntityTypeBuilder<DictionaryItem> builder)
    {
        builder.ToTable("DictionaryItems");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasConversion(new ValueConverter<DictionaryItemId, int>(
                id => id.Value,
                value => DictionaryItemId.From(value)));
        builder.Property(x => x.DictionaryType).HasMaxLength(64).IsRequired();
        builder.Property(x => x.Code).HasMaxLength(64).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(128).IsRequired();
        builder.HasIndex(x => new { x.DictionaryType, x.Code }).IsUnique();

        builder.HasData(DictionaryCatalog.All.Select(item => new
        {
            Id = item.Id,
            DictionaryType = item.DictionaryType,
            Code = item.Code,
            Name = item.Name,
        }));
    }
}
