using Domain.AccountsPayable;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Configuration
{
    public class AccountPayableConfiguration : IEntityTypeConfiguration<AccountPayable>
    {
        public void Configure(EntityTypeBuilder<AccountPayable> builder)
        {
            builder.ToTable("AccountPayable", schema: "Finance");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Category)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.Description)
                .HasMaxLength(500);

            builder.Property(x => x.Supplier)
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(x => x.SupplierInvoice)
                .HasMaxLength(50);

            builder.Property(x => x.Amount)
                .HasPrecision(18, 2);

            builder.Property(x => x.Status)
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(x => x.LegacyId)
                .HasMaxLength(20);

            builder.HasIndex(x => x.TruckId)
                .HasDatabaseName("IX_AccountPayable_TruckId");

            builder.HasIndex(x => x.ExpenseId)
                .HasDatabaseName("IX_AccountPayable_ExpenseId");

            builder.HasIndex(x => x.WorksiteId)
                .HasDatabaseName("IX_AccountPayable_WorksiteId");

            builder.HasIndex(x => x.LegacyId)
                .HasDatabaseName("IX_AccountPayable_LegacyId");
        }
    }
}
