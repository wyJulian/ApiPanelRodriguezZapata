using Domain.Trucks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Configuration
{
    public class TruckConfiguration : IEntityTypeConfiguration<Truck>
    {
        public void Configure(EntityTypeBuilder<Truck> builder)
        {
            builder.ToTable("Truck", schema: "Fleet");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.LicensePlate)
                .HasMaxLength(10)
                .IsRequired();

            builder.Property(x => x.BedCapacityM3)
                .HasPrecision(9, 2);

            builder.Property(x => x.Brand)
                .HasMaxLength(50);

            builder.Property(x => x.Line)
                .HasMaxLength(50);

            builder.Property(x => x.Model)
                .HasMaxLength(50);

            builder.Property(x => x.Color)
                .HasMaxLength(50);

            builder.Property(x => x.ServiceType)
                .HasMaxLength(50);

            builder.Property(x => x.FuelType)
                .HasMaxLength(30);

            builder.Property(x => x.Axles)
                .HasMaxLength(10);

            builder.Property(x => x.PayloadTons)
                .HasPrecision(9, 2);

            builder.Property(x => x.Engine)
                .HasMaxLength(50);

            builder.Property(x => x.Chassis)
                .HasMaxLength(50);

            builder.Property(x => x.SerialNumber)
                .HasMaxLength(50);

            builder.Property(x => x.EngineDisplacement)
                .HasMaxLength(30);

            builder.Property(x => x.TransitLicense)
                .HasMaxLength(50);

            builder.Property(x => x.Gps)
                .HasMaxLength(50);

            builder.Property(x => x.Owner)
                .HasMaxLength(150);

            builder.Property(x => x.OwnerIdNumber)
                .HasMaxLength(30);

            builder.Property(x => x.AffiliatedCompany)
                .HasMaxLength(150);

            builder.Property(x => x.OwnerPhone)
                .HasMaxLength(30);

            builder.Property(x => x.DriverName)
                .HasMaxLength(150);

            builder.Property(x => x.DriverIdNumber)
                .HasMaxLength(30);

            builder.Property(x => x.DriverLicense)
                .HasMaxLength(30);

            builder.Property(x => x.DriverLicenseCategory)
                .HasMaxLength(10);

            builder.Property(x => x.DriverPhone)
                .HasMaxLength(30);

            builder.Property(x => x.DriverEmergencyContact)
                .HasMaxLength(30);

            builder.Property(x => x.LegacyId)
                .HasMaxLength(20);

            builder.HasIndex(x => x.LicensePlate)
                .IsUnique()
                .HasDatabaseName("UX_Truck_LicensePlate");

            builder.HasIndex(x => x.LegacyId)
                .HasDatabaseName("IX_Truck_LegacyId");
        }
    }
}
