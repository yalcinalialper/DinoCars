namespace DinoCars.Infrastructure.GoogleReviews
{
    /// <summary>
    /// Builds and checks the Google links the page shows. Links that come back from the API are still
    /// checked before they end up in an href or src: only absolute https URLs are kept (no javascript: links).
    /// </summary>
    internal static class GoogleUrls
    {
        /// <summary>Google serves profile photos from lh3/lh4/… .googleusercontent.com.</summary>
        private const string AvatarHostSuffix = ".googleusercontent.com";

        public static string Reviews(string placeId) =>
            $"https://www.google.com/maps/place/?q=place_id:{Uri.EscapeDataString(placeId)}";

        public static string WriteReview(string placeId) =>
            $"https://search.google.com/local/writereview?placeid={Uri.EscapeDataString(placeId)}";

        /// <summary>The URL when it's an absolute https URL, otherwise null.</summary>
        public static string? HttpsOrNull(string? url) =>
            TryParseHttps(url, out var uri) ? uri.AbsoluteUri : null;

        /// <summary>True for an https URL of a Google profile photo.</summary>
        public static bool IsAvatar(string? url, out Uri uri) =>
            TryParseHttps(url, out uri)
            && uri.IsDefaultPort
            && uri.Host.EndsWith(AvatarHostSuffix, StringComparison.OrdinalIgnoreCase);

        private static bool TryParseHttps(string? url, out Uri uri)
        {
            if (Uri.TryCreate(url, UriKind.Absolute, out var parsed) && parsed.Scheme == Uri.UriSchemeHttps)
            {
                uri = parsed;
                return true;
            }

            uri = null!;
            return false;
        }
    }
}
