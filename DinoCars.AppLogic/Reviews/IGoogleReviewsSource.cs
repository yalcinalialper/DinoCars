namespace DinoCars.AppLogic.Reviews
{
    /// <summary>The garage's reviews on Google.</summary>
    public interface IGoogleReviewsSource
    {
        /// <summary>
        /// The current rating and reviews. When Google can't be asked, the result only holds the links
        /// (<see cref="GooglePlaceReviews.HasLiveData"/> is false); null means the garage's Google place
        /// isn't configured, so the page leaves the reviews out completely. Never throws for Google errors.
        /// </summary>
        Task<GooglePlaceReviews?> GetAsync(CancellationToken cancellationToken);
    }
}
