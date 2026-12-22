namespace DinoCars.AppLogic.Notifications
{
    /// <summary>
    /// Keeps the customer informed about their appointment by e-mail. Only customers who gave an e-mail
    /// address get one; "Reply" goes to the garage.
    /// </summary>
    public interface ICustomerNotifier
    {
        /// <summary>Right after an online booking: we have it, confirmation follows.</summary>
        void BookingReceived(BookingEmailDetails booking);

        /// <summary>The garage approved the request, or entered the appointment itself.</summary>
        void BookingConfirmed(BookingEmailDetails booking);

        /// <summary>The garage declined the request.</summary>
        void BookingDeclined(BookingEmailDetails booking);

        /// <summary>The garage cancelled an appointment.</summary>
        void BookingCancelled(BookingEmailDetails booking);

        /// <summary>The job is done: thanks, and would you leave a Google review?</summary>
        void VisitCompleted(BookingEmailDetails booking);
    }
}
