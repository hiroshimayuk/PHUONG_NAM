using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PhuongNamCRM.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTransactionContractUrl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ContractUrl",
                table: "Transactions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 9, 7, 26, 5, 342, DateTimeKind.Utc).AddTicks(8890));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 9, 7, 26, 5, 342, DateTimeKind.Utc).AddTicks(9668));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 9, 7, 26, 5, 342, DateTimeKind.Utc).AddTicks(9670));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 9, 7, 26, 5, 342, DateTimeKind.Utc).AddTicks(9671));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContractUrl",
                table: "Transactions");

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 9, 1, 57, 57, 39, DateTimeKind.Utc).AddTicks(9630));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 9, 1, 57, 57, 40, DateTimeKind.Utc).AddTicks(424));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 9, 1, 57, 57, 40, DateTimeKind.Utc).AddTicks(426));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 9, 1, 57, 57, 40, DateTimeKind.Utc).AddTicks(427));
        }
    }
}
