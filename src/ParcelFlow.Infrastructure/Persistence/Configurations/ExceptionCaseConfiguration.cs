using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Exceptions;

namespace ParcelFlow.Infrastructure.Persistence.Configurations;

internal sealed class ExceptionCaseConfiguration : IEntityTypeConfiguration<ExceptionCase>
{
    public void Configure(EntityTypeBuilder<ExceptionCase> builder)
    {
        builder.ToTable("ExceptionCases", t =>
            t.HasCheckConstraint(
                "CK_ExceptionCases_PackageOrShipment",
                "[PackageId] IS NOT NULL OR [ShipmentId] IS NOT NULL"));
        builder.HasKey(x => x.Id);
        builder.Property(x => x.CaseNumber).HasMaxLength(32).IsRequired();
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(32);
        builder.Property(x => x.Reason).HasMaxLength(512).IsRequired();
        builder.Property(x => x.Notes).HasMaxLength(1024);
        builder.HasIndex(x => x.CaseNumber).IsUnique();
        builder.HasOne(x => x.ExceptionReasonCode)
            .WithMany(x => x.ExceptionCases)
            .HasForeignKey(x => x.ExceptionReasonCodeId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Package)
            .WithMany(x => x.ExceptionCases)
            .HasForeignKey(x => x.PackageId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Shipment)
            .WithMany(x => x.ExceptionCases)
            .HasForeignKey(x => x.ShipmentId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.AssignedEmployee)
            .WithMany(x => x.AssignedExceptionCases)
            .HasForeignKey(x => x.AssignedEmployeeId)
            .OnDelete(DeleteBehavior.SetNull);
        AuditableEntityConfiguration.ConfigureAuditProperties(builder);
    }
}
