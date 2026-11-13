using Domain.DocumentExpirations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Configuration
{
    public class DocumentExpirationConfiguration : IEntityTypeConfiguration<DocumentExpiration>
    {
        public void Configure(EntityTypeBuilder<DocumentExpiration> builder)
        {
            builder.ToTable("DocumentExpiration", schema: "Fleet");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Document)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.LegacyId)
                .HasMaxLength(20);

            builder.HasIndex(x => x.TruckId)
                .HasDatabaseName("IX_DocumentExpiration_TruckId");

            builder.HasIndex(x => x.LegacyId)
                .HasDatabaseName("IX_DocumentExpiration_LegacyId");
        }
    }
}
