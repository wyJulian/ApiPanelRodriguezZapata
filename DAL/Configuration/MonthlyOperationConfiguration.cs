using Domain.MonthlyOperations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Configuration
{
    public class MonthlyOperationConfiguration : IEntityTypeConfiguration<MonthlyOperation>
    {
        public void Configure(EntityTypeBuilder<MonthlyOperation> builder)
        {
            builder.ToTable("MonthlyOperation", schema: "Fleet");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Gallons)
                .HasPrecision(9, 2);

            builder.Property(x => x.Hours)
                .HasPrecision(9, 2);

            builder.Property(x => x.LegacyId)
                .HasMaxLength(20);

            builder.HasIndex(x => x.TruckId)
                .HasDatabaseName("IX_MonthlyOperation_TruckId");

            builder.HasIndex(x => new { x.TruckId, x.Month })
                .IsUnique()
                .HasDatabaseName("UX_MonthlyOperation_TruckId_Month");

            builder.HasIndex(x => x.LegacyId)
                .HasDatabaseName("IX_MonthlyOperation_LegacyId");
        }
    }
}
