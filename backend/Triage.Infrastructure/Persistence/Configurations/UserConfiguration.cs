using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Triage.Core.Entities;
using Triage.Core.Enums;
using Triage.Infrastructure.Constants;

namespace Triage.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable(DatabaseConstants.UsersTable, DatabaseConstants.DefaultSchema);

        builder.HasKey(u => u.UserId);

        builder.Property(u => u.Name)
            .IsRequired()
            .HasMaxLength(DatabaseConstants.UserColumns.NameMaxLength);

        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(DatabaseConstants.UserColumns.EmailMaxLength);

        builder.HasIndex(u => u.Email)
            .IsUnique();

        builder.Property(u => u.PasswordHash)
            .IsRequired()
            .HasMaxLength(DatabaseConstants.UserColumns.PasswordHashMaxLength);

        builder.Property(u => u.Role)
            .IsRequired()
            .HasConversion(
                role => role.ToString(),
                value => Enum.Parse<UserRole>(value, ignoreCase: true))
            .HasMaxLength(DatabaseConstants.UserColumns.RoleMaxLength);

        builder.Property(u => u.DepartmentId)
            .IsRequired(false);

        builder.Property(u => u.PasswordResetTokenHash)
            .HasMaxLength(DatabaseConstants.UserColumns.PasswordResetTokenHashMaxLength);

        builder.Property(u => u.PasswordResetTokenExpiresAt);
    }
}