using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Library_Management_System.Data.Migrations.SeedingData
{
    /// <inheritdoc />
    public partial class SeedInitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "Category", "ISBN", "PublishedDate", "Title" },
                values: new object[,]
                {
                    { 1, "Robert C. Martin", "Programming", "9780132350884", new DateTime(2008, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Clean Code" },
                    { 2, "Erich Gamma", "Programming", "9780201633610", new DateTime(1994, 10, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Design Patterns" }
                });

            migrationBuilder.InsertData(
                table: "Members",
                columns: new[] { "Id", "Email", "FullName", "IsActive", "Phone" },
                values: new object[] { 1, "john@example.com", "John Doe", true, "9876543210" });

            migrationBuilder.InsertData(
                table: "Copies",
                columns: new[] { "Id", "Barcode", "BookId", "Status" },
                values: new object[] { 1, "BC1001", 1, 0 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Copies",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
