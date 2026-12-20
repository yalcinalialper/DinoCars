using DinoCars.AppLogic.Reviews;

namespace DinoCars.Infrastructure.GoogleReviews
{
    /// <summary>Turns Google's Place Details response into what the page shows.</summary>
    internal static class PlaceReviewsMapper
    {
        private const string UnknownAuthor = "Google-gebruiker";

        public static GooglePlaceReviews Map(PlaceDetailsResponse details, GooglePlaceReviews linksOnly)
        {
            var rating = details.Rating is >= 1 and <= 5 ? details.Rating : null;
            var ratingCount = Math.Max(0, details.UserRatingCount ?? 0);

            // Reviews without text (only stars) are skipped; the rest keep Google's order. The page says so.
            var reviews = (details.Reviews ?? [])
                .Select(MapReview)
                .OfType<GoogleReview>()
                .ToList();

            return new GooglePlaceReviews(
                rating,
                ratingCount,
                reviews,
                GoogleUrls.HttpsOrNull(details.GoogleMapsLinks?.ReviewsUri) ?? linksOnly.ReviewsUrl,
                GoogleUrls.HttpsOrNull(details.GoogleMapsLinks?.WriteAReviewUri) ?? linksOnly.WriteReviewUrl);
        }

        private static GoogleReview? MapReview(PlaceReview review)
        {
            var shown = HasText(review.Text) ? review.Text : review.OriginalText;
            var text = shown?.Text?.Trim();

            if (string.IsNullOrEmpty(text) || review.Rating is not { } stars)
                return null;

            var author = review.AuthorAttribution;
            var authorName = author?.DisplayName?.Trim();

            return new GoogleReview(
                AuthorName: string.IsNullOrEmpty(authorName) ? UnknownAuthor : authorName,
                AuthorProfileUrl: GoogleUrls.HttpsOrNull(author?.Uri),
                AuthorPhotoUrl: GoogleUrls.IsAvatar(author?.PhotoUri, out var photo) ? photo.AbsoluteUri : null,
                Rating: (int)Math.Clamp(Math.Round(stars), 1, 5),
                Text: text,
                PublishedAgo: review.RelativePublishTimeDescription?.Trim() ?? string.Empty,
                IsTranslated: IsTranslation(shown, review.OriginalText),
                ReviewUrl: GoogleUrls.HttpsOrNull(review.GoogleMapsUri),
                ReportUrl: GoogleUrls.HttpsOrNull(review.FlagContentUri));
        }

        private static bool HasText(LocalizedText? text) => !string.IsNullOrWhiteSpace(text?.Text);

        /// <summary>True when the shown text is in another language than the original ("nl" vs "en").</summary>
        private static bool IsTranslation(LocalizedText? shown, LocalizedText? original)
        {
            var shownLanguage = PrimaryLanguage(shown?.LanguageCode);
            var originalLanguage = PrimaryLanguage(original?.LanguageCode);

            return shownLanguage is not null
                && originalLanguage is not null
                && !string.Equals(shownLanguage, originalLanguage, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>"nl-BE" → "nl".</summary>
        private static string? PrimaryLanguage(string? languageCode) =>
            string.IsNullOrWhiteSpace(languageCode) ? null : languageCode.Split('-')[0];
    }
}
