using System.Globalization;
using DinoCars.AppLogic.Availability;
using DinoCars.Domain.Common;
using DinoCars.Domain.Quotes;
using Microsoft.Extensions.Options;

namespace DinoCars.AppLogic.Notifications
{
    /// <summary>
    /// Short Dutch e-mails for the garage. They contain as little personal data as possible
    /// (a name and what it's about, no phone number or licence plate): the details stay in the back office.
    /// </summary>
    internal sealed class StaffNotifier(
        IEmailOutbox outbox,
        IOptions<NotificationOptions> notificationOptions,
        IOptions<WorkshopOptions> workshopOptions) : IStaffNotifier
    {
        private static readonly CultureInfo Dutch = new("nl-BE");

        private readonly NotificationOptions _options = notificationOptions.Value;
        private readonly TimeZoneInfo _timeZone = TimeZoneInfo.FindSystemTimeZoneById(workshopOptions.Value.TimeZoneId);

        public void NewOnlineBooking(string customerName, string? customerEmail, string language, DateTime startUtc, IEnumerable<string> serviceNames)
        {
            var start = TimeZoneInfo.ConvertTimeFromUtc(startUtc, _timeZone);

            Send(
                subject: $"Nieuwe afspraakaanvraag: {start.ToString("ddd d MMM 'om' HH:mm", Dutch)}",
                body: $"""
                    Er is een nieuwe afspraakaanvraag binnengekomen via de website.

                    Wanneer: {start.ToString("dddd d MMMM yyyy 'om' HH:mm", Dutch)}
                    Klant: {customerName}
                    Diensten: {string.Join(", ", serviceNames)}{LanguageLine(language)}

                    De klant wacht op uw bevestiging. Bevestig of weiger de afspraak in het beheer:
                    {Link("beheer")}
                    {ReplyHint(customerEmail)}
                    """,
                replyTo: customerEmail);
        }

        public void NewQuoteRequest(QuoteRequest quoteRequest)
        {
            ArgumentNullException.ThrowIfNull(quoteRequest);

            Send(
                subject: $"Nieuwe offerteaanvraag: {quoteRequest.Make} {quoteRequest.Model}",
                body: $"""
                    Er is een nieuwe offerteaanvraag binnengekomen via de website.

                    Klant: {quoteRequest.CustomerName}
                    Wagen: {quoteRequest.Make} {quoteRequest.Model} ({quoteRequest.Year}){LanguageLine(quoteRequest.Language)}

                    Bekijk de aanvraag en de omschrijving in het beheer:
                    {Link("beheer/offertes")}
                    {ReplyHint(quoteRequest.Email)}
                    """,
                replyTo: quoteRequest.Email);
        }

        private void Send(string subject, string body, string? replyTo)
        {
            if (string.IsNullOrWhiteSpace(_options.StaffEmail))
                return; // not configured (e.g. locally): no e-mails

            outbox.Queue(new EmailMessage(_options.StaffEmail, subject, body.TrimEnd(), NullIfEmpty(replyTo)));
        }

        /// <summary>Only for customers who used the English, French or Arabic site: answer them in their language.</summary>
        private static string LanguageLine(string language) =>
            SiteLanguages.Normalize(language) == SiteLanguages.Default
                ? string.Empty
                : $"\nTaal van de klant: {SiteLanguages.DutchName(language)}";

        private static string ReplyHint(string? customerEmail) =>
            string.IsNullOrWhiteSpace(customerEmail)
                ? string.Empty
                : "\nAntwoorden op deze e-mail gaat rechtstreeks naar de klant.";

        private static string? NullIfEmpty(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private string Link(string path) => $"{_options.SiteUrl.TrimEnd('/')}/{path}";
    }
}
