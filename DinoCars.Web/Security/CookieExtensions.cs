using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Options;

namespace DinoCars.Web.Security
{
    public static class CookieExtensions
    {
        /// <summary>The site's cookie rules: the sign-in cookies and the form-protection (antiforgery) cookie.
        /// Call after AddIdentityCookies, so these settings win over Identity's defaults.</summary>
        public static IServiceCollection AddSecureCookies(this IServiceCollection services)
        {
            // Sign-in cookies (sign-in, two-factor, "remember this device"): see SignInCookieOptions.
            services.AddSingleton<IConfigureOptions<CookieAuthenticationOptions>, SignInCookieOptions>();

            services.AddAntiforgery(options =>
            {
                // "__Host-": browsers only accept this cookie over HTTPS, for this exact host, with path "/".
                // A form on /en/... posts to /Account/Logout: both must see the same cookie.
                options.Cookie.Name = "__Host-DinoCars.Antiforgery";
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                options.Cookie.Path = "/";
            });

            return services;
        }
    }

    /// <summary>
    /// Every sign-in cookie (one per authentication scheme: sign-in, two-factor, "remember this device"):
    /// <list type="bullet">
    /// <item>HTTPS only (the "Secure" flag), also when a proxy forgets to say the request was HTTPS.</item>
    /// <item>Named "__Host-DinoCars.{scheme}". Browsers only accept a "__Host-" cookie over HTTPS, for this exact
    /// host and for path "/", so it can never again be saved for one language only (as /en/... did before:
    /// the default path follows the language prefix). The new name also makes old copies in browsers
    /// irrelevant, including a sign-in saved for /en only that outlived logging out.</item>
    /// </list>
    /// </summary>
    internal sealed class SignInCookieOptions : IConfigureNamedOptions<CookieAuthenticationOptions>
    {
        public void Configure(string? name, CookieAuthenticationOptions options)
        {
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.Cookie.Path = "/";
            if (!string.IsNullOrEmpty(name))
            {
                options.Cookie.Name = $"__Host-DinoCars.{name}";
            }
        }

        public void Configure(CookieAuthenticationOptions options) => Configure(Options.DefaultName, options);
    }
}
