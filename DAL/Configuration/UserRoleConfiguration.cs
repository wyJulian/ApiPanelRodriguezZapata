using Domain.UserRoles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Configuration
{
    public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
    {
        public void Configure(EntityTypeBuilder<UserRole> builder)
        {
            builder.ToTable("UserRole", schema: "Accounts");

            builder.HasKey(x => x.Id);

            builder.HasIndex(x => new { x.UserId, x.RoleId })
                .IsUnique()
                .HasDatabaseName("UX_UserRole_UserId_RoleId");

            builder.HasIndex(x => x.RoleId)
                .HasDatabaseName("IX_UserRole_RoleId");
        }
    }
}
