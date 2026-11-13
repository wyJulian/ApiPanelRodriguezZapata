using Domain.BillingStatements;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Configuration
{
    public class BillingStatementConfiguration : IEntityTypeConfiguration<BillingStatement>
    {
        public void Configure(EntityTypeBuilder<BillingStatement> builder)
        {
            builder.ToTable("BillingStatement", schema: "Operations");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.LegacyId)
                .HasMaxLength(20);

            builder.Property(x => x.PdfPath)
                .HasMaxLength(260);

            builder.Property(x => x.PdfName)
                .HasMaxLength(255);

            builder.HasIndex(x => x.ClientId)
                .HasDatabaseName("IX_BillingStatement_ClientId");

            builder.HasIndex(x => x.InvoiceId)
                .HasDatabaseName("IX_BillingStatement_InvoiceId");

            builder.HasIndex(x => new { x.ClientId, x.Number })
                .IsUnique()
                .HasDatabaseName("UX_BillingStatement_ClientId_Number");

            builder.HasIndex(x => x.LegacyId)
                .HasDatabaseName("IX_BillingStatement_LegacyId");
        }
    }
}
