using DinoCars.Domain.Quotes;

namespace DinoCars.AppLogic.Quotes.Admin
{
    /// <summary>The back-office side: the garage handles incoming quote requests.</summary>
    public interface IQuoteAdminService
    {
        Task<IReadOnlyList<QuoteRequestOverview>> GetByStatusAsync(QuoteRequestStatus status, CancellationToken cancellationToken = default);

        /// <summary>For the counter on the dashboard.</summary>
        Task<int> CountNewAsync(CancellationToken cancellationToken = default);

        Task MarkQuoteSentAsync(Guid quoteRequestId, CancellationToken cancellationToken = default);
        Task CloseAsync(Guid quoteRequestId, CancellationToken cancellationToken = default);
        Task ReopenAsync(Guid quoteRequestId, CancellationToken cancellationToken = default);
        Task SaveStaffNoteAsync(Guid quoteRequestId, string? note, CancellationToken cancellationToken = default);
    }
}
