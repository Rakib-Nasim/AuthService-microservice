using System;
using System.Reflection;
using AuthService.Application.Common.Interfaces;
using AuthService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<Menu> Menus => Set<Menu>();
    public DbSet<RoleMenuPermission> RoleMenuPermissions => Set<RoleMenuPermission>();
    public DbSet<UserMenuPermission> UserMenuPermissions => Set<UserMenuPermission>();
    public DbSet<UserPublicKey> UserPublicKeys => Set<UserPublicKey>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all configurations implementing IEntityTypeConfiguration in this assembly
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        // Seed Data
        var adminUserId = new Guid("11111111-1111-1111-1111-111111111111");
        var regularUserId = new Guid("22222222-2222-2222-2222-222222222222");

        var adminRoleId = new Guid("33333333-3333-3333-3333-333333333333");
        var userRoleId = new Guid("44444444-4444-4444-4444-444444444444");

        var ordersMenuId = new Guid("55555555-5555-5555-5555-555555555555");

        var systemUser = "system";
        var baseDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        // Static pre-generated bcrypt hashes for Admin@123 and User@123
        var adminPasswordHash = "$2a$11$mws5YBxbWKxfOEx3c8Gy5.SSNRTl0FgwcQLI2nVYwjB4SqlL.kETi"; // Admin@123
        var userPasswordHash = "$2a$11$V5NHC4WpziU/.VEWxnAPFuaiRaLpjNPk6vXFEtmvg7Nk9Ex96p2Ne";  // User@123

        modelBuilder.Entity<User>().HasData(
            new User 
            { 
                Id = adminUserId, 
                Username = "admin", 
                PasswordHash = adminPasswordHash, 
                Email = "admin@demo.com",
                CreatedBy = systemUser,
                CreatedAt = baseDate,
                RowStatus = true,
                Status = true
            },
            new User 
            { 
                Id = regularUserId, 
                Username = "user", 
                PasswordHash = userPasswordHash, 
                Email = "user@demo.com",
                CreatedBy = systemUser,
                CreatedAt = baseDate,
                RowStatus = true,
                Status = true
            }
        );

        modelBuilder.Entity<Role>().HasData(
            new Role 
            { 
                Id = adminRoleId, 
                Name = "Admin",
                CreatedBy = systemUser,
                CreatedAt = baseDate,
                RowStatus = true,
                Status = true
            },
            new Role 
            { 
                Id = userRoleId, 
                Name = "User",
                CreatedBy = systemUser,
                CreatedAt = baseDate,
                RowStatus = true,
                Status = true
            }
        );

        modelBuilder.Entity<UserRole>().HasData(
            new UserRole 
            { 
                UserId = adminUserId, 
                RoleId = adminRoleId,
                CreatedBy = systemUser,
                CreatedAt = baseDate,
                RowStatus = true,
                Status = true
            },
            new UserRole 
            { 
                UserId = regularUserId, 
                RoleId = userRoleId,
                CreatedBy = systemUser,
                CreatedAt = baseDate,
                RowStatus = true,
                Status = true
            }
        );

        var adminMenuId = new Guid("148433e0-098c-4525-b8d0-8785273457fc");
        var menusMenuId = new Guid("88888888-8888-8888-8888-888888888888");
        var usersMenuId = new Guid("66666666-6666-6666-6666-666666666666");
        var rolesMenuId = new Guid("77777777-7777-7777-7777-777777777777");

        modelBuilder.Entity<Menu>().HasData(
            new Menu 
            { 
                Id = ordersMenuId, 
                Name = "Order Management", 
                Path = "/pages/orders",
                Icon = "pi pi-fw pi-shopping-cart",
                CreatedBy = systemUser,
                CreatedAt = baseDate,
                RowStatus = true,
                Status = true,
                Order = 0
            },
            new Menu 
            { 
                Id = adminMenuId, 
                Name = "Admin", 
                Path = "/pages/admin",
                Icon = "pi pi-fw pi-cog",
                CreatedBy = systemUser,
                CreatedAt = baseDate,
                RowStatus = true,
                Status = true,
                Order = 1
            },
            new Menu 
            { 
                Id = usersMenuId, 
                Name = "User Management", 
                Path = "/pages/admin/users",
                ParentId = adminMenuId,
                Icon = "pi pi-fw pi-users",
                CreatedBy = systemUser,
                CreatedAt = baseDate,
                RowStatus = true,
                Status = true,
                Order = 1
            },
            new Menu 
            { 
                Id = rolesMenuId, 
                Name = "Role Management", 
                Path = "/pages/admin/roles",
                ParentId = adminMenuId,
                Icon = "pi pi-fw pi-key",
                CreatedBy = systemUser,
                CreatedAt = baseDate,
                RowStatus = true,
                Status = true,
                Order = 2
            },
            new Menu 
            { 
                Id = menusMenuId, 
                Name = "Menu Management", 
                Path = "/pages/admin/menus",
                ParentId = adminMenuId,
                Icon = "pi pi-fw pi-list",
                CreatedBy = systemUser,
                CreatedAt = baseDate,
                RowStatus = true,
                Status = true,
                Order = 3
            }
        );

        modelBuilder.Entity<RoleMenuPermission>().HasData(
            new RoleMenuPermission
            {
                RoleId = adminRoleId,
                MenuId = ordersMenuId,
                CanRead = true,
                CanCreate = true,
                CanUpdate = true,
                CanDelete = true,
                CanGivePermission = true,
                CreatedBy = systemUser,
                CreatedAt = baseDate,
                RowStatus = true,
                Status = true
            },
            new RoleMenuPermission
            {
                RoleId = adminRoleId,
                MenuId = adminMenuId,
                CanRead = true,
                CanCreate = true,
                CanUpdate = true,
                CanDelete = true,
                CanGivePermission = true,
                CreatedBy = systemUser,
                CreatedAt = baseDate,
                RowStatus = true,
                Status = true
            },
            new RoleMenuPermission
            {
                RoleId = adminRoleId,
                MenuId = usersMenuId,
                CanRead = true,
                CanCreate = true,
                CanUpdate = true,
                CanDelete = true,
                CanGivePermission = true,
                CreatedBy = systemUser,
                CreatedAt = baseDate,
                RowStatus = true,
                Status = true
            },
            new RoleMenuPermission
            {
                RoleId = adminRoleId,
                MenuId = rolesMenuId,
                CanRead = true,
                CanCreate = true,
                CanUpdate = true,
                CanDelete = true,
                CanGivePermission = true,
                CreatedBy = systemUser,
                CreatedAt = baseDate,
                RowStatus = true,
                Status = true
            },
            new RoleMenuPermission
            {
                RoleId = adminRoleId,
                MenuId = menusMenuId,
                CanRead = true,
                CanCreate = true,
                CanUpdate = true,
                CanDelete = true,
                CanGivePermission = true,
                CreatedBy = systemUser,
                CreatedAt = baseDate,
                RowStatus = true,
                Status = true
            },
            new RoleMenuPermission
            {
                RoleId = userRoleId,
                MenuId = ordersMenuId,
                CanRead = true,
                CanCreate = false,
                CanUpdate = false,
                CanDelete = false,
                CanGivePermission = false,
                CreatedBy = systemUser,
                CreatedAt = baseDate,
                RowStatus = true,
                Status = true
            }
        );

        modelBuilder.Entity<UserMenuPermission>().HasData(
            new UserMenuPermission
            {
                UserId = regularUserId,
                MenuId = ordersMenuId,
                CanRead = true,
                CanCreate = false,
                CanUpdate = false,
                CanDelete = false,
                CanGivePermission = false,
                CreatedBy = systemUser,
                CreatedAt = baseDate,
                RowStatus = true,
                Status = true
            }
        );
    }
}
