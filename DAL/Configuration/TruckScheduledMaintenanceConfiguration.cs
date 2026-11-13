using Domain.Trucks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.TruckScheduledMaintenances;

namespace DAL.Configuration
{
    public class TruckScheduledMaintenanceConfiguration : IEntityTypeConfiguration<TruckScheduledMaintenance>
    {
        public void Configure(EntityTypeBuilder<TruckScheduledMaintenance> builder)
        {
            builder.ToTable("TruckScheduledMaintenance", schema: "Fleet");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Activity)
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(x => x.Notes)
                .HasMaxLength(500);

            builder.Property(x => x.LegacyId)
                .HasMaxLength(20);

            builder.HasIndex(x => x.TruckId)
                .HasDatabaseName("IX_TruckScheduledMaintenance_TruckId");

            builder.HasIndex(x => x.LegacyId)
                .HasDatabaseName("IX_TruckScheduledMaintenance_LegacyId");
        }
    }
}
