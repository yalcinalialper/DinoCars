using System.Globalization;
using System.Resources;

namespace DinoCars.AppLogic.Localization
{
    /// <summary>
    /// Translations of the application's own texts: the e-mails to customers and the names of the garage's
    /// services (Localization/Resources/AppText.{en,fr,tr,ar}.resx). The keys are the Dutch texts themselves,
    /// so Dutch needs no translation and anything untranslated (e.g. a service Dino adds later) stays Dutch.
    /// The culture is always passed in: e-mails go out in the customer's language, also when Dino triggers them
    /// from the Dutch back office.
    /// </summary>
    public static class AppText
    {
        private static readonly ResourceManager Resources =
            new("DinoCars.AppLogic.Localization.Resources.AppText", typeof(AppText).Assembly);

        public static string Get(string dutch, CultureInfo culture) => Resources.GetString(dutch, culture) ?? dutch;

        /// <summary>A translated text with {0}-style placeholders, filled in with the culture's formatting.</summary>
        public static string Format(CultureInfo culture, string dutchFormat, params object?[] args) =>
            string.Format(culture, Get(dutchFormat, culture), args);

        /// <summary>"Onderhoud" → "Maintenance". Services the garage added itself keep the name it typed.</summary>
        public static string ServiceName(string dutchName, CultureInfo culture) => Get(dutchName, culture);
    }
}
