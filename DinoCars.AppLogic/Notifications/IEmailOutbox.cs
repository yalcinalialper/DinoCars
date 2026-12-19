namespace DinoCars.AppLogic.Notifications
{
    /// <summary>
    /// Hands e-mails over for sending in the background. Returns immediately: a booking or quote request
    /// never waits for the mail provider, and never fails because e-mail is down.
    /// </summary>
    public interface IEmailOutbox
    {
        void Queue(EmailMessage message);
    }
}
