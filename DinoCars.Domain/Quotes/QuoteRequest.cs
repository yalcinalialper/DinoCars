using DinoCars.Domain.Common;
using DinoCars.Domain.Exceptions;

namespace DinoCars.Domain.Quotes
{
    /// <summary>
    /// A customer asks the garage for a price for work on their car. Unlike an appointment, the VIN is
    /// required: the garage needs the exact car to look up parts and prices.
    /// Kept apart from <see cref="Customer"/> on purpose: most requests are prospects, not customers yet.
    /// </summary>
    public sealed class QuoteRequest
    {
        public const int MaxNameLength = 100;
        public const int MaxPhoneLength = 30;
        public const int MaxEmailLength = 256;
        public const int MaxMakeModelLength = 50;
        public const int MaxLicensePlateLength = 20;
        public const int MaxDescriptionLength = 2000;
        public const int MaxStaffNoteLength = 1000;
        public const int MinDescriptionLength = 10;

        private const int OldestYear = 1950;
        private const int MaxMileage = 2_000_000;

        public Guid Id { get; private set; }

        public string FirstName { get; private set; } = null!;
        public string LastName { get; private set; } = null!;
        public string Phone { get; private set; } = null!;
        public string Email { get; private set; } = null!;

        public string Make { get; private set; } = null!;
        public string Model { get; private set; } = null!;
        public int Year { get; private set; }
        public string LicensePlate { get; private set; } = null!;
        public string Vin { get; private set; } = null!;
        public int Mileage { get; private set; }

        public string Description { get; private set; } = null!;

        /// <summary>The language the customer wrote in (nl, en, fr, ar), so the garage can answer in it.</summary>
        public string Language { get; private set; } = SiteLanguages.Default;

        public QuoteRequestStatus Status { get; private set; }

        /// <summary>Internal note for the garage (e.g. the quoted price); never shown to the customer.</summary>
        public string? StaffNote { get; private set; }

        public DateTime CreatedAtUtc { get; private set; }
        public DateTime UpdatedAtUtc { get; private set; }

        public string CustomerName => $"{FirstName} {LastName}";

        private QuoteRequest() { } // for EF Core

        public static QuoteRequest Create(QuoteRequestDetails details, DateTime nowUtc)
        {
            ArgumentNullException.ThrowIfNull(details);

            return new QuoteRequest
            {
                Id = Guid.NewGuid(),
                FirstName = Required(details.FirstName, MaxNameLength, "Voornaam"),
                LastName = Required(details.LastName, MaxNameLength, "Achternaam"),
                Phone = PhoneNumberFormat.Normalize(details.Phone),
                Email = EmailAddressFormat.Normalize(details.Email),
                Make = Required(details.Make, MaxMakeModelLength, "Merk"),
                Model = Required(details.Model, MaxMakeModelLength, "Model"),
                Year = ValidYear(details.Year, nowUtc),
                LicensePlate = ValidLicensePlate(details.LicensePlate),
                Vin = VinFormat.Normalize(details.Vin),
                Mileage = ValidMileage(details.Mileage),
                Description = ValidDescription(details.Description),
                Language = SiteLanguages.Normalize(details.Language),
                Status = QuoteRequestStatus.New,
                CreatedAtUtc = nowUtc,
                UpdatedAtUtc = nowUtc
            };
        }

        public void MarkQuoteSent(DateTime nowUtc) =>
            TransitionTo(QuoteRequestStatus.QuoteSent, nowUtc, from: QuoteRequestStatus.New);

        public void Close(DateTime nowUtc) =>
            TransitionTo(QuoteRequestStatus.Closed, nowUtc, QuoteRequestStatus.New, QuoteRequestStatus.QuoteSent);

        /// <summary>Puts a closed request back in the "new" list, e.g. when the customer gets back in touch.</summary>
        public void Reopen(DateTime nowUtc) =>
            TransitionTo(QuoteRequestStatus.New, nowUtc, from: QuoteRequestStatus.Closed);

        public void UpdateStaffNote(string? note, DateTime nowUtc)
        {
            var trimmed = string.IsNullOrWhiteSpace(note) ? null : note.Trim();

            if (trimmed?.Length > MaxStaffNoteLength)
                throw new DomainException($"De notitie mag maximaal {MaxStaffNoteLength} tekens lang zijn.");

            StaffNote = trimmed;
            UpdatedAtUtc = nowUtc;
        }

        private void TransitionTo(QuoteRequestStatus target, DateTime nowUtc, params QuoteRequestStatus[] from)
        {
            if (!from.Contains(Status))
                throw new DomainException("Deze offerteaanvraag is intussen al gewijzigd. Vernieuw de pagina en probeer opnieuw.");

            Status = target;
            UpdatedAtUtc = nowUtc;
        }

        // ----- Validation (Dutch messages: they are shown to the customer) -----

        private static string Required(string? value, int maxLength, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new DomainException($"{fieldName} is verplicht.");

            var trimmed = value.Trim();

            if (trimmed.Length > maxLength)
                throw new DomainException($"{fieldName} mag maximaal {maxLength} tekens lang zijn.");

            return trimmed;
        }

        private static int ValidYear(int year, DateTime nowUtc)
        {
            if (year < OldestYear || year > nowUtc.Year + 1)
                throw new DomainException("Geef een geldig bouwjaar in.");

            return year;
        }

        private static string ValidLicensePlate(string? licensePlate)
        {
            var normalized = LicensePlateFormat.Normalize(licensePlate);

            if (normalized.Length > MaxLicensePlateLength)
                throw new DomainException("Geef een geldige nummerplaat in.");

            return normalized;
        }

        private static int ValidMileage(int mileage)
        {
            if (mileage is < 0 or > MaxMileage)
                throw new DomainException("Geef een geldige kilometerstand in.");

            return mileage;
        }

        private static string ValidDescription(string? description)
        {
            var trimmed = Required(description, MaxDescriptionLength, "Omschrijving");

            if (trimmed.Length < MinDescriptionLength)
                throw new DomainException("Omschrijf iets uitgebreider wat er moet gebeuren, zodat we een correcte prijs kunnen geven.");

            return trimmed;
        }
    }
}
