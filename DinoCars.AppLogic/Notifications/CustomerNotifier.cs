using System.Globalization;
using DinoCars.AppLogic.Availability;
using Microsoft.Extensions.Options;

namespace DinoCars.AppLogic.Notifications
{
    /// <summary>
    /// Short, polite Dutch e-mails to the customer about their appointment. Plain text, sent only when the
    /// customer gave an e-mail address; "Reply" goes to the garage's own address.
    /// </summary>
    internal sealed class CustomerNotifier(
        IEmailOutbox outbox,
        IOptions<NotificationOptions> notificationOptions,
        IOptions<GarageContactOptions> garageOptions,
        IOptions<WorkshopOptions> workshopOptions) : ICustomerNotifier
    {
        private static readonly CultureInfo Dutch = new("nl-BE");

        private readonly NotificationOptions _notifications = notificationOptions.Value;
        private readonly GarageContactOptions _garage = garageOptions.Value;
        private readonly TimeZoneInfo _timeZone = TimeZoneInfo.FindSystemTimeZoneById(workshopOptions.Value.TimeZoneId);

        public void BookingReceived(BookingEmailDetails booking) =>
            Send(booking,
                subject: $"We hebben uw afspraakaanvraag ontvangen – {ShortDate(booking)}",
                intro: $"""
                    Bedankt voor uw aanvraag. We bekijken onze planning en bevestigen uw afspraak zo snel mogelijk.
                    U krijgt daarover nog een e-mail.
                    """,
                showDetails: true,
                closing: "Wilt u nog iets wijzigen of heeft u een vraag? Bel of stuur een WhatsApp naar " +
                         $"{_garage.Phone}, of antwoord op deze e-mail.");

        public void BookingConfirmed(BookingEmailDetails booking) =>
            Send(booking,
                subject: $"Uw afspraak bij {_garage.Name} is bevestigd – {ShortDate(booking)}",
                intro: "Goed nieuws: uw afspraak is bevestigd. We kijken ernaar uit u te zien.",
                showDetails: true,
                closing: "Kunt u toch niet komen? Laat het ons zo snel mogelijk weten: bel of stuur een WhatsApp naar " +
                         $"{_garage.Phone}, of antwoord op deze e-mail.");

        public void BookingDeclined(BookingEmailDetails booking) =>
            Send(booking,
                subject: $"Uw afspraakaanvraag bij {_garage.Name} – {ShortDate(booking)}",
                intro: $"""
                    Helaas kunnen we uw afspraak op {LongDate(booking)} niet bevestigen.
                    Onze planning laat het op dat moment niet toe.
                    """,
                showDetails: false,
                closing: $"""
                    Kies gerust een ander moment via {Link("afspraak")}
                    of neem contact met ons op: bel of stuur een WhatsApp naar {_garage.Phone}, of antwoord op deze e-mail.
                    """);

        public void BookingCancelled(BookingEmailDetails booking) =>
            Send(booking,
                subject: $"Uw afspraak bij {_garage.Name} is geannuleerd – {ShortDate(booking)}",
                intro: $"Uw afspraak op {LongDate(booking)} is geannuleerd.",
                showDetails: false,
                closing: $"""
                    Was dit niet de bedoeling, of wilt u een nieuwe afspraak? Maak er een via {Link("afspraak")}
                    of neem contact met ons op: bel of stuur een WhatsApp naar {_garage.Phone}, of antwoord op deze e-mail.
                    """);

        private void Send(BookingEmailDetails booking, string subject, string intro, bool showDetails, string closing)
        {
            ArgumentNullException.ThrowIfNull(booking);
            if (string.IsNullOrWhiteSpace(booking.Email))
                return; // the customer didn't give an e-mail address

            var details = showDetails
                ? $"""

                    Wanneer: {LongDate(booking)}
                    Wagen: {booking.Vehicle}
                    Diensten: {string.Join(", ", booking.ServiceNames)}
                    Adres: {_garage.Address}
                    Route: {_garage.MapsLink}

                    Uw afspraak bekijken: {Link($"afspraak/{booking.AccessToken}")}
                    """
                : string.Empty;

            var body = $"""
                Beste {booking.FirstName},

                {intro}
                {details}

                {closing}

                Met vriendelijke groeten,
                {_garage.Name}
                {_garage.Address} · {_garage.Phone}
                """;

            // Replies go to the garage. Without a garage address configured, they'd go nowhere: send none then.
            var replyTo = string.IsNullOrWhiteSpace(_notifications.StaffEmail) ? null : _notifications.StaffEmail.Trim();
            outbox.Queue(new EmailMessage(booking.Email.Trim(), subject, Tidy(body), replyTo));
        }

        private string ShortDate(BookingEmailDetails booking) =>
            Local(booking).ToString("ddd d MMM 'om' HH:mm", Dutch);

        private string LongDate(BookingEmailDetails booking) =>
            Local(booking).ToString("dddd d MMMM yyyy 'om' HH:mm", Dutch);

        private DateTime Local(BookingEmailDetails booking) =>
            TimeZoneInfo.ConvertTimeFromUtc(booking.StartUtc, _timeZone);

        private string Link(string path) => $"{_notifications.SiteUrl.TrimEnd('/')}/{path}";

        /// <summary>At most one empty line in a row, nothing trailing.</summary>
        private static string Tidy(string text)
        {
            var lines = text.Replace("\r\n", "\n").Split('\n').Select(line => line.TrimEnd());
            var result = new List<string>();
            foreach (var line in lines)
            {
                if (line.Length == 0 && (result.Count == 0 || result[^1].Length == 0))
                    continue;
                result.Add(line);
            }

            return string.Join('\n', result).Trim();
        }
    }
}
