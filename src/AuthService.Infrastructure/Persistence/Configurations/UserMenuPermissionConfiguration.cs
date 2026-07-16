using AuthService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuthService.Infrastructure.Persistence.Configurations;

public class UserMenuPermissionConfiguration : IEntityTypeConfiguration<UserMenuPermission>
{
    public void Configure(EntityTypeBuilder<UserMenuPermission> builder)
    {
        builder.HasKey(ump => new { ump.UserId, ump.MenuId });

        builder.HasOne(ump => ump.User)
            .WithMany(u => u.UserMenuPermissions)
            .HasForeignKey(ump => ump.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ump => ump.Menu)
            .WithMany(m => m.UserMenuPermissions)
            .HasForeignKey(ump => ump.MenuId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(ump => ump.CreatedBy)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(ump => ump.CreatedAt)
            .IsRequired();

        builder.Property(ump => ump.UpdatedBy)
            .HasMaxLength(100);

        builder.Property(ump => ump.Status)
            .IsRequired()
            .HasDefaultValue(true);
    }
}
