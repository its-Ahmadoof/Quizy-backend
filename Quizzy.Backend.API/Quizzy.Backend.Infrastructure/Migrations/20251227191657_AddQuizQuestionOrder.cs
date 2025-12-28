using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Quizzy.Backend.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddQuizQuestionOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Order",
                table: "QuestionQuiz",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Order",
                table: "QuestionQuiz");
        }
    }
}
