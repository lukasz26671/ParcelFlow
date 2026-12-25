using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Customers;

namespace ParcelFlow.Infrastructure.Persistence.Configurations;

internal sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasMaxLength(32).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(256);
        builder.Property(x => x.Phone).HasMaxLength(64);
        builder.Property(x => x.AddressLine1).HasMaxLength(256);
        builder.Property(x => x.City).HasMaxLength(128);
        builder.Property(x => x.PostalCode).HasMaxLength(32);
        builder.Property(x => x.Country).HasMaxLength(64);
        builder.Property(x => x.Nip).HasMaxLength(128);
        builder.Property(x => x.ContactPerson).HasMaxLength(200);
        builder.HasIndex(x => x.Code).IsUnique();
        AuditableEntityConfiguration.ConfigureAuditProperties(builder, createdAtRequired: true);
    }
}
