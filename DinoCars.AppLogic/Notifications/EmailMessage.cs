namespace DinoCars.AppLogic.Notifications
{
    /// <summary>A plain-text e-mail. Plain text on purpose: nothing a customer typed can turn into HTML.</summary>
    /// <param name="ReplyTo">
    /// Where "Reply" goes. The sender address (website@…) has no mailbox, so a reply must go to a real person:
    /// the customer for the garage's notifications, the garage for the customer's confirmations.
    /// </param>
    public sealed record EmailMessage(string To, string Subject, string TextBody, string? ReplyTo = null);
}
