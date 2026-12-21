using System.Text.RegularExpressions;
using DinoCars.Domain.Exceptions;

namespace DinoCars.Domain.Common
{
    /// <summary>
    /// E-mail addresses we actually send mail to, so they must be deliverable: "naam@domein.be".
    /// Stricter than .NET's [EmailAddress], which accepts "jan@gmail" or "jan @x.be" — addresses the mail
    /// service would refuse. Stored trimmed and in lower case.
    /// </summary>
    public static class EmailAddressFormat
    {
        public const int MaxLength = 254;
        private const int MaxLocalPartLength = 64;

        /// <summary>
        /// One pattern for both the forms (RegularExpression attribute) and the domain, so they never disagree.
        /// Surrounding spaces are allowed here because phone keyboards often add one; they're trimmed when stored.
        /// </summary>
        public const string Pattern =
            @"^\s*[A-Za-z0-9!#$%&'*+/=?^_`{|}~-]+(\.[A-Za-z0-9!#$%&'*+/=?^_`{|}~-]+)*" +
            @"@([A-Za-z0-9]([A-Za-z0-9-]{0,61}[A-Za-z0-9])?\.)+[A-Za-z]{2,63}\s*$";

        public const string InvalidMessage = "Geef een geldig e-mailadres in, bijvoorbeeld naam@voorbeeld.be.";

        private static readonly Regex Valid = new(Pattern, RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100));

        /// <summary>For forms where the e-mail address is required, such as a quote request.</summary>
        public static string Normalize(string? input) =>
            NormalizeOptional(input) ?? throw new DomainException("Het e-mailadres is verplicht.");

        /// <summary>For forms where the e-mail address is optional, such as an appointment: empty becomes <c>null</c>.</summary>
        public static string? NormalizeOptional(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return null;

            var normalized = input.Trim().ToLowerInvariant();

            if (!IsValid(normalized))
                throw new DomainException(InvalidMessage);

            return normalized;
        }

        public static bool IsValid(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return false;

            var trimmed = input.Trim();
            return trimmed.Length <= MaxLength
                && trimmed.IndexOf('@') is > 0 and <= MaxLocalPartLength
                && Valid.IsMatch(trimmed);
        }
    }
}
