using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using DinoCars.Domain.Common;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.WebEncoders;

namespace DinoCars.Web.Localization
{
    public static class SiteLanguageExtensions
    {
        public static IServiceCollection AddSiteLanguages(this IServiceCollection services)
        {
            services.AddLocalization(options => options.ResourcesPath = "Resources");

            // Write é and Arabic letters as themselves instead of "&#xE9;"/"&#x648;": Arabic pages would otherwise
            // be about three times bigger. <, >, &, quotes and the like are still escaped.
            services.Configure<WebEncoderOptions>(options => options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));

            services.Configure<RequestLocalizationOptions>(options =>
            {
                var cultures = SiteLanguages.All.Select(SiteLanguages.Culture).ToList();
                options.DefaultRequestCulture = new RequestCulture(SiteLanguages.Culture(SiteLanguages.Default));
                options.SupportedCultures = cultures;
                options.SupportedUICultures = cultures;

                // Only the URL decides the language (no cookie, no browser setting), so every address
                // always shows the same language: what Google indexes is what a visitor gets.
                options.RequestCultureProviders = [new SiteLanguageCultureProvider()];
            });

            return services;
        }

        /// <summary>Language prefix + culture for the request. Must run before routing.</summary>
        public static IApplicationBuilder UseSiteLanguages(this IApplicationBuilder app) =>
            app.UseMiddleware<SiteLanguageMiddleware>().UseRequestLocalization();

        /// <summary>The language of the page being rendered: nl, en, fr or ar.</summary>
        public static string CurrentLanguage =>
            SiteLanguages.Normalize(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName);

        /// <summary>
        /// The same page in another language: "occasies?merk=BMW" → "/fr/occasies?merk=BMW".
        /// <paramref name="baseRelativePath"/> is the address without the language prefix.
        /// </summary>
        public static string LocalizedPath(string language, string baseRelativePath)
        {
            var path = baseRelativePath.TrimStart('/');
            return SiteLanguages.Normalize(language) == SiteLanguages.Default ? $"/{path}" : $"/{language}/{path}";
        }

        private sealed class SiteLanguageCultureProvider : RequestCultureProvider
        {
            public override Task<ProviderCultureResult?> DetermineProviderCultureResult(HttpContext httpContext)
            {
                var language = httpContext.Features.Get<SiteLanguageFeature>()?.Language ?? SiteLanguages.Default;
                var culture = SiteLanguages.Culture(language).Name;
                return Task.FromResult<ProviderCultureResult?>(new ProviderCultureResult(culture, culture));
            }
        }
    }
}
