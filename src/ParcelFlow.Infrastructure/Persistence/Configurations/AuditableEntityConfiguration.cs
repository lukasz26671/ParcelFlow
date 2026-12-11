using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParcelFlow.Domain.Entities.Auditing;
using ParcelFlow.Domain.Entities.Employees;

namespace ParcelFlow.Infrastructure.Persistence.Configurations;

internal static class AuditableEntityConfiguration
{
    public static void ConfigureAuditProperties<TEntity>(
        EntityTypeBuilder<TEntity> builder,
        bool createdAtRequired = false)
        where TEntity : class, IAuditableEntity
    {
        builder.Property(x => x.CreatedAtUtc).IsRequired(createdAtRequired);
        builder.Property(x => x.UpdatedAtUtc);

        builder.HasOne<Employee>()
            .WithMany()
            .HasForeignKey(x => x.CreatedById)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Employee>()
            .WithMany()
            .HasForeignKey(x => x.UpdatedById)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
