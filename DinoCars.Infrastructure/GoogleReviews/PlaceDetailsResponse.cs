namespace DinoCars.Infrastructure.GoogleReviews
{
    // The part of the Place Details (New) response this site asks for (see the field mask in
    // GooglePlacesReviewsSource). Names match Google's JSON (camelCase, read case-insensitively).

    internal sealed record PlaceDetailsResponse(
        double? Rating,
        int? UserRatingCount,
        IReadOnlyList<PlaceReview>? Reviews,
        PlaceMapsLinks? GoogleMapsLinks);

    internal sealed record PlaceReview(
        string? RelativePublishTimeDescription,
        LocalizedText? Text,
        LocalizedText? OriginalText,
        double? Rating,
        AuthorAttribution? AuthorAttribution,
        string? FlagContentUri,
        string? GoogleMapsUri);

    internal sealed record LocalizedText(string? Text, string? LanguageCode);

    internal sealed record AuthorAttribution(string? DisplayName, string? Uri, string? PhotoUri);

    internal sealed record PlaceMapsLinks(string? ReviewsUri, string? WriteAReviewUri);
}
