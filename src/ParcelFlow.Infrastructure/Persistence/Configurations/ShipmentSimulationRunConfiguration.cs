using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Shipments.Simulation;

namespace ParcelFlow.Infrastructure.Persistence.Configurations;

internal sealed class ShipmentSimulationRunConfiguration : IEntityTypeConfiguration<ShipmentSimulationRun>
{
    public void Configure(EntityTypeBuilder<ShipmentSimulationRun> builder)
    {
        builder.ToTable("ShipmentSimulationRuns");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Mode).HasConversion<string>().HasMaxLength(32);
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(32);
        builder.Property(x => x.LastError).HasMaxLength(1024);
        builder.Property(x => x.LastCompletedTurnId).HasMaxLength(64);
        builder.Property(x => x.LeaseOwner).HasMaxLength(128);
        builder.Property(x => x.RowVersion).IsRowVersion();
        builder.HasIndex(x => x.Status);
    }
}
