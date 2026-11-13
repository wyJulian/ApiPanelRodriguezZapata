using Domain.Worksites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.WorksitePrices;

namespace DAL.Configuration
{
    public class WorksitePriceConfiguration : IEntityTypeConfiguration<WorksitePrice>
    {
        public void Configure(EntityTypeBuilder<WorksitePrice> builder)
        {
            builder.ToTable("WorksitePrice", schema: "Catalog");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Material)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.PricePerM3)
                .HasPrecision(18, 2);

            builder.Property(x => x.LegacyId)
                .HasMaxLength(20);

            builder.HasIndex(x => x.WorksiteId)
                .HasDatabaseName("IX_WorksitePrice_WorksiteId");

            builder.HasIndex(x => new { x.WorksiteId, x.Material })
                .IsUnique()
                .HasDatabaseName("UX_WorksitePrice_WorksiteId_Material");

            builder.HasIndex(x => x.LegacyId)
                .HasDatabaseName("IX_WorksitePrice_LegacyId");
        }
    }
}
