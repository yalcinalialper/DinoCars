using System.Text;
using DinoCars.Domain.Exceptions;

namespace DinoCars.Domain.Common
{
    /// <summary>
    /// Phone numbers are stored in one international format (E.164, e.g. "+32456264021"), however the
    /// customer typed them. Only then is a returning customer recognised, and only then do the
    /// "max. open requests per number" limits work: "0456 26 40 21" is the same number as "+32 456 26 40 21".
    /// </summary>
    public static class PhoneNumberFormat
    {
        private const string BelgianCountryCode = "32";
        private const int MinDigits = 8;   // shortest international number (country code included)
        private const int MaxDigits = 15;  // E.164 maximum

        private const string InvalidMessage = "Geef een geldig telefoonnummer in, bv. 0470 12 34 56 of +32 470 12 34 56.";

        /// <summary>
        /// "0456 26 40 21", "+32 456 26 40 21", "0032 456/26.40.21" and "+32 (0)456 26 40 21" all become
        /// "+32456264021". Numbers starting with a single 0 are Belgian.
        /// </summary>
        public static string Normalize(string? input)
        {
            var trimmed = (input ?? "").Trim();
            var hasPlus = trimmed.StartsWith('+');
            var body = hasPlus ? trimmed[1..] : trimmed;

            var digits = new StringBuilder(body.Length);
            foreach (var character in body)
            {
                if (char.IsAsciiDigit(character))
                    digits.Append(character);
                else if (!IsSeparator(character))
                    throw new DomainException(InvalidMessage); // letters, a second "+", …
            }

            var number = ToInternationalDigits(digits.ToString(), hasPlus);

            if (number is null || number.Length is < MinDigits or > MaxDigits || number[0] == '0')
                throw new DomainException(InvalidMessage);

            if (number.StartsWith(BelgianCountryCode) && number.Length - BelgianCountryCode.Length is < 8 or > 9)
                throw new DomainException(InvalidMessage); // Belgian numbers have 8 (landline) or 9 (mobile) digits

            return "+" + number;
        }

        /// <summary>
        /// How a stored number is shown to Belgian staff: "+32456264021" → "0456 26 40 21",
        /// "+3211223344" → "011 22 33 44". Foreign numbers stay international; anything else is shown as stored.
        /// </summary>
        public static string Display(string? stored)
        {
            if (string.IsNullOrEmpty(stored) || !stored.StartsWith("+" + BelgianCountryCode))
                return stored ?? string.Empty;

            var national = stored[(1 + BelgianCountryCode.Length)..];

            return national.Length switch
            {
                9 when national[0] == '4' => $"0{national[..3]} {national[3..5]} {national[5..7]} {national[7..]}", // mobile: 0456 26 40 21
                8 when "2349".Contains(national[0]) => $"0{national[..1]} {national[1..4]} {national[4..6]} {national[6..]}", // 02 123 45 67
                8 => $"0{national[..2]} {national[2..4]} {national[4..6]} {national[6..]}", // 011 22 33 44
                _ => stored
            };
        }

        // Spaces, dots, dashes, slashes and brackets are just how people group numbers.
        private static bool IsSeparator(char character) => character is ' ' or '.' or '-' or '/' or '(' or ')';

        /// <summary>The number with its country code, digits only, or null when it can't be read.</summary>
        private static string? ToInternationalDigits(string digits, bool hasPlus)
        {
            string international;

            if (hasPlus)
                international = digits;                                      // +32 456 …
            else if (digits.StartsWith("00"))
                international = digits[2..];                                 // 0032 456 …
            else if (digits.StartsWith('0'))
                international = BelgianCountryCode + digits[1..];            // 0456 … (Belgian)
            else
                return null;                                                 // no 0 and no country code: ambiguous

            // "+32 (0)456 …" or "+32 0456 …": the 0 after the country code doesn't belong in the number.
            if (international.StartsWith(BelgianCountryCode + "0"))
                international = BelgianCountryCode + international[(BelgianCountryCode.Length + 1)..];

            return international;
        }
    }
}
