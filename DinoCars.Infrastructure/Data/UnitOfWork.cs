using DinoCars.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DinoCars.AppLogic
{
    internal sealed class UnitOfWork(ApplicationDbContext context) : IUnitOfWork
    {
        // How long a booking waits for another booking to finish before giving up (milliseconds).
        private const int LockTimeoutMilliseconds = 15_000;

        public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
            context.SaveChangesAsync(cancellationToken);

        public async Task<T> ExecuteExclusivelyAsync<T>(string lockName, Func<Task<T>> action, CancellationToken cancellationToken = default)
        {
            // With connection retries on (recommended for Azure SQL), EF Core runs the whole block again
            // after a dropped connection. Remember what was tracked before, so a retry can forget the
            // entities a failed attempt added and doesn't save them twice.
            var trackedBefore = context.ChangeTracker.Entries()
                .Select(entry => entry.Entity)
                .ToHashSet(ReferenceEqualityComparer.Instance);

            var strategy = context.Database.CreateExecutionStrategy();
            var isRetry = false;

            return await strategy.ExecuteAsync(async () =>
            {
                if (isRetry)
                    ForgetEntitiesAddedSince(trackedBefore);

                isRetry = true;

                await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

                // sp_getapplock: a named lock inside SQL Server. Because the lock belongs to the
                // transaction, it is released automatically on commit or rollback, also if the app crashes.
                // {lockName} is sent as a SQL parameter, not pasted into the SQL text.
                await context.Database.ExecuteSqlAsync($"""
                    DECLARE @result int;
                    EXEC @result = sp_getapplock @Resource = {lockName}, @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = {LockTimeoutMilliseconds};
                    IF @result < 0 THROW 51000, 'Could not acquire the application lock.', 1;
                    """, cancellationToken);

                var result = await action();

                await transaction.CommitAsync(cancellationToken);
                return result;
            });
        }

        private void ForgetEntitiesAddedSince(HashSet<object> trackedBefore)
        {
            var addedByFailedAttempt = context.ChangeTracker.Entries()
                .Where(entry => entry.State == EntityState.Added && !trackedBefore.Contains(entry.Entity))
                .ToList();

            foreach (var entry in addedByFailedAttempt)
                entry.State = EntityState.Detached;
        }
    }
}
