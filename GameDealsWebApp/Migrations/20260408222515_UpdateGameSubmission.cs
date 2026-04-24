using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GameDealsWebApp.Migrations
{
    /// <inheritdoc />
    public partial class UpdateGameSubmission : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DemoLinks",
                table: "GameSubmissions",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "GameSubmissions",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "GameName",
                table: "GameSubmissions",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "SubmittedAt",
                table: "GameSubmissions",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DemoLinks",
                table: "GameSubmissions");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "GameSubmissions");

            migrationBuilder.DropColumn(
                name: "GameName",
                table: "GameSubmissions");

            migrationBuilder.DropColumn(
                name: "SubmittedAt",
                table: "GameSubmissions");
        }
    }
}
