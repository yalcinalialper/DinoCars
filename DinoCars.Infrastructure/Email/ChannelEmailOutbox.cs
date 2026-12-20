using System.Threading.Channels;
using DinoCars.AppLogic.Notifications;
using Microsoft.Extensions.Logging;

namespace DinoCars.Infrastructure.Email
{
    /// <summary>
    /// An in-memory queue between the request (which only queues) and <see cref="EmailDispatchService"/>
    /// (which sends). Bounded, so a flood of spam can never use up the server's memory.
    /// </summary>
    internal sealed class ChannelEmailOutbox(ILogger<ChannelEmailOutbox> logger) : IEmailOutbox
    {
        private const int Capacity = 100;

        private readonly Channel<EmailMessage> _channel = Channel.CreateBounded<EmailMessage>(
            new BoundedChannelOptions(Capacity) { FullMode = BoundedChannelFullMode.DropWrite, SingleReader = true });

        public ChannelReader<EmailMessage> Reader => _channel.Reader;

        public void Queue(EmailMessage message)
        {
            ArgumentNullException.ThrowIfNull(message);

            if (!_channel.Writer.TryWrite(message))
                logger.LogWarning("E-mail queue is full; dropped e-mail '{Subject}'.", message.Subject);
        }
    }
}
