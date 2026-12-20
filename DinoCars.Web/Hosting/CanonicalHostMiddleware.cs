using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.Extensions.Options;

namespace DinoCars.Web.Hosting
{
    /// <summary>
    /// Sends visitors of "dinocarsalken.be" to "https://www.dinocarsalken.be" (same path and query), with a
    /// permanent redirect. Only that bare domain is redirected: the azurewebsites.net address keeps working,
    /// which Azure's health check and deployment tools rely on.
    /// </summary>
    public sealed class CanonicalHostMiddleware(RequestDelegate next, IOptions<CanonicalHostOptions> options)
    {
        private const string WwwPrefix = "www.";

        private readonly string? _canonicalHost = Normalize(options.Value.CanonicalHost);

        public Task InvokeAsync(HttpContext context)
        {
            if (_canonicalHost is null || !IsBareDomainOf(context.Request.Host.Host, _canonicalHost))
                return next(context);

            var target = UriHelper.BuildAbsolute(
                Uri.UriSchemeHttps,
                new HostString(_canonicalHost),
                context.Request.PathBase,
                context.Request.Path,
                context.Request.QueryString);

            // 308 instead of 301: permanent as well, but a form POST stays a POST.
            context.Response.StatusCode = StatusCodes.Status308PermanentRedirect;
            context.Response.Headers.Location = target;
            return Task.CompletedTask;
        }

        /// <summary>"dinocarsalken.be" is the bare domain of "www.dinocarsalken.be".</summary>
        private static bool IsBareDomainOf(string requestHost, string canonicalHost) =>
            string.Equals(requestHost, canonicalHost[WwwPrefix.Length..], StringComparison.OrdinalIgnoreCase);

        /// <summary>Only a "www." host makes sense here; anything else turns the redirect off.</summary>
        private static string? Normalize(string? host)
        {
            var trimmed = host?.Trim().TrimEnd('.');
            return !string.IsNullOrEmpty(trimmed)
                   && trimmed.StartsWith(WwwPrefix, StringComparison.OrdinalIgnoreCase)
                   && trimmed.Length > WwwPrefix.Length
                ? trimmed.ToLowerInvariant()
                : null;
        }
    }

    public static class CanonicalHostApplicationBuilderExtensions
    {
        public static IApplicationBuilder UseCanonicalHost(this IApplicationBuilder app) =>
            app.UseMiddleware<CanonicalHostMiddleware>();
    }
}
