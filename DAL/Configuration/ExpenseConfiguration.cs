using Domain.Expenses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Configuration
{
    public class ExpenseConfiguration : IEntityTypeConfiguration<Expense>
    {
        public void Configure(EntityTypeBuilder<Expense> builder)
        {
            builder.ToTable("Expense", schema: "Finance");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Category)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.Description)
                .HasMaxLength(500);

            builder.Property(x => x.Supplier)
                .HasMaxLength(150);

            builder.Property(x => x.ReceiptNumber)
                .HasMaxLength(50);

            builder.Property(x => x.PaymentMethod)
                .HasMaxLength(50);

            builder.Property(x => x.Subtotal)
                .HasPrecision(18, 2);

            builder.Property(x => x.Tax)
                .HasPrecision(18, 2);

            builder.Property(x => x.Withholding)
                .HasPrecision(18, 2);

            builder.Property(x => x.CreditNote)
                .HasPrecision(18, 2);

            builder.Property(x => x.Amount)
                .HasPrecision(18, 2);

            builder.Property(x => x.LegacyId)
                .HasMaxLength(20);

            builder.HasIndex(x => x.TruckId)
                .HasDatabaseName("IX_Expense_TruckId");

            builder.HasIndex(x => x.WorksiteId)
                .HasDatabaseName("IX_Expense_WorksiteId");

            builder.HasIndex(x => x.LegacyId)
                .HasDatabaseName("IX_Expense_LegacyId");
        }
    }
}
