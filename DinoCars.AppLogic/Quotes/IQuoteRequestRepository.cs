using DinoCars.Domain.Quotes;

namespace DinoCars.AppLogic.Quotes
{
    public interface IQuoteRequestRepository
    {
        /// <summary>Tracked, so changes are saved by the unit of work.</summary>
        Task<QuoteRequest?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>Read-only, newest first.</summary>
        Task<IReadOnlyList<QuoteRequest>> GetByStatusAsync(QuoteRequestStatus status, CancellationToken cancellationToken = default);

        Task<int> CountByStatusAsync(QuoteRequestStatus status, CancellationToken cancellationToken = default);

        Task<int> CountCreatedSinceAsync(DateTime sinceUtc, CancellationToken cancellationToken = default);

        /// <summary>Requests from this phone number that the garage hasn't closed yet.</summary>
        /// <param name="phone">In the stored format (<see cref="Domain.Common.PhoneNumberFormat.Normalize"/>).</param>
        Task<int> CountOpenForPhoneAsync(string phone, CancellationToken cancellationToken = default);

        void Add(QuoteRequest quoteRequest);
    }
}
