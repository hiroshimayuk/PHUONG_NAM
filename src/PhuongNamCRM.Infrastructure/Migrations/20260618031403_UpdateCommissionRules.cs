using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PhuongNamCRM.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCommissionRules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Commissions_TransactionId",
                table: "Commissions");

            migrationBuilder.AddColumn<decimal>(
                name: "CoSalesSplitPercentage",
                table: "Transactions",
                type: "decimal(5,4)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CoSalesUserId",
                table: "Transactions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "MinTransactionValue",
                table: "CommissionRules",
                type: "decimal(18,0)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.UpdateData(
                table: "CommissionRules",
                keyColumn: "RuleId",
                keyValue: 1,
                column: "MinTransactionValue",
                value: 0m);

            migrationBuilder.UpdateData(
                table: "CommissionRules",
                keyColumn: "RuleId",
                keyValue: 2,
                column: "MinTransactionValue",
                value: 0m);

            migrationBuilder.UpdateData(
                table: "CommissionRules",
                keyColumn: "RuleId",
                keyValue: 3,
                column: "MinTransactionValue",
                value: 0m);

            migrationBuilder.UpdateData(
                table: "CommissionRules",
                keyColumn: "RuleId",
                keyValue: 4,
                column: "MinTransactionValue",
                value: 0m);

            migrationBuilder.UpdateData(
                table: "CommissionRules",
                keyColumn: "RuleId",
                keyValue: 5,
                column: "MinTransactionValue",
                value: 0m);

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 18, 3, 14, 2, 539, DateTimeKind.Utc).AddTicks(6937));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 18, 3, 14, 2, 539, DateTimeKind.Utc).AddTicks(7721));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 18, 3, 14, 2, 539, DateTimeKind.Utc).AddTicks(7758));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 18, 3, 14, 2, 539, DateTimeKind.Utc).AddTicks(7759));

            migrationBuilder.CreateIndex(
                name: "IX_Commissions_TransactionId",
                table: "Commissions",
                column: "TransactionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Commissions_TransactionId",
                table: "Commissions");

            migrationBuilder.DropColumn(
                name: "CoSalesSplitPercentage",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "CoSalesUserId",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "MinTransactionValue",
                table: "CommissionRules");

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 18, 2, 23, 33, 898, DateTimeKind.Utc).AddTicks(7651));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 18, 2, 23, 33, 898, DateTimeKind.Utc).AddTicks(8431));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 18, 2, 23, 33, 898, DateTimeKind.Utc).AddTicks(8434));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 18, 2, 23, 33, 898, DateTimeKind.Utc).AddTicks(8435));

            migrationBuilder.CreateIndex(
                name: "IX_Commissions_TransactionId",
                table: "Commissions",
                column: "TransactionId",
                unique: true);
        }
    }
}
