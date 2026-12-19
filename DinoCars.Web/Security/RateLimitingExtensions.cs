using System.Threading.RateLimiting;

namespace DinoCars.Web.Security
{
    /// <summary>
    /// Two limits per visitor (IP address), both must allow a request:
    /// a generous one for the whole site, and a strict one for sign-in attempts.
    /// </summary>
    public static class RateLimitingExtensions
    {
        // A normal visit uses a few dozen requests; 300 and not lower, because on
        // mobile networks many people can share one IP address.
        private const int SiteRequestsPerMinute = 300;

        // Account lockout already stops guessing on one account (5 attempts). This stops one
        // address from trying passwords on many accounts. A real sign-in, even with a passkey
        // and a two-step code, takes only a few requests.
        private const int SignInRequestsPerWindow = 20;

        private const string RejectionMessage = "Te veel verzoeken. Wacht een paar minuten en probeer het opnieuw.";

        private static readonly TimeSpan SignInWindow = TimeSpan.FromMinutes(5);

        public static IServiceCollection AddSiteRateLimiting(this IServiceCollection services)
        {
            services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                options.GlobalLimiter = PartitionedRateLimiter.CreateChained(SiteLimiter(), SignInLimiter());
                options.OnRejected = async (context, cancellationToken) =>
                {
                    context.HttpContext.Response.ContentType = "text/plain; charset=utf-8";
                    await context.HttpContext.Response.WriteAsync(RejectionMessage, cancellationToken);
                };
            });

            return services;
        }

        private static PartitionedRateLimiter<HttpContext> SiteLimiter() =>
            PartitionedRateLimiter.Create<HttpContext, string>(context =>
                RateLimitPartition.GetFixedWindowLimiter(ClientAddress(context), _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = SiteRequestsPerMinute,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0
                }));

        private static PartitionedRateLimiter<HttpContext> SignInLimiter() =>
            PartitionedRateLimiter.Create<HttpContext, string>(context =>
                IsAccountPost(context.Request)
                    ? RateLimitPartition.GetFixedWindowLimiter(ClientAddress(context), _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = SignInRequestsPerWindow,
                        Window = SignInWindow,
                        QueueLimit = 0
                    })
                    : RateLimitPartition.GetNoLimiter("not-an-account-post"));

        /// <summary>Sign-in forms, two-step codes, passkey requests and account settings all post to /Account.</summary>
        private static bool IsAccountPost(HttpRequest request) =>
            HttpMethods.IsPost(request.Method) &&
            request.Path.StartsWithSegments("/Account", StringComparison.OrdinalIgnoreCase);

        // Behind Azure's proxy this is the visitor's real address (UseForwardedHeaders runs first).
        private static string ClientAddress(HttpContext context) =>
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
    }
}
