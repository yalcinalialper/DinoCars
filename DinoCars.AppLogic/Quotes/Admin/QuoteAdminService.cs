using DinoCars.AppLogic.Availability;
using DinoCars.Domain.Common;
using DinoCars.Domain.Exceptions;
using DinoCars.Domain.Quotes;
using Microsoft.Extensions.Options;

namespace DinoCars.AppLogic.Quotes.Admin
{
    internal sealed class QuoteAdminService(
        IQuoteRequestRepository quoteRequests,
        IUnitOfWork unitOfWork,
        IClock clock,
        IOptions<WorkshopOptions> options) : IQuoteAdminService
    {
        private readonly TimeZoneInfo _timeZone = TimeZoneInfo.FindSystemTimeZoneById(options.Value.TimeZoneId);

        public async Task<IReadOnlyList<QuoteRequestOverview>> GetByStatusAsync(QuoteRequestStatus status, CancellationToken cancellationToken = default)
        {
            var requests = await quoteRequests.GetByStatusAsync(status, cancellationToken);
            return requests.Select(ToOverview).ToList();
        }

        public Task<int> CountNewAsync(CancellationToken cancellationToken = default) =>
            quoteRequests.CountByStatusAsync(QuoteRequestStatus.New, cancellationToken);

        public Task MarkQuoteSentAsync(Guid quoteRequestId, CancellationToken cancellationToken = default) =>
            ChangeAsync(quoteRequestId, (request, now) => request.MarkQuoteSent(now), cancellationToken);

        public Task CloseAsync(Guid quoteRequestId, CancellationToken cancellationToken = default) =>
            ChangeAsync(quoteRequestId, (request, now) => request.Close(now), cancellationToken);

        public Task ReopenAsync(Guid quoteRequestId, CancellationToken cancellationToken = default) =>
            ChangeAsync(quoteRequestId, (request, now) => request.Reopen(now), cancellationToken);

        public Task SaveStaffNoteAsync(Guid quoteRequestId, string? note, CancellationToken cancellationToken = default) =>
            ChangeAsync(quoteRequestId, (request, now) => request.UpdateStaffNote(note, now), cancellationToken);

        private async Task ChangeAsync(Guid quoteRequestId, Action<QuoteRequest, DateTime> change, CancellationToken cancellationToken)
        {
            var request = await quoteRequests.GetByIdAsync(quoteRequestId, cancellationToken)
                ?? throw new DomainException("Deze offerteaanvraag bestaat niet meer.");

            change(request, clock.UtcNow); // the domain decides whether this is allowed
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        private QuoteRequestOverview ToOverview(QuoteRequest request) => new(
            request.Id,
            request.Status,
            TimeZoneInfo.ConvertTimeFromUtc(request.CreatedAtUtc, _timeZone),
            request.CustomerName,
            request.FirstName,
            request.Phone,
            request.Email,
            $"{request.Make} {request.Model}",
            request.Year,
            LicensePlateFormat.Display(request.LicensePlate),
            request.Vin,
            request.Mileage,
            request.Description,
            request.StaffNote,
            request.Language);
    }
}
