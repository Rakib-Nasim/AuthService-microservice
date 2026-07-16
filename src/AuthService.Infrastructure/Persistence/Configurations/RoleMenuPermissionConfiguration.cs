using AuthService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuthService.Infrastructure.Persistence.Configurations;

public class RoleMenuPermissionConfiguration : IEntityTypeConfiguration<RoleMenuPermission>
{
    public void Configure(EntityTypeBuilder<RoleMenuPermission> builder)
    {
        builder.HasKey(rmp => new { rmp.RoleId, rmp.MenuId });

        builder.HasOne(rmp => rmp.Role)
            .WithMany(r => r.RoleMenuPermissions)
            .HasForeignKey(rmp => rmp.RoleId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(rmp => rmp.Menu)
            .WithMany(m => m.RoleMenuPermissions)
            .HasForeignKey(rmp => rmp.MenuId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(rmp => rmp.CreatedBy)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(rmp => rmp.CreatedAt)
            .IsRequired();

        builder.Property(rmp => rmp.UpdatedBy)
            .HasMaxLength(100);

        builder.Property(rmp => rmp.Status)
            .IsRequired()
            .HasDefaultValue(true);
    }
}
