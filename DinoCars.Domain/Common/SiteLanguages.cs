using System.Globalization;

namespace DinoCars.Domain.Common
{
    /// <summary>
    /// The languages the public website speaks. Dutch is the default (and the only language of the back office);
    /// the others live under /en, /fr, /tr and /ar. Every language formats prices in euro and dates in the Gregorian
    /// calendar (also Arabic: "ar-SA" would switch to the Hijri calendar and Saudi riyal).
    /// </summary>
    public static class SiteLanguages
    {
        public const string Dutch = "nl";
        public const string English = "en";
        public const string French = "fr";
        public const string Turkish = "tr";
        public const string Arabic = "ar";

        public const string Default = Dutch;

        /// <summary>In the order of the language switcher.</summary>
        public static readonly IReadOnlyList<string> All = [Dutch, English, French, Turkish, Arabic];

        /// <summary>The languages with a URL prefix (/en, /fr, /tr, /ar): all but the default.</summary>
        public static readonly IReadOnlyList<string> Prefixed = [English, French, Turkish, Arabic];

        public static bool IsSupported(string? code) => code is not null && All.Contains(code);

        /// <summary>A supported code as-is; anything else (null, unknown, wrong case) becomes Dutch.</summary>
        public static string Normalize(string? code)
        {
            var lower = code?.Trim().ToLowerInvariant();
            return IsSupported(lower) ? lower! : Default;
        }

        /// <summary>Formatting and translations for a language.</summary>
        /// <remarks>
        /// English uses Irish formatting: euro with English-style numbers ("€18,950", "123,456 km").
        /// "en-BE" mixes styles ("€18,950" but "123.456 km").
        /// </remarks>
        public static CultureInfo Culture(string? code) => CultureInfo.GetCultureInfo(Normalize(code) switch
        {
            English => "en-IE",
            French => "fr-BE",
            Turkish => "tr-BE",
            Arabic => "ar-BE",
            _ => "nl-BE"
        });

        /// <summary>The locale for link previews (og:locale), from the list Facebook and WhatsApp support.</summary>
        public static string OpenGraphLocale(string? code) => Normalize(code) switch
        {
            English => "en_GB",
            French => "fr_FR",
            Turkish => "tr_TR",
            Arabic => "ar_AR",
            _ => "nl_BE"
        };

        public static bool IsRightToLeft(string? code) => Normalize(code) == Arabic;

        /// <summary>The language's own name, as shown in the switcher.</summary>
        public static string NativeName(string? code) => Normalize(code) switch
        {
            English => "English",
            French => "Français",
            Turkish => "Türkçe",
            Arabic => "العربية",
            _ => "Nederlands"
        };

        /// <summary>The language's name in Dutch, for the back office ("Taal: Engels").</summary>
        public static string DutchName(string? code) => Normalize(code) switch
        {
            English => "Engels",
            French => "Frans",
            Turkish => "Turks",
            Arabic => "Arabisch",
            _ => "Nederlands"
        };
    }
}
