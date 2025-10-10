using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace library.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_loans_BookId",
                table: "loans",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_loans_UserId",
                table: "loans",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_loans_books_BookId",
                table: "loans",
                column: "BookId",
                principalTable: "books",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_loans_users_UserId",
                table: "loans",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_loans_books_BookId",
                table: "loans");

            migrationBuilder.DropForeignKey(
                name: "FK_loans_users_UserId",
                table: "loans");

            migrationBuilder.DropIndex(
                name: "IX_loans_BookId",
                table: "loans");

            migrationBuilder.DropIndex(
                name: "IX_loans_UserId",
                table: "loans");
        }
    }
}
