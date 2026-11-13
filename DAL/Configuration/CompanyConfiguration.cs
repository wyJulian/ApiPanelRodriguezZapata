using Domain.Companies;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Configuration
{
    public class CompanyConfiguration : IEntityTypeConfiguration<Company>
    {
        public void Configure(EntityTypeBuilder<Company> builder)
        {
            builder.ToTable("Company", schema: "Catalog");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(x => x.TaxId)
                .HasMaxLength(30);

            builder.Property(x => x.Address)
                .HasMaxLength(200);

            builder.Property(x => x.City)
                .HasMaxLength(100);

            builder.Property(x => x.Phones)
                .HasMaxLength(100);

            builder.Property(x => x.Email)
                .HasMaxLength(150);

            builder.Property(x => x.LegacyId)
                .HasMaxLength(20);

            builder.HasIndex(x => x.LegacyId)
                .HasDatabaseName("IX_Company_LegacyId");
        }
    }
}
