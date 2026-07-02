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
        var adminPasswordHash = "$2a$11$0V5/M9P5g8/jCj27q5Uv5e4gW2c.vB5Z8Z/p4sA5ZqN6YlD/J0uGu"; // Admin@123
        var userPasswordHash = "$2a$11$Z6gM/mIq.tO1iCq7hF39m.wP1j1yZ1oG7CjY5P7Z/pN5YlD/J0uGu";  // User@123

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

        modelBuilder.Entity<Menu>().HasData(
            new Menu 
            { 
                Id = ordersMenuId, 
                Name = "Orders", 
                Path = "/orders",
                CreatedBy = systemUser,
                CreatedAt = baseDate,
                RowStatus = true,
                Status = true
            }
        );

        modelBuilder.Entity<RoleMenuPermission>().HasData(
            new RoleMenuPermission
            {
                RoleId = adminRoleId,
                MenuId = ordersMenuId,
                CanRead = true,
                CanWrite = true,
                CanGetById = true,
                CanGetAll = true,
                CanUpdate = true,
                CanDelete = true,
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
                CanWrite = false,
                CanGetById = true,
                CanGetAll = true,
                CanUpdate = false,
                CanDelete = false,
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
                CanWrite = true,
                CanGetById = true,
                CanGetAll = true,
                CanUpdate = false,
                CanDelete = false,
                CreatedBy = systemUser,
                CreatedAt = baseDate,
                RowStatus = true,
                Status = true
            }
        );
    }
}
