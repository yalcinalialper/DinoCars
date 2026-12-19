using DinoCars.AppLogic.Notifications;

namespace DinoCars.Infrastructure.Email
{
    /// <summary>Actually delivers one e-mail (Brevo in production, the log locally).</summary>
    internal interface IEmailTransport
    {
        Task SendAsync(EmailMessage message, CancellationToken cancellationToken);
    }
}
