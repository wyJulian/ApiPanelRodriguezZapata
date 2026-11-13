using Domain.Invoices;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.InvoicePayments;

namespace DAL.Configuration
{
    public class InvoicePaymentConfiguration : IEntityTypeConfiguration<InvoicePayment>
    {
        public void Configure(EntityTypeBuilder<InvoicePayment> builder)
        {
            builder.ToTable("InvoicePayment", schema: "Finance");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Amount)
                .HasPrecision(18, 2);

            builder.Property(x => x.Note)
                .HasMaxLength(300);

            builder.Property(x => x.RecordedBy)
                .HasMaxLength(100);

            builder.Property(x => x.LegacyId)
                .HasMaxLength(20);

            builder.HasIndex(x => x.InvoiceId)
                .HasDatabaseName("IX_InvoicePayment_InvoiceId");

            builder.HasIndex(x => x.LegacyId)
                .HasDatabaseName("IX_InvoicePayment_LegacyId");
        }
    }
}
