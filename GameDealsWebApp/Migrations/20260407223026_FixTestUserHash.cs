using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GameDealsWebApp.Migrations
{
    /// <inheritdoc />
    public partial class FixTestUserHash : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: "test-user-1",
                column: "PasswordHash",
                value: "$$2a$11$HKQ0cBXoY2hb4UuzPZSk2u39EJ4wyNjI4aBNAD3tWbXvxQmSWMMX6");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: "test-user-1",
                column: "PasswordHash",
                value: "$2a$11$YsARNkjGBQoTAcuWBMBJCOX6Tfp3yG4R7Mj8KQZ1sVhLpNwEaDe4m");
        }
    }
}
