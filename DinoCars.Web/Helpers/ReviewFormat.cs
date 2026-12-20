using System.Globalization;

namespace DinoCars.Web.Helpers
{
    /// <summary>How ratings and review counts are shown to Dutch-speaking visitors.</summary>
    public static class ReviewFormat
    {
        private static readonly CultureInfo Dutch = new("nl-BE");

        /// <summary>"4,8" (one decimal, Belgian comma).</summary>
        public static string Rating(double rating) => rating.ToString("0.0", Dutch);

        /// <summary>"1 review", "1.234 reviews".</summary>
        public static string Count(int count) => $"{count.ToString("N0", Dutch)} {(count == 1 ? "review" : "reviews")}";

        /// <summary>The first letter of a name, shown while (or instead of) the profile photo loads.</summary>
        public static string Initial(string name) =>
            string.IsNullOrWhiteSpace(name) ? "?" : char.ToUpper(name.Trim()[0], Dutch).ToString();
    }
}
