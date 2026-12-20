using DinoCars.AppLogic.Notifications;
using Microsoft.Extensions.Logging;

namespace DinoCars.Infrastructure.Email
{
    /// <summary>
    /// Used when no Brevo key is configured (on your own computer): nothing is sent, the log shows that an
    /// e-mail would have gone out. Only recipient and subject: the body may contain a customer's name.
    /// </summary>
    internal sealed class LoggingEmailTransport(ILogger<LoggingEmailTransport> logger) : IEmailTransport
    {
        public Task SendAsync(EmailMessage message, CancellationToken cancellationToken)
        {
            logger.LogInformation("E-mail not sent (no Brevo key configured) to {To}: {Subject}", message.To, message.Subject);
            return Task.CompletedTask;
        }
    }
}
