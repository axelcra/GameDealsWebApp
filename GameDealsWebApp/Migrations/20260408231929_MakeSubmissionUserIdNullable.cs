using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GameDealsWebApp.Migrations
{
    /// <inheritdoc />
    public partial class MakeSubmissionUserIdNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GameSubmissions_Users_UserId",
                table: "GameSubmissions");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "GameSubmissions",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddForeignKey(
                name: "FK_GameSubmissions_Users_UserId",
                table: "GameSubmissions",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GameSubmissions_Users_UserId",
                table: "GameSubmissions");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "GameSubmissions",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_GameSubmissions_Users_UserId",
                table: "GameSubmissions",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
