using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GameDealsWebApp.Migrations
{
    /// <inheritdoc />
    public partial class SeedTestUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "Email", "Id", "Name", "PasswordHash" },
                values: new object[] { "test-user-1", "test@test.com", 0, "Test User", "$2a$11$X999jYNR9l5nyXyCODGSmeALMCMGSFGWWnfYYuxnYHorOpJMIs..y" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: "test-user-1");
        }
    }
}
