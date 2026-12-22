using System.Globalization;
using DinoCars.AppLogic.Availability;
using DinoCars.AppLogic.Localization;
using DinoCars.AppLogic.Reviews;
using DinoCars.Domain.Common;
using Microsoft.Extensions.Options;

namespace DinoCars.AppLogic.Notifications
{
    /// <summary>
    /// Short, polite e-mails to the customer about their appointment, in the language they booked in.
    /// Plain text (Arabic also gets a right-to-left HTML version), sent only when the customer gave an
    /// e-mail address; "Reply" goes to the garage's own address.
    /// Every sentence is a Dutch key in <see cref="AppText"/>.
    /// </summary>
    internal sealed class CustomerNotifier(
        IEmailOutbox outbox,
        IOptions<NotificationOptions> notificationOptions,
        IOptions<GarageContactOptions> garageOptions,
        IOptions<WorkshopOptions> workshopOptions) : ICustomerNotifier
    {
        private const string ContactUs =
            "of neem contact met ons op: bel of stuur een WhatsApp naar {0}, of antwoord op deze e-mail.";

        private readonly NotificationOptions _notifications = notificationOptions.Value;
        private readonly GarageContactOptions _garage = garageOptions.Value;
        private readonly TimeZoneInfo _timeZone = TimeZoneInfo.FindSystemTimeZoneById(workshopOptions.Value.TimeZoneId);

        public void BookingReceived(BookingEmailDetails booking) =>
            Send(booking, text => new Email(
                Subject: text.Format("We hebben uw afspraakaanvraag ontvangen – {0}", text.ShortDate),
                Intro:
                [
                    text.Get("Bedankt voor uw aanvraag. We bekijken onze planning en bevestigen uw afspraak zo snel mogelijk."),
                    text.Get("U krijgt daarover nog een e-mail.")
                ],
                ShowDetails: true,
                Closing:
                [
                    text.Format("Wilt u nog iets wijzigen of heeft u een vraag? Bel of stuur een WhatsApp naar {0}, of antwoord op deze e-mail.", _garage.Phone)
                ]));

        public void BookingConfirmed(BookingEmailDetails booking) =>
            Send(booking, text => new Email(
                Subject: text.Format("Uw afspraak bij {0} is bevestigd – {1}", _garage.Name, text.ShortDate),
                Intro: [text.Get("Goed nieuws: uw afspraak is bevestigd. We kijken ernaar uit u te zien.")],
                ShowDetails: true,
                Closing:
                [
                    text.Format("Kunt u toch niet komen? Laat het ons zo snel mogelijk weten: bel of stuur een WhatsApp naar {0}, of antwoord op deze e-mail.", _garage.Phone)
                ]));

        public void BookingDeclined(BookingEmailDetails booking) =>
            Send(booking, text => new Email(
                Subject: text.Format("Uw afspraakaanvraag bij {0} – {1}", _garage.Name, text.ShortDate),
                Intro:
                [
                    text.Format("Helaas kunnen we uw afspraak op {0} niet bevestigen.", text.LongDate),
                    text.Get("Onze planning laat het op dat moment niet toe.")
                ],
                ShowDetails: false,
                Closing:
                [
                    text.Format("Kies gerust een ander moment via {0}", text.Link("afspraak")),
                    text.Format(ContactUs, _garage.Phone)
                ]));

        public void BookingCancelled(BookingEmailDetails booking) =>
            Send(booking, text => new Email(
                Subject: text.Format("Uw afspraak bij {0} is geannuleerd – {1}", _garage.Name, text.ShortDate),
                Intro: [text.Format("Uw afspraak op {0} is geannuleerd.", text.LongDate)],
                ShowDetails: false,
                Closing:
                [
                    text.Format("Was dit niet de bedoeling, of wilt u een nieuwe afspraak? Maak er een via {0}", text.Link("afspraak")),
                    text.Format(ContactUs, _garage.Phone)
                ]));

        public void VisitCompleted(BookingEmailDetails booking) =>
            Send(booking, text => new Email(
                Subject: text.Format("Bedankt voor uw bezoek aan {0}", _garage.Name),
                Intro:
                [
                    text.Get("Bedankt voor uw vertrouwen. We hopen dat alles naar wens is met uw wagen."),
                    "",
                    text.Get("Wilt u uw ervaring delen op Google? Het duurt maar een minuutje en helpt andere bestuurders een goede garage te vinden:"),
                    text.Link(IGoogleReviewLink.SitePath)
                ],
                ShowDetails: false,
                Closing:
                [
                    text.Format("Is er toch iets niet in orde? Bel of stuur een WhatsApp naar {0}, of antwoord op deze e-mail. Dan kijken we er meteen naar.", _garage.Phone),
                    "",
                    text.Get("We vragen dit maar één keer.")
                ]));

        private void Send(BookingEmailDetails booking, Func<EmailText, Email> compose)
        {
            ArgumentNullException.ThrowIfNull(booking);
            if (string.IsNullOrWhiteSpace(booking.Email))
                return; // the customer didn't give an e-mail address

            var text = new EmailText(booking, SiteLanguages.Culture(booking.Language), _timeZone, _notifications.SiteUrl);
            var email = compose(text);

            var details = email.ShowDetails
                ? $"""

                    {text.Get("Wanneer:")} {text.LongDate}
                    {text.Get("Wagen:")} {booking.Vehicle}
                    {text.Get("Diensten:")} {string.Join(text.Get(", "), booking.ServiceNames.Select(text.ServiceName))}
                    {text.Get("Adres:")} {_garage.Address}
                    {text.Get("Route:")} {_garage.MapsLink}

                    {text.Get("Uw afspraak bekijken:")} {text.Link($"afspraak/{booking.AccessToken}")}
                    """
                : string.Empty;

            var body = $"""
                {text.Format("Beste {0},", booking.FirstName)}

                {string.Join('\n', email.Intro)}
                {details}

                {string.Join('\n', email.Closing)}

                {text.Get("Met vriendelijke groeten,")}
                {_garage.Name}
                {_garage.Address} · {_garage.Phone}
                """;

            // Replies go to the garage. Without a garage address configured, they'd go nowhere: send none then.
            var replyTo = string.IsNullOrWhiteSpace(_notifications.StaffEmail) ? null : _notifications.StaffEmail.Trim();

            outbox.Queue(new EmailMessage(booking.Email.Trim(), email.Subject, Tidy(body), replyTo)
            {
                RightToLeft = SiteLanguages.IsRightToLeft(booking.Language)
            });
        }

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

        private sealed record Email(string Subject, IReadOnlyList<string> Intro, bool ShowDetails, IReadOnlyList<string> Closing);

        /// <summary>Texts, dates and links for one e-mail, in the customer's language.</summary>
        private sealed class EmailText(BookingEmailDetails booking, CultureInfo culture, TimeZoneInfo timeZone, string siteUrl)
        {
            private DateTime Start => TimeZoneInfo.ConvertTimeFromUtc(booking.StartUtc, timeZone);

            public string ShortDate => Start.ToString(Get("ddd d MMM 'om' HH:mm"), culture);

            public string LongDate => Start.ToString(Get("dddd d MMMM yyyy 'om' HH:mm"), culture);

            public string Get(string dutch) => AppText.Get(dutch, culture);

            public string Format(string dutchFormat, params object?[] args) => AppText.Format(culture, dutchFormat, args);

            public string ServiceName(string dutchName) => AppText.ServiceName(dutchName, culture);

            /// <summary>A page of the website in the customer's language: ".../afspraak" or ".../en/afspraak".</summary>
            public string Link(string path)
            {
                var language = SiteLanguages.Normalize(booking.Language);
                var prefix = language == SiteLanguages.Default ? "" : $"/{language}";
                return $"{siteUrl.TrimEnd('/')}{prefix}/{path}";
            }
        }
    }
}
