using System.Security.Cryptography;

namespace DinoCars.Web.Security
{
    /// <summary>
    /// Adds the browser security headers to every response. The most important one, the Content Security
    /// Policy, only lets the browser run scripts from this site: injected scripts (XSS) are blocked.
    /// </summary>
    public sealed class SecurityHeadersMiddleware(RequestDelegate next, IWebHostEnvironment environment)
    {
        private const string NonceItemKey = "DinoCars.CspNonce";

        public Task InvokeAsync(HttpContext context)
        {
            var nonce = CreateNonce();
            context.Items[NonceItemKey] = nonce;

            // OnStarting: the headers are added just before the response is sent, so they're also on
            // error pages (the exception handler clears earlier headers before showing /Error).
            context.Response.OnStarting(() =>
            {
                ApplyHeaders(context.Response.Headers, nonce);
                return Task.CompletedTask;
            });

            return next(context);
        }

        /// <summary>The nonce for this request; the import map in App.razor carries it so the CSP allows it.</summary>
        public static string GetNonce(HttpContext context) =>
            context.Items[NonceItemKey] as string ?? string.Empty;

        private void ApplyHeaders(IHeaderDictionary headers, string nonce)
        {
            // Locally, hot reload injects its own scripts and sockets: there the policy only reports
            // violations in the browser console instead of blocking them.
            var cspHeader = environment.IsDevelopment()
                ? "Content-Security-Policy-Report-Only"
                : "Content-Security-Policy";

            headers[cspHeader] = string.Join("; ",
                "default-src 'self'",
                $"script-src 'self' 'nonce-{nonce}'",
                "style-src 'self' 'unsafe-inline'", // Blazor sets some inline styles; styles can't run code
                "img-src 'self' data:",
                "font-src 'self'",
                "connect-src 'self'",               // also covers Blazor's WebSocket to this site
                "frame-ancestors 'none'",           // nobody may show this site inside a frame (clickjacking)
                "base-uri 'self'",
                "form-action 'self'",
                "object-src 'none'");

            headers.XContentTypeOptions = "nosniff";
            headers.XFrameOptions = "DENY";         // frame-ancestors for older browsers
            headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
            headers["Cross-Origin-Opener-Policy"] = "same-origin";
            headers["Cross-Origin-Resource-Policy"] = "same-origin"; // other sites can't embed our files (photos, scripts)

            // Features this site never uses. Passkeys (publickey-credentials-*) stay allowed for this site.
            headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=(), payment=(), usb=()";
        }

        private static string CreateNonce() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(16));
    }

    public static class SecurityHeadersExtensions
    {
        public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app) =>
            app.UseMiddleware<SecurityHeadersMiddleware>();
    }
}
