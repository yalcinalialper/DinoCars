using System.ComponentModel.DataAnnotations;
using DinoCars.Domain.Common;
using DinoCars.Domain.Quotes;

namespace DinoCars.Web.Components.Pages.Quotes
{
    /// <summary>
    /// The quote request form. These annotations give instant feedback while typing;
    /// <see cref="QuoteRequest"/> checks every rule again when the request is saved.
    /// </summary>
    public sealed class QuoteRequestForm
    {
        [Required(ErrorMessage = "Omschrijf wat er moet gebeuren.")]
        [MinLength(QuoteRequest.MinDescriptionLength, ErrorMessage = "Omschrijf iets uitgebreider wat er moet gebeuren.")]
        [MaxLength(QuoteRequest.MaxDescriptionLength, ErrorMessage = "De omschrijving is te lang.")]
        public string Description { get; set; } = "";

        [Required(ErrorMessage = "Merk is verplicht.")]
        [MaxLength(QuoteRequest.MaxMakeModelLength)]
        public string Make { get; set; } = "";

        [Required(ErrorMessage = "Model is verplicht.")]
        [MaxLength(QuoteRequest.MaxMakeModelLength)]
        public string Model { get; set; } = "";

        [Required(ErrorMessage = "Bouwjaar is verplicht.")]
        [Range(1950, 2100, ErrorMessage = "Geef een geldig bouwjaar in.")]
        public int? Year { get; set; }

        [Required(ErrorMessage = "Kilometerstand is verplicht.")]
        [Range(0, 2_000_000, ErrorMessage = "Geef een geldige kilometerstand in.")]
        public int? Mileage { get; set; }

        [Required(ErrorMessage = "Nummerplaat is verplicht.")]
        [MaxLength(QuoteRequest.MaxLicensePlateLength)]
        public string LicensePlate { get; set; } = "";

        // Spaces and dashes are allowed while typing; they are removed when saving.
        [Required(ErrorMessage = "Het chassisnummer (VIN) is verplicht voor een offerte.")]
        [RegularExpression(@"^[\s\-]*([A-HJ-NPR-Za-hj-npr-z0-9][\s\-]*){17}$",
            ErrorMessage = "Een chassisnummer (VIN) bestaat uit 17 letters en cijfers, zonder I, O of Q.")]
        public string Vin { get; set; } = "";

        [Required(ErrorMessage = "Voornaam is verplicht.")]
        [MaxLength(QuoteRequest.MaxNameLength)]
        public string FirstName { get; set; } = "";

        [Required(ErrorMessage = "Achternaam is verplicht.")]
        [MaxLength(QuoteRequest.MaxNameLength)]
        public string LastName { get; set; } = "";

        [Required(ErrorMessage = "Telefoonnummer is verplicht.")]
        [Phone(ErrorMessage = "Geef een geldig telefoonnummer in.")]
        [MaxLength(QuoteRequest.MaxPhoneLength)]
        public string Phone { get; set; } = "";

        [Required(ErrorMessage = "E-mailadres is verplicht: we sturen de offerte per e-mail.")]
        [RegularExpression(EmailAddressFormat.Pattern, ErrorMessage = EmailAddressFormat.InvalidMessage)]
        [MaxLength(QuoteRequest.MaxEmailLength)]
        public string Email { get; set; } = "";

        /// <summary>Honeypot against spam bots: hidden for real visitors, so it should always stay empty.</summary>
        public string? Website { get; set; }

        /// <summary>Only call after validation succeeded: the required values are then filled in.</summary>
        public QuoteRequestDetails ToDetails(string language) => new(
            FirstName, LastName, Phone, Email,
            Make, Model, Year!.Value, LicensePlate, Vin, Mileage!.Value,
            Description, language);
    }
}
