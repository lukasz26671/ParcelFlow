using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Shipments.Simulation;

namespace ParcelFlow.Infrastructure.Persistence.Configurations;

internal sealed class ShipmentSimulationDecisionLogConfiguration
    : IEntityTypeConfiguration<ShipmentSimulationDecisionLog>
{
    public void Configure(EntityTypeBuilder<ShipmentSimulationDecisionLog> builder)
    {
        builder.ToTable("ShipmentSimulationDecisionLogs");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.TurnId).HasMaxLength(64).IsRequired();
        builder.Property(x => x.TrackingNumber).HasMaxLength(64).IsRequired();
        builder.Property(x => x.StatusBefore).HasConversion<string>().HasMaxLength(32);
        builder.Property(x => x.StatusAfter).HasConversion<string>().HasMaxLength(32);
        builder.Property(x => x.Action).HasConversion<string>().HasMaxLength(32);
        builder.Property(x => x.Scenario).HasConversion<string>().HasMaxLength(32);
        builder.HasIndex(x => new { x.RunId, x.TurnNumber, x.ShipmentId }).IsUnique();
        builder.HasIndex(x => x.TurnId);
        builder.HasOne(x => x.Run)
            .WithMany(x => x.DecisionLogs)
            .HasForeignKey(x => x.RunId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Shipment)
            .WithMany()
            .HasForeignKey(x => x.ShipmentId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.ExceptionCase)
            .WithMany()
            .HasForeignKey(x => x.ExceptionCaseId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
