using AuthService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuthService.Infrastructure.Persistence.Configurations;

public class UserPublicKeyConfiguration : IEntityTypeConfiguration<UserPublicKey>
{
    public void Configure(EntityTypeBuilder<UserPublicKey> builder)
    {
        builder.HasKey(upk => upk.Id);

        builder.HasOne(upk => upk.User)
            .WithMany(u => u.UserPublicKeys)
            .HasForeignKey(upk => upk.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(upk => upk.PublicKeyXml)
            .IsRequired();

        builder.Property(upk => upk.DeviceId)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(upk => upk.UserAgent)
            .HasMaxLength(250);

        builder.Property(upk => upk.LastActiveIp)
            .HasMaxLength(50);

        builder.Property(upk => upk.Token)
            .HasMaxLength(500);

        builder.Property(upk => upk.CreatedBy)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(upk => upk.CreatedAt)
            .IsRequired();

        builder.Property(upk => upk.UpdatedBy)
            .HasMaxLength(100);

        builder.Property(upk => upk.Status)
            .IsRequired()
            .HasDefaultValue(true);
    }
}
