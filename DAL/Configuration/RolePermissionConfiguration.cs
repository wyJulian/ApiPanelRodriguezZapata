using Domain.RolePermissions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Configuration
{
    public class RolePermissionConfiguration : IEntityTypeConfiguration<RolePermission>
    {
        public void Configure(EntityTypeBuilder<RolePermission> builder)
        {
            builder.ToTable("RolePermission", schema: "Accounts");

            builder.HasKey(x => x.Id);

            builder.HasIndex(x => new { x.RoleId, x.PageId })
                .IsUnique()
                .HasDatabaseName("UX_RolePermission_RoleId_PageId");

            builder.HasIndex(x => x.PageId)
                .HasDatabaseName("IX_RolePermission_PageId");
        }
    }
}
