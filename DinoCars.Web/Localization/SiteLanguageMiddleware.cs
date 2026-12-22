using DinoCars.Domain.Common;

namespace DinoCars.Web.Localization
{
    /// <summary>
    /// Serves the public website in several languages from one set of pages.
    /// "/en/afspraak" is handled as "/afspraak" with PathBase "/en", so every relative link, the Blazor
    /// connection ("/en/_blazor") and form posts stay in the same language automatically.
    /// The back office only exists in Dutch: "/en/beheer" redirects to "/beheer".
    /// </summary>
    public sealed class SiteLanguageMiddleware(RequestDelegate next)
    {
        private static readonly string[] DutchOnlySections = ["/beheer", "/Account"];

        public Task InvokeAsync(HttpContext context)
        {
            var request = context.Request;

            foreach (var language in SiteLanguages.Prefixed)
            {
                if (!request.Path.StartsWithSegments($"/{language}", StringComparison.Ordinal, out var rest))
                    continue;

                // "/en" → "/en/": one address per page, and the <base href> always ends with a slash.
                if (!rest.HasValue)
                    return Redirect(context, LocalUrl(request, $"/{language}/"), permanent: true);

                if (IsDutchOnly(rest))
                {
                    return HttpMethods.IsGet(request.Method) || HttpMethods.IsHead(request.Method)
                        ? Redirect(context, LocalUrl(request, rest.Value!), permanent: false)
                        : NotFound(context);
                }

                request.PathBase = request.PathBase.Add($"/{language}");
                request.Path = rest;
                context.Features.Set(new SiteLanguageFeature(language));
                return next(context);
            }

            // "/nl/..." is the Dutch site, which lives without a prefix.
            if (request.Path.StartsWithSegments($"/{SiteLanguages.Dutch}", StringComparison.Ordinal, out var dutchRest))
                return Redirect(context, LocalUrl(request, dutchRest.HasValue ? dutchRest.Value! : "/"), permanent: true);

            return next(context);
        }

        /// <summary>
        /// A redirect target on this site only. Extra slashes and backslashes at the start are dropped, so
        /// "/nl//evil.com" can't become "//evil.com", which browsers would treat as another website.
        /// </summary>
        private static string LocalUrl(HttpRequest request, string path) =>
            $"{request.PathBase}/{path.TrimStart('/', '\\')}{request.QueryString}";

        private static bool IsDutchOnly(PathString path) =>
            DutchOnlySections.Any(section => path.StartsWithSegments(section, StringComparison.OrdinalIgnoreCase));

        private static Task Redirect(HttpContext context, string location, bool permanent)
        {
            context.Response.StatusCode = permanent ? StatusCodes.Status301MovedPermanently : StatusCodes.Status302Found;
            context.Response.Headers.Location = location;
            return Task.CompletedTask;
        }

        private static Task NotFound(HttpContext context)
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            return Task.CompletedTask;
        }
    }

    /// <summary>The language a request was made in (only set for /en, /fr, /tr and /ar).</summary>
    public sealed record SiteLanguageFeature(string Language);
}
