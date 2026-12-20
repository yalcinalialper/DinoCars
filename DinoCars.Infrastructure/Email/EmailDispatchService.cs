using DinoCars.AppLogic.Notifications;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace DinoCars.Infrastructure.Email
{
    /// <summary>
    /// Sends queued e-mails one by one in the background. A temporary problem at the mail provider is
    /// retried a few times, with growing pauses, before the e-mail is given up and logged as an error.
    /// </summary>
    internal sealed class EmailDispatchService(
        ChannelEmailOutbox outbox,
        IEmailTransport transport,
        ILogger<EmailDispatchService> logger) : BackgroundService
    {
        private static readonly TimeSpan[] RetryDelays =
            [TimeSpan.FromSeconds(10), TimeSpan.FromMinutes(1), TimeSpan.FromMinutes(5)];

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                await foreach (var message in outbox.Reader.ReadAllAsync(stoppingToken))
                    await SendWithRetriesAsync(message, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                // The app is shutting down.
            }
        }

        private async Task SendWithRetriesAsync(EmailMessage message, CancellationToken stoppingToken)
        {
            for (var attempt = 0; ; attempt++)
            {
                try
                {
                    await transport.SendAsync(message, stoppingToken);
                    return;
                }
                catch (Exception ex) when (ex is not OperationCanceledException || !stoppingToken.IsCancellationRequested)
                {
                    if (attempt >= RetryDelays.Length)
                    {
                        logger.LogError(ex, "Giving up on e-mail '{Subject}' after {Attempts} attempts.", message.Subject, attempt + 1);
                        return;
                    }

                    logger.LogWarning(ex, "Sending e-mail '{Subject}' failed; retrying in {Delay}.", message.Subject, RetryDelays[attempt]);
                    await Task.Delay(RetryDelays[attempt], stoppingToken);
                }
            }
        }
    }
}
