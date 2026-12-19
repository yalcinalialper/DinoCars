namespace DinoCars.Domain.Quotes
{
    public enum QuoteRequestStatus
    {
        /// <summary>Just came in; the garage still has to make a quote.</summary>
        New = 0,

        /// <summary>The garage sent the customer a price.</summary>
        QuoteSent = 1,

        /// <summary>Done: the customer accepted or declined, or the request needs no follow-up.</summary>
        Closed = 2
    }
}
