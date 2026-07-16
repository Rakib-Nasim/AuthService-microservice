using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthService.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SimplifyPermissionsSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CanGetAll",
                table: "UserMenuPermissions");

            migrationBuilder.DropColumn(
                name: "CanGetById",
                table: "UserMenuPermissions");

            migrationBuilder.DropColumn(
                name: "CanGetAll",
                table: "RoleMenuPermissions");

            migrationBuilder.DropColumn(
                name: "CanGetById",
                table: "RoleMenuPermissions");

            migrationBuilder.RenameColumn(
                name: "CanWrite",
                table: "UserMenuPermissions",
                newName: "CanGivePermission");

            migrationBuilder.RenameColumn(
                name: "CanWrite",
                table: "RoleMenuPermissions",
                newName: "CanGivePermission");

            migrationBuilder.UpdateData(
                table: "UserMenuPermissions",
                keyColumns: new[] { "MenuId", "UserId" },
                keyValues: new object[] { new Guid("55555555-5555-5555-5555-555555555555"), new Guid("22222222-2222-2222-2222-222222222222") },
                column: "CanGivePermission",
                value: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CanGivePermission",
                table: "UserMenuPermissions",
                newName: "CanWrite");

            migrationBuilder.RenameColumn(
                name: "CanGivePermission",
                table: "RoleMenuPermissions",
                newName: "CanWrite");

            migrationBuilder.AddColumn<bool>(
                name: "CanGetAll",
                table: "UserMenuPermissions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanGetById",
                table: "UserMenuPermissions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanGetAll",
                table: "RoleMenuPermissions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanGetById",
                table: "RoleMenuPermissions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "RoleMenuPermissions",
                keyColumns: new[] { "MenuId", "RoleId" },
                keyValues: new object[] { new Guid("148433e0-098c-4525-b8d0-8785273457fc"), new Guid("33333333-3333-3333-3333-333333333333") },
                columns: new[] { "CanGetAll", "CanGetById" },
                values: new object[] { true, true });

            migrationBuilder.UpdateData(
                table: "RoleMenuPermissions",
                keyColumns: new[] { "MenuId", "RoleId" },
                keyValues: new object[] { new Guid("55555555-5555-5555-5555-555555555555"), new Guid("33333333-3333-3333-3333-333333333333") },
                columns: new[] { "CanGetAll", "CanGetById" },
                values: new object[] { true, true });

            migrationBuilder.UpdateData(
                table: "RoleMenuPermissions",
                keyColumns: new[] { "MenuId", "RoleId" },
                keyValues: new object[] { new Guid("66666666-6666-6666-6666-666666666666"), new Guid("33333333-3333-3333-3333-333333333333") },
                columns: new[] { "CanGetAll", "CanGetById" },
                values: new object[] { true, true });

            migrationBuilder.UpdateData(
                table: "RoleMenuPermissions",
                keyColumns: new[] { "MenuId", "RoleId" },
                keyValues: new object[] { new Guid("77777777-7777-7777-7777-777777777777"), new Guid("33333333-3333-3333-3333-333333333333") },
                columns: new[] { "CanGetAll", "CanGetById" },
                values: new object[] { true, true });

            migrationBuilder.UpdateData(
                table: "RoleMenuPermissions",
                keyColumns: new[] { "MenuId", "RoleId" },
                keyValues: new object[] { new Guid("88888888-8888-8888-8888-888888888888"), new Guid("33333333-3333-3333-3333-333333333333") },
                columns: new[] { "CanGetAll", "CanGetById" },
                values: new object[] { true, true });

            migrationBuilder.UpdateData(
                table: "RoleMenuPermissions",
                keyColumns: new[] { "MenuId", "RoleId" },
                keyValues: new object[] { new Guid("55555555-5555-5555-5555-555555555555"), new Guid("44444444-4444-4444-4444-444444444444") },
                columns: new[] { "CanGetAll", "CanGetById" },
                values: new object[] { true, true });

            migrationBuilder.UpdateData(
                table: "UserMenuPermissions",
                keyColumns: new[] { "MenuId", "UserId" },
                keyValues: new object[] { new Guid("55555555-5555-5555-5555-555555555555"), new Guid("22222222-2222-2222-2222-222222222222") },
                columns: new[] { "CanGetAll", "CanGetById", "CanWrite" },
                values: new object[] { true, true, true });
        }
    }
}
