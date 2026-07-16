using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AuthService.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAdminAndMenuManagementSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Menus",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "Description", "Icon", "Name", "Order", "ParentId", "Path", "RowStatus", "Status", "UpdatedAt", "UpdatedBy" },
                values: new object[] { new Guid("148433e0-098c-4525-b8d0-8785273457fc"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "system", null, null, "Admin", 1, null, "/pages/admin", true, true, null, null });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666666"),
                columns: new[] { "Order", "ParentId", "Path" },
                values: new object[] { 1, new Guid("148433e0-098c-4525-b8d0-8785273457fc"), "/pages/admin/users" });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: new Guid("77777777-7777-7777-7777-777777777777"),
                columns: new[] { "Order", "ParentId", "Path" },
                values: new object[] { 2, new Guid("148433e0-098c-4525-b8d0-8785273457fc"), "/pages/admin/roles" });

            migrationBuilder.UpdateData(
                table: "RoleMenuPermissions",
                keyColumns: new[] { "MenuId", "RoleId" },
                keyValues: new object[] { new Guid("55555555-5555-5555-5555-555555555555"), new Guid("33333333-3333-3333-3333-333333333333") },
                column: "CanCreate",
                value: true);

            migrationBuilder.UpdateData(
                table: "RoleMenuPermissions",
                keyColumns: new[] { "MenuId", "RoleId" },
                keyValues: new object[] { new Guid("66666666-6666-6666-6666-666666666666"), new Guid("33333333-3333-3333-3333-333333333333") },
                column: "CanCreate",
                value: true);

            migrationBuilder.UpdateData(
                table: "RoleMenuPermissions",
                keyColumns: new[] { "MenuId", "RoleId" },
                keyValues: new object[] { new Guid("77777777-7777-7777-7777-777777777777"), new Guid("33333333-3333-3333-3333-333333333333") },
                column: "CanCreate",
                value: true);

            migrationBuilder.InsertData(
                table: "Menus",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "Description", "Icon", "Name", "Order", "ParentId", "Path", "RowStatus", "Status", "UpdatedAt", "UpdatedBy" },
                values: new object[] { new Guid("88888888-8888-8888-8888-888888888888"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "system", null, null, "Menu Management", 3, new Guid("148433e0-098c-4525-b8d0-8785273457fc"), "/pages/admin/menus", true, true, null, null });

            migrationBuilder.InsertData(
                table: "RoleMenuPermissions",
                columns: new[] { "MenuId", "RoleId", "CanCreate", "CanDelete", "CanGetAll", "CanGetById", "CanRead", "CanUpdate", "CanWrite", "CreatedAt", "CreatedBy", "RowStatus", "Status", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { new Guid("148433e0-098c-4525-b8d0-8785273457fc"), new Guid("33333333-3333-3333-3333-333333333333"), true, true, true, true, true, true, true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "system", true, true, null, null },
                    { new Guid("88888888-8888-8888-8888-888888888888"), new Guid("33333333-3333-3333-3333-333333333333"), true, true, true, true, true, true, true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "system", true, true, null, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RoleMenuPermissions",
                keyColumns: new[] { "MenuId", "RoleId" },
                keyValues: new object[] { new Guid("148433e0-098c-4525-b8d0-8785273457fc"), new Guid("33333333-3333-3333-3333-333333333333") });

            migrationBuilder.DeleteData(
                table: "RoleMenuPermissions",
                keyColumns: new[] { "MenuId", "RoleId" },
                keyValues: new object[] { new Guid("88888888-8888-8888-8888-888888888888"), new Guid("33333333-3333-3333-3333-333333333333") });

            migrationBuilder.DeleteData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888888"));

            migrationBuilder.DeleteData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: new Guid("148433e0-098c-4525-b8d0-8785273457fc"));

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666666"),
                columns: new[] { "Order", "ParentId", "Path" },
                values: new object[] { 0, null, "/pages/users" });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: new Guid("77777777-7777-7777-7777-777777777777"),
                columns: new[] { "Order", "ParentId", "Path" },
                values: new object[] { 0, null, "/pages/roles" });

            migrationBuilder.UpdateData(
                table: "RoleMenuPermissions",
                keyColumns: new[] { "MenuId", "RoleId" },
                keyValues: new object[] { new Guid("55555555-5555-5555-5555-555555555555"), new Guid("33333333-3333-3333-3333-333333333333") },
                column: "CanCreate",
                value: false);

            migrationBuilder.UpdateData(
                table: "RoleMenuPermissions",
                keyColumns: new[] { "MenuId", "RoleId" },
                keyValues: new object[] { new Guid("66666666-6666-6666-6666-666666666666"), new Guid("33333333-3333-3333-3333-333333333333") },
                column: "CanCreate",
                value: false);

            migrationBuilder.UpdateData(
                table: "RoleMenuPermissions",
                keyColumns: new[] { "MenuId", "RoleId" },
                keyValues: new object[] { new Guid("77777777-7777-7777-7777-777777777777"), new Guid("33333333-3333-3333-3333-333333333333") },
                column: "CanCreate",
                value: false);
        }
    }
}
