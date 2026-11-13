using Domain.Invoices;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Configuration
{
    public class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
    {
        public void Configure(EntityTypeBuilder<Invoice> builder)
        {
            builder.ToTable("Invoice", schema: "Finance");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Number)
                .HasMaxLength(30)
                .IsRequired();

            builder.Property(x => x.Amount)
                .HasPrecision(18, 2);

            builder.Property(x => x.Status)
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(x => x.LegacyId)
                .HasMaxLength(20);

            builder.Property(x => x.PdfPath)
                .HasMaxLength(260);

            builder.Property(x => x.PdfName)
                .HasMaxLength(255);

            builder.HasIndex(x => x.ClientId)
                .HasDatabaseName("IX_Invoice_ClientId");

            builder.HasIndex(x => x.Number)
                .IsUnique()
                .HasDatabaseName("UX_Invoice_Number");

            builder.HasIndex(x => x.LegacyId)
                .HasDatabaseName("IX_Invoice_LegacyId");
        }
    }
}
