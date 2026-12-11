using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ParcelFlow.Infrastructure.Persistence.Configurations;

internal static class AuditableEntityConfiguration
{
    public const int UserIdMaxLength = 128;

    public static void ConfigureAuditProperties(
        EntityTypeBuilder builder,
        bool createdAtRequired = false)
    {
        builder.Property("CreatedAtUtc").IsRequired(createdAtRequired);
        builder.Property("CreatedBy").HasMaxLength(UserIdMaxLength);
        builder.Property("UpdatedAtUtc");
        builder.Property("UpdatedBy").HasMaxLength(UserIdMaxLength);
    }
}
