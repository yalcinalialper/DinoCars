namespace DinoCars.Web.Components.Pages.Admin
{
    public enum ReservationAction
    {
        Approve,
        Reject,
        Cancel,
        Complete,

        /// <summary>Done, but without the thank-you e-mail (no-show, or a customer who doesn't want it).</summary>
        CompleteWithoutEmail
    }
}
