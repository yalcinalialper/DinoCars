using DinoCars.AppLogic.Quotes;
using DinoCars.Domain.Quotes;
using DinoCars.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DinoCars.Infrastructure.Repositories
{
    internal sealed class QuoteRequestRepository(ApplicationDbContext context) : IQuoteRequestRepository
    {
        public Task<QuoteRequest?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            context.QuoteRequests.FirstOrDefaultAsync(q => q.Id == id, cancellationToken);

        public async Task<IReadOnlyList<QuoteRequest>> GetByStatusAsync(QuoteRequestStatus status, CancellationToken cancellationToken = default) =>
            await context.QuoteRequests
                .AsNoTracking()
                .Where(q => q.Status == status)
                .OrderByDescending(q => q.CreatedAtUtc)
                .ToListAsync(cancellationToken);

        public Task<int> CountByStatusAsync(QuoteRequestStatus status, CancellationToken cancellationToken = default) =>
            context.QuoteRequests.CountAsync(q => q.Status == status, cancellationToken);

        public Task<int> CountCreatedSinceAsync(DateTime sinceUtc, CancellationToken cancellationToken = default) =>
            context.QuoteRequests.CountAsync(q => q.CreatedAtUtc >= sinceUtc, cancellationToken);

        public Task<int> CountOpenForPhoneAsync(string phone, CancellationToken cancellationToken = default)
        {
            var normalized = phone.Trim();

            return context.QuoteRequests.CountAsync(
                q => q.Phone == normalized && q.Status != QuoteRequestStatus.Closed,
                cancellationToken);
        }

        public void Add(QuoteRequest quoteRequest) => context.QuoteRequests.Add(quoteRequest);
    }
}
