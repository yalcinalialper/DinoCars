namespace DinoCars.AppLogic.Notifications
{
    public sealed class NotificationOptions
    {
        public const string SectionName = "Notifications";

        /// <summary>Where the garage receives "new booking / new quote request" e-mails. Empty = no e-mails.</summary>
        public string? StaffEmail { get; set; }

        /// <summary>Public address of the site (e.g. https://www.dinocars.be), for the links in e-mails.</summary>
        public string SiteUrl { get; set; } = "https://localhost";
    }
}
