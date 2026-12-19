namespace DinoCars.Web.Helpers
{
    public static class GarageInfo
    {
        public const string Name = "Dino Cars";
        public const string Phone = "+32 491 88 88 24";
        public const string PhoneLink = "tel:+32491888824";
        public const string Email = "hawar.dino@gmail.com";

        public const string Street = "Kolmenstraat 1227";
        public const string PostalCode = "3570";
        public const string City = "Alken";
        public const string Address = Street + ", " + PostalCode + " " + City;
        public const string MapsLink = "https://www.google.com/maps/search/?api=1&query=Kolmenstraat+1227+3570+Alken";

        /// <summary>
        /// Company number (ondernemingsnummer), e.g. "BE 0123.456.789". Shown in the privacy statement;
        /// Belgian law expects it on a business website. Fill in before launch (see docs/DEPLOYMENT.md).
        /// </summary>
        public const string CompanyNumber = "";
    }
}
