using Domain.AccountPayablePayments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Configuration
{
    public class AccountPayablePaymentConfiguration : IEntityTypeConfiguration<AccountPayablePayment>
    {
        public void Configure(EntityTypeBuilder<AccountPayablePayment> builder)
        {
            builder.ToTable("AccountPayablePayment", schema: "Finance");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Amount)
                .HasPrecision(18, 2);

            builder.HasIndex(x => x.AccountPayableId)
                .HasDatabaseName("IX_AccountPayablePayment_AccountPayableId");

            builder.HasIndex(x => x.ExpenseId)
                .HasDatabaseName("IX_AccountPayablePayment_ExpenseId");
        }
    }
}
