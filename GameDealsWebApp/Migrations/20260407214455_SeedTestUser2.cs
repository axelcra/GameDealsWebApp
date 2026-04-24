using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GameDealsWebApp.Migrations
{
    /// <inheritdoc />
    public partial class SeedTestUser2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: "test-user-1",
                column: "PasswordHash",
                value: "$2a$11$YsARNkjGBQoTAcuWBMBJCOX6Tfp3yG4R7Mj8KQZ1sVhLpNwEaDe4m");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: "test-user-1",
                column: "PasswordHash",
                value: "$2a$11$X999jYNR9l5nyXyCODGSmeALMCMGSFGWWnfYYuxnYHorOpJMIs..y");
        }
    }
}
