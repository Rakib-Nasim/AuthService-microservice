using System.Threading;
using System.Threading.Tasks;
using AuthService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<Role> Roles { get; }
    DbSet<UserRole> UserRoles { get; }
    DbSet<Menu> Menus { get; }
    DbSet<RoleMenuPermission> RoleMenuPermissions { get; }
    DbSet<UserMenuPermission> UserMenuPermissions { get; }
    DbSet<UserPublicKey> UserPublicKeys { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
