using DinoCars.Domain.Quotes;

namespace DinoCars.Web.Components.Pages.Admin.Quotes
{
    public enum QuoteAction
    {
        MarkQuoteSent,
        Close,
        Reopen
    }

    /// <summary>Which buttons a quote request gets, and the Dutch texts for statuses and buttons.</summary>
    public static class QuoteActions
    {
        public static IReadOnlyList<QuoteAction> AvailableFor(QuoteRequestStatus status) => status switch
        {
            QuoteRequestStatus.New => [QuoteAction.MarkQuoteSent, QuoteAction.Close],
            QuoteRequestStatus.QuoteSent => [QuoteAction.Close],
            QuoteRequestStatus.Closed => [QuoteAction.Reopen],
            _ => []
        };

        public static string Label(QuoteAction action) => action switch
        {
            QuoteAction.MarkQuoteSent => "Offerte verstuurd",
            QuoteAction.Close => "Afsluiten",
            QuoteAction.Reopen => "Heropenen",
            _ => throw new ArgumentOutOfRangeException(nameof(action))
        };

        /// <summary>The main next step gets the yellow button.</summary>
        public static bool IsPrimary(QuoteAction action) => action == QuoteAction.MarkQuoteSent;

        public static string StatusLabel(QuoteRequestStatus status) => status switch
        {
            QuoteRequestStatus.New => "Nieuw",
            QuoteRequestStatus.QuoteSent => "Offerte verstuurd",
            QuoteRequestStatus.Closed => "Afgesloten",
            _ => status.ToString()
        };
    }
}
