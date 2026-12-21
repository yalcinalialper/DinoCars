namespace DinoCars.AppLogic.Notifications
{
    /// <summary>
    /// The garage's contact details for customer e-mails. Filled from the site's GarageInfo at startup,
    /// so there is one source of truth for name, phone and address.
    /// </summary>
    public sealed class GarageContactOptions
    {
        public string Name { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        /// <summary>One line, e.g. "Kolmenstraat 1227, 3570 Alken".</summary>
        public string Address { get; set; } = string.Empty;

        /// <summary>Opens the route in Google Maps.</summary>
        public string MapsLink { get; set; } = string.Empty;
    }
}
