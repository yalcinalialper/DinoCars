using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DinoCars.Infrastructure.Migrations
{
    /// <summary>When a customer was asked for a Google review after a visit. Existing visits: never asked (null).</summary>
    public partial class AddReviewRequestedAt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ReviewRequestedAtUtc",
                table: "Reservations",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReviewRequestedAtUtc",
                table: "Reservations");
        }
    }
}
