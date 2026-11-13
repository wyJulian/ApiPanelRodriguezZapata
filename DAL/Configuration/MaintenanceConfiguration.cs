using Domain.Maintenances;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Configuration
{
    public class MaintenanceConfiguration : IEntityTypeConfiguration<Maintenance>
    {
        public void Configure(EntityTypeBuilder<Maintenance> builder)
        {
            builder.ToTable("Maintenance", schema: "Fleet");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Type)
                .HasMaxLength(1)
                .IsRequired();

            builder.Property(x => x.System)
                .HasMaxLength(100);

            builder.Property(x => x.Description)
                .HasMaxLength(500)
                .IsRequired();

            builder.Property(x => x.Parts)
                .HasMaxLength(500);

            builder.Property(x => x.Workshop)
                .HasMaxLength(150);

            builder.Property(x => x.Amount)
                .HasPrecision(18, 2);

            builder.Property(x => x.ScheduledActivity)
                .HasMaxLength(150);

            builder.Property(x => x.LegacyId)
                .HasMaxLength(20);

            builder.HasIndex(x => x.TruckId)
                .HasDatabaseName("IX_Maintenance_TruckId");

            builder.HasIndex(x => x.ExpenseId)
                .HasDatabaseName("IX_Maintenance_ExpenseId");

            builder.HasIndex(x => x.LegacyId)
                .HasDatabaseName("IX_Maintenance_LegacyId");
        }
    }
}
