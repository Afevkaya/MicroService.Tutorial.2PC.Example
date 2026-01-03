using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Coordinator.Migrations
{
    /// <inheritdoc />
    public partial class InitialSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Nodes",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("122c3d11-1ee6-482f-b121-04d1f25939da"), "Stock.Api" },
                    { new Guid("5be02d89-f93b-4750-bbf8-e2ba5c2da709"), "Order.Api" },
                    { new Guid("7619e667-3ec4-4031-ae05-efa84fe0fcee"), "Payment.Api" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Nodes",
                keyColumn: "Id",
                keyValue: new Guid("122c3d11-1ee6-482f-b121-04d1f25939da"));

            migrationBuilder.DeleteData(
                table: "Nodes",
                keyColumn: "Id",
                keyValue: new Guid("5be02d89-f93b-4750-bbf8-e2ba5c2da709"));

            migrationBuilder.DeleteData(
                table: "Nodes",
                keyColumn: "Id",
                keyValue: new Guid("7619e667-3ec4-4031-ae05-efa84fe0fcee"));
        }
    }
}
