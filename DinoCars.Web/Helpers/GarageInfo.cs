namespace DinoCars.Web.Helpers
{
    public static class GarageInfo
    {
        public const string Name = "Dino Cars";
        public const string Phone = "+32 491 88 88 24";
        public const string PhoneLink = "tel:+32491888824";
        public const string Email = "hawar.dino@gmail.com";

        public const string FacebookLink = "https://www.facebook.com/share/1CkuP9yeuK/";
        public const string InstagramLink = "https://www.instagram.com/dino_carss/";

        public const string Street = "Kolmenstraat 1227";
        public const string PostalCode = "3570";
        public const string City = "Alken";
        public const string Address = Street + ", " + PostalCode + " " + City;
        public const string MapsLink = "https://www.google.com/maps/search/?api=1&query=Kolmenstraat+1227+3570+Alken";

        /// <summary>
        /// Company and VAT number (ondernemingsnummer = btw-nummer), from the KBO. Belgian law requires a
        /// business website to show it; it's in the footer and the privacy statement.
        /// </summary>
        public const string CompanyNumber = "BE 1007.395.775";

        /// <summary>
        /// Dino Cars is a sole proprietorship (eenmanszaak): legally, the owner is the business.
        /// The privacy statement names him as the one responsible for customer data.
        /// </summary>
        public const string LegalOwner = "Hawar Dino";
    }
}
