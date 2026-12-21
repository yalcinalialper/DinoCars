namespace DinoCars.AppLogic.Notifications
{
    /// <summary>A plain-text e-mail. Plain text on purpose: nothing a customer typed can turn into HTML.</summary>
    /// <param name="ReplyTo">
    /// Where "Reply" goes. The sender address (website@…) has no mailbox, so a reply must go to a real person:
    /// the customer for the garage's notifications, the garage for the customer's confirmations.
    /// </param>
    public sealed record EmailMessage(string To, string Subject, string TextBody, string? ReplyTo = null)
    {
        /// <summary>
        /// For right-to-left languages (Arabic): the transport adds an HTML version of the same text that mail apps
        /// show right-aligned. The text is HTML-encoded there, so it's still only text.
        /// </summary>
        public bool RightToLeft { get; init; }
    }
}
