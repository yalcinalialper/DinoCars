using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DinoCars.Infrastructure.Migrations
{
    /// <summary>
    /// The language a customer used on the website (nl, en, fr, ar), on appointments and quote requests.
    /// Existing rows were all made on the Dutch site, so they get "nl".
    /// </summary>
    public partial class AddCustomerLanguage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Language",
                table: "Reservations",
                type: "varchar(2)",
                unicode: false,
                maxLength: 2,
                nullable: false,
                defaultValue: "nl");

            migrationBuilder.AddColumn<string>(
                name: "Language",
                table: "QuoteRequests",
                type: "varchar(2)",
                unicode: false,
                maxLength: 2,
                nullable: false,
                defaultValue: "nl");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Language",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "Language",
                table: "QuoteRequests");
        }
    }
}
