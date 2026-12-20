namespace DinoCars.Infrastructure.GoogleReviews
{
    /// <summary>Settings for the Google reviews on the home page (Places API (New), Place Details).</summary>
    public sealed class GooglePlacesOptions
    {
        public const string SectionName = "GooglePlaces";

        /// <summary>
        /// Secret: never in appsettings. Locally in user secrets, in Azure as the app setting
        /// GooglePlaces__ApiKey. Empty = no live reviews, the page only links to Google.
        /// </summary>
        public string? ApiKey { get; set; }

        /// <summary>The garage's Google place ID (not secret; Google allows storing it). Empty = no reviews section.</summary>
        public string? PlaceId { get; set; }

        /// <summary>Language of the review texts and dates; Google translates reviews written in other languages.</summary>
        public string LanguageCode { get; set; } = "nl";

        public string RegionCode { get; set; } = "BE";

        /// <summary>
        /// Every home page view costs one request (caching isn't allowed). Google gives 1,000 free requests
        /// a month for the reviews field: 30 a day stays under that. Above the limit the page only shows links.
        /// </summary>
        public int MaxRequestsPerDay { get; set; } = 30;

        public bool IsPlaceConfigured => !string.IsNullOrWhiteSpace(PlaceId);

        public bool IsApiConfigured => IsPlaceConfigured && !string.IsNullOrWhiteSpace(ApiKey);
    }
}
