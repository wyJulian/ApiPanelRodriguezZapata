using Domain.Worksites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Configuration
{
    public class WorksiteConfiguration : IEntityTypeConfiguration<Worksite>
    {
        public void Configure(EntityTypeBuilder<Worksite> builder)
        {
            builder.ToTable("Worksite", schema: "Catalog");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(x => x.Location)
                .HasMaxLength(200);

            builder.Property(x => x.Contact)
                .HasMaxLength(150);

            builder.Property(x => x.Phone)
                .HasMaxLength(30);

            builder.Property(x => x.Email)
                .HasMaxLength(150);

            builder.Property(x => x.ChargeType)
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(x => x.KmTariff)
                .HasPrecision(18, 2);

            builder.Property(x => x.DefaultKm)
                .HasPrecision(9, 2);

            builder.Property(x => x.TripPrice)
                .HasPrecision(18, 2);

            builder.Property(x => x.Status)
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(x => x.LegacyId)
                .HasMaxLength(20);

            builder.HasIndex(x => x.ClientId)
                .HasDatabaseName("IX_Worksite_ClientId");

            builder.HasIndex(x => x.LegacyId)
                .HasDatabaseName("IX_Worksite_LegacyId");
        }
    }
}
