using DinoCars.Domain.Quotes;

namespace DinoCars.AppLogic.Notifications
{
    /// <summary>Lets the garage know that a customer is waiting for an answer.</summary>
    public interface IStaffNotifier
    {
        /// <param name="customerEmail">Optional; when given, "Reply" in the garage's mail app goes straight to the customer.</param>
        /// <param name="language">The language the customer used on the website (nl, en, fr, ar).</param>
        void NewOnlineBooking(string customerName, string? customerEmail, string language, DateTime startUtc, IEnumerable<string> serviceNames);

        void NewQuoteRequest(QuoteRequest quoteRequest);
    }
}
