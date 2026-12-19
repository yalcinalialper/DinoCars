using DinoCars.Domain.Quotes;

namespace DinoCars.AppLogic.Notifications
{
    /// <summary>Lets the garage know that a customer is waiting for an answer.</summary>
    public interface IStaffNotifier
    {
        void NewOnlineBooking(string customerName, DateTime startUtc, IEnumerable<string> serviceNames);

        void NewQuoteRequest(QuoteRequest quoteRequest);
    }
}
