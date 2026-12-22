using DinoCars.AppLogic.Availability;
using DinoCars.AppLogic.Notifications;
using DinoCars.AppLogic.Reviews;
using DinoCars.Domain;
using DinoCars.Domain.Common;
using DinoCars.Domain.Enums;
using DinoCars.Domain.Exceptions;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace DinoCars.AppLogic.Reservations.Admin
{
    internal sealed class ReservationAdminService(
        IReservationRepository reservations,
        IUnitOfWork unitOfWork,
        IClock clock,
        ICustomerNotifier customerNotifier,
        IGoogleReviewLink reviewLink,
        IOptions<WorkshopOptions> options) : IReservationAdminService
    {
        private readonly TimeZoneInfo _timeZone = TimeZoneInfo.FindSystemTimeZoneById(options.Value.TimeZoneId);

        public async Task<IReadOnlyList<ReservationOverview>> GetPendingAsync(CancellationToken cancellationToken = default)
        {
            var pending = await reservations.GetByStatusAsync(ReservationStatus.Requested, clock.UtcNow, cancellationToken);
            return pending.Select(ToOverview).ToList();
        }

        public async Task<IReadOnlyList<ReservationOverview>> GetForDayAsync(DateOnly localDate, CancellationToken cancellationToken = default)
        {
            var fromUtc = ToUtc(localDate);
            var toUtc = ToUtc(localDate.AddDays(1));

            var dayReservations = await reservations.GetInRangeAsync(fromUtc, toUtc, cancellationToken);
            return dayReservations.Select(ToOverview).ToList();
        }

        public Task ApproveAsync(Guid reservationId, CancellationToken cancellationToken = default) =>
            ChangeStatusAsync(reservationId, r => r.Approve(), customerNotifier.BookingConfirmed, cancellationToken);

        public Task RejectAsync(Guid reservationId, CancellationToken cancellationToken = default) =>
            ChangeStatusAsync(reservationId, r => r.Reject(), customerNotifier.BookingDeclined, cancellationToken);

        public Task CancelAsync(Guid reservationId, CancellationToken cancellationToken = default) =>
            ChangeStatusAsync(reservationId, r => r.Cancel(), customerNotifier.BookingCancelled, cancellationToken);

        public async Task CompleteAsync(Guid reservationId, bool thankCustomer = true, CancellationToken cancellationToken = default)
        {
            var reservation = await FindAsync(reservationId, cancellationToken);
            reservation.Complete();

            // Everyone is asked, not only the happy customers: Google forbids picking and choosing.
            var askForReview = thankCustomer && await ShouldAskForReviewAsync(reservation, cancellationToken);
            if (askForReview)
                reservation.MarkReviewRequested(clock.UtcNow);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            if (askForReview)
                customerNotifier.VisitCompleted(BookingEmailDetails.From(reservation));
        }

        /// <summary>Once per customer: Google accepts one review per person, so asking again is only annoying.</summary>
        private async Task<bool> ShouldAskForReviewAsync(Reservation reservation, CancellationToken cancellationToken) =>
            CanAskForReview(reservation)
            && !await reservations.WasReviewRequestedAsync(reservation.Vehicle.Customer.Email!, cancellationToken);

        private bool CanAskForReview(Reservation reservation) =>
            reviewLink.WriteReviewUrl is not null && !string.IsNullOrWhiteSpace(reservation.Vehicle.Customer.Email);

        private async Task ChangeStatusAsync(
            Guid reservationId,
            Action<Reservation> change,
            Action<BookingEmailDetails> notifyCustomer,
            CancellationToken cancellationToken)
        {
            var reservation = await FindAsync(reservationId, cancellationToken);

            change(reservation);   // the domain decides whether this transition is allowed
            await unitOfWork.SaveChangesAsync(cancellationToken);

            // Only once the change is saved: the customer hears about it (if they gave an e-mail address).
            notifyCustomer(BookingEmailDetails.From(reservation));
        }

        private async Task<Reservation> FindAsync(Guid reservationId, CancellationToken cancellationToken) =>
            await reservations.GetByIdAsync(reservationId, cancellationToken)
                ?? throw new DomainException("Reservatie niet gevonden.");

        private ReservationOverview ToOverview(Reservation r)
        {
            var customer = r.Vehicle.Customer;

            return new ReservationOverview(
                r.Id,
                TimeZoneInfo.ConvertTimeFromUtc(r.StartUtc, _timeZone),
                TimeZoneInfo.ConvertTimeFromUtc(r.EndUtc, _timeZone),
                r.Status,
                r.Source,
                $"{customer.FirstName} {customer.LastName}",
                customer.MobilePhoneNumber,
                customer.Email,
                $"{r.Vehicle.Make} {r.Vehicle.Model}",
                LicensePlateFormat.Display(r.Vehicle.LicensePlate),
                r.Mileage,
                r.Services.Select(s => s.ServiceType.Name).ToList(),
                r.CustomerNotes,
                r.AccessToken,
                r.Language,
                CanAskForReview(r),
                r.ReviewRequestedAtUtc is not null);
        }

        private DateTime ToUtc(DateOnly localDate) =>
            TimeZoneInfo.ConvertTimeToUtc(localDate.ToDateTime(TimeOnly.MinValue), _timeZone);
    }
}
