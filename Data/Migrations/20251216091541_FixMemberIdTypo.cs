using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Library_Management_System.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixMemberIdTypo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Loans_Members_MemeberId",
                table: "Loans");

            migrationBuilder.RenameColumn(
                name: "MemeberId",
                table: "Loans",
                newName: "MemberId");

            migrationBuilder.RenameIndex(
                name: "IX_Loans_MemeberId",
                table: "Loans",
                newName: "IX_Loans_MemberId");

            migrationBuilder.AddForeignKey(
                name: "FK_Loans_Members_MemberId",
                table: "Loans",
                column: "MemberId",
                principalTable: "Members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Loans_Members_MemberId",
                table: "Loans");

            migrationBuilder.RenameColumn(
                name: "MemberId",
                table: "Loans",
                newName: "MemeberId");

            migrationBuilder.RenameIndex(
                name: "IX_Loans_MemberId",
                table: "Loans",
                newName: "IX_Loans_MemeberId");

            migrationBuilder.AddForeignKey(
                name: "FK_Loans_Members_MemeberId",
                table: "Loans",
                column: "MemeberId",
                principalTable: "Members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
