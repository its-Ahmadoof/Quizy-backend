using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Quizzy.Backend.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCountryCallingCodeToUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CountryCallingCode",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CountryCallingCode",
                table: "Users");
        }
    }
}
