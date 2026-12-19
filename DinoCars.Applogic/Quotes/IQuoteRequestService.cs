using DinoCars.Domain.Quotes;

namespace DinoCars.AppLogic.Quotes
{
    /// <summary>The public side: a visitor asks for a quote.</summary>
    public interface IQuoteRequestService
    {
        /// <exception cref="Domain.Exceptions.DomainException">Invalid input or too many requests (Dutch message).</exception>
        Task SubmitAsync(QuoteRequestDetails details, CancellationToken cancellationToken = default);
    }
}
