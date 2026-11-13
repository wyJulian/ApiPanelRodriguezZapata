using Domain.BillingStatements;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.BillingStatementWorksites;

namespace DAL.Configuration
{
    public class BillingStatementWorksiteConfiguration : IEntityTypeConfiguration<BillingStatementWorksite>
    {
        public void Configure(EntityTypeBuilder<BillingStatementWorksite> builder)
        {
            builder.ToTable("BillingStatementWorksite", schema: "Operations");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.LegacyId)
                .HasMaxLength(20);

            builder.HasIndex(x => x.BillingStatementId)
                .HasDatabaseName("IX_BillingStatementWorksite_BillingStatementId");

            builder.HasIndex(x => x.WorksiteId)
                .HasDatabaseName("IX_BillingStatementWorksite_WorksiteId");

            builder.HasIndex(x => x.LegacyId)
                .HasDatabaseName("IX_BillingStatementWorksite_LegacyId");
        }
    }
}
