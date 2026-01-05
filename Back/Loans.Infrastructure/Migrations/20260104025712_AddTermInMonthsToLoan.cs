using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Loans.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTermInMonthsToLoan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TermInMonths",
                table: "Loans",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TermInMonths",
                table: "Loans");
        }
    }
}
