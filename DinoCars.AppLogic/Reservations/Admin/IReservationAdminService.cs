using System;
using System.Collections.Generic;
using System.Text;

namespace DinoCars.AppLogic.Reservations.Admin
{
    public interface IReservationAdminService
    {
        Task<IReadOnlyList<ReservationOverview>> GetPendingAsync(CancellationToken cancellationToken = default);
        Task<IReadOnlyList<ReservationOverview>> GetForDayAsync(DateOnly localDate, CancellationToken cancellationToken = default);

        Task ApproveAsync(Guid reservationId, CancellationToken cancellationToken = default);
        Task RejectAsync(Guid reservationId, CancellationToken cancellationToken = default);
        Task CancelAsync(Guid reservationId, CancellationToken cancellationToken = default);

        /// <summary>
        /// The job is done. The customer gets a thank-you e-mail that asks for a Google review, if they gave an
        /// e-mail address and were never asked before.
        /// </summary>
        /// <param name="thankCustomer">False: no e-mail (the customer doesn't want one, or never showed up).</param>
        Task CompleteAsync(Guid reservationId, bool thankCustomer = true, CancellationToken cancellationToken = default);
    }
}
