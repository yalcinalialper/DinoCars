using DinoCars.AppLogic.Reviews;
using DinoCars.Web.Reviews;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace DinoCars.Web.Endpoints
{
    /// <summary>
    /// Serves the reviewers' Google profile photos from this site. Visitors' browsers never contact Google
    /// (their IP address stays with us) and the Content Security Policy can keep images to 'self'.
    /// The photo is downloaded per request and not stored, as Google's terms require.
    /// </summary>
    public static class ReviewAvatarEndpoints
    {
        public static IEndpointRouteBuilder MapReviewAvatarEndpoints(this IEndpointRouteBuilder endpoints)
        {
            endpoints.MapGet(ReviewAvatarLinks.Path, GetAvatarAsync);
            return endpoints;
        }

        private static async Task<IResult> GetAvatarAsync(
            [FromQuery(Name = ReviewAvatarLinks.TokenParameter)] string? token,
            ReviewAvatarLinks links,
            IGoogleAvatarSource avatars,
            HttpContext context,
            CancellationToken cancellationToken)
        {
            // An image request gets a plain 404, not the HTML "page not found" page.
            if (context.Features.Get<IStatusCodePagesFeature>() is { } statusCodePages)
                statusCodePages.Enabled = false;

            if (!links.TryReadPhotoUrl(token, out var photoUrl))
                return Results.NotFound();

            var avatar = await avatars.GetAsync(photoUrl, cancellationToken);
            if (avatar is null)
                return Results.NotFound();

            // Only the visitor's own browser may keep it for a while; no shared caches.
            context.Response.Headers.CacheControl = "private, max-age=3600";
            return Results.File(avatar.Content, avatar.ContentType);
        }
    }
}
