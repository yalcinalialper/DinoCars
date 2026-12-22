using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DinoCars.Infrastructure.Migrations
{
    /// <summary>
    /// The garage no longer polishes cars: customers can't book it anymore. Switched off, not deleted,
    /// because earlier appointments may still refer to it.
    /// </summary>
    public partial class RetirePolishingService : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder) =>
            migrationBuilder.Sql("UPDATE [ServiceTypes] SET [IsActive] = 0 WHERE [Code] = N'POLISHING';");

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder) =>
            migrationBuilder.Sql("UPDATE [ServiceTypes] SET [IsActive] = 1 WHERE [Code] = N'POLISHING';");
    }
}
