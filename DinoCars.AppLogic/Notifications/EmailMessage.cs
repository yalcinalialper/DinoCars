namespace DinoCars.AppLogic.Notifications
{
    /// <summary>A plain-text e-mail. Plain text on purpose: nothing a customer typed can turn into HTML.</summary>
    public sealed record EmailMessage(string To, string Subject, string TextBody);
}
