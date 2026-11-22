using Domain.Materials;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Configuration
{
    public class MaterialConfiguration : IEntityTypeConfiguration<Material>
    {
        public void Configure(EntityTypeBuilder<Material> builder)
        {
            builder.ToTable("Material", schema: "Catalog");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.DensityTonsPerM3)
                .HasPrecision(18, 3);

            builder.Property(x => x.PricePerM3)
                .HasPrecision(18, 2);

            builder.Property(x => x.LegacyId)
                .HasMaxLength(20);

            builder.HasIndex(x => x.WorksiteId)
                .HasDatabaseName("IX_Material_WorksiteId");

            builder.HasIndex(x => new { x.WorksiteId, x.Name })
                .IsUnique()
                .HasDatabaseName("UX_Material_WorksiteId_Name");

            builder.HasIndex(x => x.LegacyId)
                .HasDatabaseName("IX_Material_LegacyId");
        }
    }
}
