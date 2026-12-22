using System.Globalization;

namespace DinoCars.Web.Helpers
{
    /// <summary>How ratings and review counts are shown, in the visitor's language.</summary>
    public static class ReviewFormat
    {
        /// <summary>"4,8" (Dutch) or "4.8" (English).</summary>
        public static string Rating(double rating) => rating.ToString("0.0", CultureInfo.CurrentCulture);

        /// <summary>"39", "1.234".</summary>
        public static string Count(int count) => count.ToString("N0", CultureInfo.CurrentCulture);

        /// <summary>The first letter of a name, shown while (or instead of) the profile photo loads.</summary>
        public static string Initial(string name) =>
            string.IsNullOrWhiteSpace(name) ? "?" : StringInfo.GetNextTextElement(name.Trim()).ToUpper(CultureInfo.CurrentCulture);
    }
}
