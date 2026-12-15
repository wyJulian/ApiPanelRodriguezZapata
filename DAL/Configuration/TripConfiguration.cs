using Domain.Trips;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Configuration
{
    public class TripConfiguration : IEntityTypeConfiguration<Trip>
    {
        public void Configure(EntityTypeBuilder<Trip> builder)
        {
            builder.ToTable("Trip", schema: "Operations");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Type)
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(x => x.ReceiptNumber)
                .HasMaxLength(50);

            builder.Property(x => x.DispatchNote)
                .HasMaxLength(50);

            builder.Property(x => x.Material)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.Unit)
                .HasMaxLength(10)
                .IsRequired();

            builder.Property(x => x.Quantity)
                .HasPrecision(9, 2);

            builder.Property(x => x.Km)
                .HasPrecision(9, 2);

            builder.Property(x => x.VolumeM3)
                .HasPrecision(9, 2);

            builder.Property(x => x.PricePerM3)
                .HasPrecision(18, 2);

            builder.Property(x => x.TripValue)
                .HasPrecision(18, 2);

            builder.Property(x => x.Total)
                .HasPrecision(18, 2)
                .HasComputedColumnSql("CAST(ISNULL([TripValue], ROUND([VolumeM3] * [PricePerM3], 0)) AS decimal(18,2))", stored: true);

            builder.Property(x => x.LegacyId)
                .HasMaxLength(20);

            builder.HasIndex(x => x.TruckId)
                .HasDatabaseName("IX_Trip_TruckId");

            builder.HasIndex(x => x.ClientId)
                .HasDatabaseName("IX_Trip_ClientId");

            builder.HasIndex(x => x.WorksiteId)
                .HasDatabaseName("IX_Trip_WorksiteId");

            builder.HasIndex(x => x.BillingStatementId)
                .HasDatabaseName("IX_Trip_BillingStatementId");

            builder.HasIndex(x => x.InvoiceId)
                .HasDatabaseName("IX_Trip_InvoiceId");

            builder.HasIndex(x => x.LegacyId)
                .HasDatabaseName("IX_Trip_LegacyId");
        }
    }
}
