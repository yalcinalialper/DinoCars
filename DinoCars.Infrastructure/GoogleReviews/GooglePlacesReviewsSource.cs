using System.Net.Http.Json;
using System.Text.Json;
using DinoCars.AppLogic.Reviews;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DinoCars.Infrastructure.GoogleReviews
{
    /// <summary>
    /// Asks Google's Places API (New) for the garage's rating and reviews (GET /v1/places/{placeId}).
    /// Nothing is cached or stored, as Google's terms require; the daily budget keeps the cost in check.
    /// </summary>
    internal sealed class GooglePlacesReviewsSource(
        IHttpClientFactory httpClientFactory,
        DailyRequestBudget budget,
        IOptions<GooglePlacesOptions> options,
        ILogger<GooglePlacesReviewsSource> logger) : IGoogleReviewsSource
    {
        public const string HttpClientName = "GooglePlaces";

        // Only these fields are returned and billed. Together they count as one
        // "Place Details Enterprise + Atmosphere" request (the reviews field decides the price).
        private const string FieldMask = "rating,userRatingCount,reviews,googleMapsLinks";

        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

        public async Task<GooglePlaceReviews?> GetAsync(string language, CancellationToken cancellationToken)
        {
            var settings = options.Value;
            if (!settings.IsPlaceConfigured)
                return null;

            var placeId = settings.PlaceId!.Trim();
            var linksOnly = GooglePlaceReviews.LinksOnly(GoogleUrls.Reviews(placeId), GoogleUrls.WriteReview(placeId));

            if (!settings.IsApiConfigured || !budget.TryConsume())
                return linksOnly;

            try
            {
                var details = await FetchAsync(placeId, language, settings, cancellationToken);
                return details is null ? linksOnly : PlaceReviewsMapper.Map(details, linksOnly);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw; // the visitor left; nothing to show
            }
            catch (Exception exception) when (exception is HttpRequestException or JsonException or TaskCanceledException)
            {
                // Google down, slow (timeout) or the key refused: the page still works, with links only.
                logger.LogWarning(exception, "Google reviews unavailable; the home page shows only the links to Google.");
                return linksOnly;
            }
        }

        private async Task<PlaceDetailsResponse?> FetchAsync(string placeId, string language, GooglePlacesOptions settings, CancellationToken cancellationToken)
        {
            var path = $"places/{Uri.EscapeDataString(placeId)}" +
                       $"?languageCode={Uri.EscapeDataString(language)}" +
                       $"&regionCode={Uri.EscapeDataString(settings.RegionCode)}";

            using var request = new HttpRequestMessage(HttpMethod.Get, path);

            // The key goes in a header, not in the URL: URLs end up in logs, headers don't.
            request.Headers.Add("X-Goog-Api-Key", settings.ApiKey);
            request.Headers.Add("X-Goog-FieldMask", FieldMask);

            var client = httpClientFactory.CreateClient(HttpClientName);
            using var response = await client.SendAsync(request, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync(cancellationToken);
                throw new HttpRequestException(
                    $"Google Places answered {(int)response.StatusCode}: {Truncate(error, 300)}", null, response.StatusCode);
            }

            return await response.Content.ReadFromJsonAsync<PlaceDetailsResponse>(JsonOptions, cancellationToken);
        }

        private static string Truncate(string text, int maxLength) =>
            text.Length <= maxLength ? text : text[..maxLength];
    }
}
