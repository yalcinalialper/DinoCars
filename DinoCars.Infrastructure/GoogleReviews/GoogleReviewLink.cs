using DinoCars.AppLogic.Reviews;
using Microsoft.Extensions.Options;

namespace DinoCars.Infrastructure.GoogleReviews
{
    /// <summary>Needs only the place ID, not the API key: asking for reviews works without the live reviews.</summary>
    internal sealed class GoogleReviewLink(IOptions<GooglePlacesOptions> options) : IGoogleReviewLink
    {
        public string? WriteReviewUrl { get; } =
            options.Value.IsPlaceConfigured ? GoogleUrls.WriteReview(options.Value.PlaceId!.Trim()) : null;
    }
}
