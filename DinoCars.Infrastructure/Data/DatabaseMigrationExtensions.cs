using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace DinoCars.Infrastructure.Data
{
    public static class DatabaseMigrationExtensions
    {
        public const string ApplyOnStartupSetting = "Database:ApplyMigrationsOnStartup";

        /// <summary>
        /// Brings the database up to date with the migrations in this build, then runs the seeding
        /// (service types). EF Core takes a database lock first, so two app instances starting at the
        /// same time can't both migrate. Safe to run on every start: applied migrations are skipped.
        /// </summary>
        public static async Task ApplyDatabaseMigrationsAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
        {
            await using var scope = services.CreateAsyncScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<ApplicationDbContext>>();

            var pending = (await context.Database.GetPendingMigrationsAsync(cancellationToken)).ToList();

            if (pending.Count > 0)
                logger.LogInformation("Applying {Count} database migration(s): {Migrations}", pending.Count, string.Join(", ", pending));

            await context.Database.MigrateAsync(cancellationToken);
        }
    }
}
