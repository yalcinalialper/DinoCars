using DinoCars.AppLogic.Reviews;

namespace DinoCars.Web.Endpoints
{
    /// <summary>"/review" forwards to Google's "write a review" window. Used in e-mails and on the printed QR card.</summary>
    public static class ReviewLinkEndpoints
    {
        public static IEndpointRouteBuilder MapReviewLinkEndpoints(this IEndpointRouteBuilder endpoints)
        {
            endpoints.MapGet($"/{IGoogleReviewLink.SitePath}", (IGoogleReviewLink link) =>
                link.WriteReviewUrl is { } url ? Results.Redirect(url) : Results.NotFound());

            return endpoints;
        }
    }
}
