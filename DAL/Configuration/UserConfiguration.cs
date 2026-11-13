using Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Configuration
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("User", schema: "Accounts");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Email)
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(x => x.FirstName)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.MiddleName)
                .HasMaxLength(100);

            builder.Property(x => x.LastName)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.SecondLastName)
                .HasMaxLength(100);

            builder.Property(x => x.PhoneNumber)
                .HasMaxLength(30);

            builder.Property(x => x.PasswordHash)
                .HasMaxLength(500)
                .IsRequired();

            builder.Property(x => x.RecoveryCodeHash)
                .HasMaxLength(500);

            builder.Property(x => x.LegacyId)
                .HasMaxLength(20);

            builder.HasIndex(x => x.Email)
                .IsUnique()
                .HasDatabaseName("UX_User_Email");

            builder.HasIndex(x => x.LegacyId)
                .HasDatabaseName("IX_User_LegacyId");
        }
    }
}
