using Domain.Trucks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.TruckTires;

namespace DAL.Configuration
{
    public class TruckTireConfiguration : IEntityTypeConfiguration<TruckTire>
    {
        public void Configure(EntityTypeBuilder<TruckTire> builder)
        {
            builder.ToTable("TruckTire", schema: "Fleet");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Position)
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(x => x.Brand)
                .HasMaxLength(100);

            builder.Property(x => x.TreadDepthMm)
                .HasPrecision(6, 1);

            builder.Property(x => x.Condition)
                .HasMaxLength(1);

            builder.Property(x => x.Notes)
                .HasMaxLength(300);

            builder.Property(x => x.LegacyId)
                .HasMaxLength(20);

            builder.HasIndex(x => x.TruckId)
                .HasDatabaseName("IX_TruckTire_TruckId");

            builder.HasIndex(x => x.LegacyId)
                .HasDatabaseName("IX_TruckTire_LegacyId");
        }
    }
}
