using DinoCars.AppLogic.Notifications;
using DinoCars.Domain.Exceptions;
using DinoCars.Domain.Quotes;
using Microsoft.Extensions.Options;

namespace DinoCars.AppLogic.Quotes
{
    internal sealed class QuoteRequestService(
        IQuoteRequestRepository quoteRequests,
        IUnitOfWork unitOfWork,
        IClock clock,
        IStaffNotifier staffNotifier,
        IOptions<QuoteProtectionOptions> protectionOptions) : IQuoteRequestService
    {
        private readonly QuoteProtectionOptions _protection = protectionOptions.Value;

        public async Task SubmitAsync(QuoteRequestDetails details, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(details);

            var now = clock.UtcNow;

            // Validate first, so a visitor with a typo gets that message rather than a limit message.
            var quoteRequest = QuoteRequest.Create(details, now);

            await EnsureWithinLimitsAsync(quoteRequest.Phone, now, cancellationToken);

            quoteRequests.Add(quoteRequest);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            staffNotifier.NewQuoteRequest(quoteRequest);
        }

        private async Task EnsureWithinLimitsAsync(string phone, DateTime nowUtc, CancellationToken cancellationToken)
        {
            var lastHour = await quoteRequests.CountCreatedSinceAsync(nowUtc.AddHours(-1), cancellationToken);

            if (lastHour >= _protection.MaxRequestsPerHour)
                throw new DomainException("Er komen momenteel erg veel aanvragen binnen. Probeer het later opnieuw of bel ons even.");

            var openForPhone = await quoteRequests.CountOpenForPhoneAsync(phone, cancellationToken);

            if (openForPhone >= _protection.MaxOpenRequestsPerPhone)
                throw new DomainException("U heeft al meerdere openstaande offerteaanvragen. We nemen zo snel mogelijk contact met u op.");
        }
    }
}
