using Microsoft.AspNetCore.Authentication.Cookies;

namespace DinoCars.Web.Security
{
    public static class CookieExtensions
    {
        /// <summary>The site's cookie rules: sign-in cookies (ConfigureAll covers every Identity cookie:
        /// sign-in, two-factor and "remember this device") and the form-protection (antiforgery) cookie.</summary>
        public static IServiceCollection AddSecureCookies(this IServiceCollection services)
        {
            services.ConfigureAll<CookieAuthenticationOptions>(options =>
            {
                // Only over HTTPS (the "Secure" flag), also when a proxy forgets to say the request was HTTPS.
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;

                // One cookie for the whole site. The default path follows the language prefix, so a cookie set
                // on /en/... would only count for /en/... and not for /beheer or /Account.
                options.Cookie.Path = "/";
            });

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
}
