using Domain.Incidents;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Configuration
{
    public class IncidentConfiguration : IEntityTypeConfiguration<Incident>
    {
        public void Configure(EntityTypeBuilder<Incident> builder)
        {
            builder.ToTable("Incident", schema: "Fleet");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Text)
                .HasMaxLength(1000)
                .IsRequired();

            builder.Property(x => x.ReportedBy)
                .HasMaxLength(100);

            builder.Property(x => x.LegacyId)
                .HasMaxLength(20);

            builder.HasIndex(x => x.TruckId)
                .HasDatabaseName("IX_Incident_TruckId");

            builder.HasIndex(x => x.LegacyId)
                .HasDatabaseName("IX_Incident_LegacyId");
        }
    }
}
