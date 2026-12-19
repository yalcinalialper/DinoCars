using DinoCars.Domain.Exceptions;

namespace DinoCars.Domain.Common
{
    /// <summary>
    /// Chassis number (VIN): 17 letters and digits, never I, O or Q (they look like 1 and 0).
    /// Spaces and dashes people type are removed, letters are stored in capitals.
    /// </summary>
    public static class VinFormat
    {
        public const int Length = 17;

        /// <summary>For forms where the VIN is required, such as a quote request.</summary>
        public static string Normalize(string? input) =>
            NormalizeOptional(input) ?? throw new DomainException("Het chassisnummer (VIN) is verplicht.");

        /// <summary>For forms where the VIN is optional, such as an appointment: empty becomes <c>null</c>.</summary>
        public static string? NormalizeOptional(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return null;

            var normalized = new string(input.Where(c => c is not (' ' or '-')).ToArray()).ToUpperInvariant();

            if (normalized.Length != Length || !normalized.All(IsAllowed))
                throw new DomainException("Een chassisnummer (VIN) bestaat uit 17 letters en cijfers, zonder I, O of Q.");

            return normalized;
        }

        private static bool IsAllowed(char c) =>
            c is (>= '0' and <= '9') or (>= 'A' and <= 'Z') && c is not ('I' or 'O' or 'Q');
    }
}
