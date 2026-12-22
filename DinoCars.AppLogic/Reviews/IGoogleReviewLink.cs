namespace DinoCars.AppLogic.Reviews
{
    /// <summary>Where customers write a Google review. Google only accepts reviews on its own pages, so we link to it.</summary>
    public interface IGoogleReviewLink
    {
        /// <summary>
        /// Our own short address (https://…/review) that forwards to Google. E-mails and the printed QR code
        /// use it, so they keep working if Google's link ever changes.
        /// </summary>
        const string SitePath = "review";

        /// <summary>Opens Google's "write a review" window; null when the garage's Google place isn't configured.</summary>
        string? WriteReviewUrl { get; }
    }
}
