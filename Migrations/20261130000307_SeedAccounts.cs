using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace wt_lab7_7postgres_efcore_vashamirskaya.Migrations
{
    /// <inheritdoc />
    public partial class SeedAccounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Accounts",
                columns: new[] { "Id", "AccountType", "Balance", "CreatedAt", "IsActive", "OwnerName" },
                values: new object[,]
                {
                    { 1, "Сберегательный", 1500.75m, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "Арина Вашемирская" },
                    { 2, "Кредитный", 320.50m, new DateTime(2026, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), true, "Иван Петров" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
