namespace DinoCars.AppLogic.Reviews
{
    /// <summary>
    /// The garage's Google rating and the reviews Google picks as most relevant (at most five).
    /// Fetched fresh for every page view: Google's terms don't allow storing or caching this content.
    /// </summary>
    /// <param name="Rating">Average rating (1–5), or null when there's no live data (see <see cref="HasLiveData"/>).</param>
    /// <param name="RatingCount">Total number of Google ratings.</param>
    /// <param name="Reviews">Reviews with text, in Google's order (most relevant first).</param>
    /// <param name="ReviewsUrl">Opens all reviews of the garage on Google Maps.</param>
    /// <param name="WriteReviewUrl">Opens the "write a review" dialog on Google.</param>
    public sealed record GooglePlaceReviews(
        double? Rating,
        int RatingCount,
        IReadOnlyList<GoogleReview> Reviews,
        string ReviewsUrl,
        string WriteReviewUrl)
    {
        /// <summary>
        /// False when Google couldn't be asked (no API key, daily budget used up, Google unreachable):
        /// the page then only shows the links to Google, never an old or made-up rating.
        /// </summary>
        public bool HasLiveData => Rating is not null && RatingCount > 0;

        /// <summary>Only the links: what the page shows when there's no live data.</summary>
        public static GooglePlaceReviews LinksOnly(string reviewsUrl, string writeReviewUrl) =>
            new(null, 0, [], reviewsUrl, writeReviewUrl);
    }

    /// <summary>
    /// One Google review. Google requires showing the author (photo, name and profile link) and a link to
    /// the review itself on Google Maps; every URL here is an absolute https URL or null.
    /// </summary>
    /// <param name="AuthorPhotoUrl">Profile photo on Google's servers; the site serves it through its own proxy.</param>
    /// <param name="Rating">Stars, 1–5.</param>
    /// <param name="Text">The review, translated by Google when it was written in another language than the visitor's.</param>
    /// <param name="PublishedAgo">Google's own relative date, e.g. "2 maanden geleden".</param>
    /// <param name="IsTranslated">True when <paramref name="Text"/> is Google's translation.</param>
    /// <param name="ReviewUrl">The review on Google Maps.</param>
    /// <param name="ReportUrl">Where anyone can report the review to Google.</param>
    public sealed record GoogleReview(
        string AuthorName,
        string? AuthorProfileUrl,
        string? AuthorPhotoUrl,
        int Rating,
        string Text,
        string PublishedAgo,
        bool IsTranslated,
        string? ReviewUrl,
        string? ReportUrl);
}
