using System.Globalization;
using DinoCars.Domain.Listings;
using Microsoft.Extensions.Localization;

namespace DinoCars.Web.Helpers
{
    /// <summary>
    /// How listing data is shown. One place, so every page shows it the same way.
    /// Numbers follow the page's language (all Belgian cultures, so always in euro); the labels are Dutch
    /// and pages pass their translator (<c>T</c>) to show them in the visitor's language.
    /// </summary>
    public static class ListingFormat
    {
        private const double HorsepowerPerKw = 1.35962;

        public static string Price(decimal price) => price.ToString("C0", CultureInfo.CurrentCulture);

        public static string Mileage(int kilometers) => $"{kilometers.ToString("N0", CultureInfo.CurrentCulture)} km";

        /// <summary>"135 kW (184 pk)": Belgian buyers think in pk, the registration papers say kW.</summary>
        public static string Power(int kw, IStringLocalizer? translate = null) =>
            $"{kw} kW ({Math.Round(kw * HorsepowerPerKw)} {Translate("pk", translate)})";

        public static string FuelLabel(FuelType fuelType) => fuelType switch
        {
            FuelType.Petrol => "Benzine",
            FuelType.Diesel => "Diesel",
            FuelType.Hybrid => "Hybride",
            FuelType.PlugInHybrid => "Plug-in hybride",
            FuelType.Electric => "Elektrisch",
            FuelType.Lpg => "LPG",
            _ => "Andere"
        };

        public static string TransmissionLabel(Transmission transmission) => transmission switch
        {
            Transmission.Automatic => "Automaat",
            _ => "Manueel"
        };

        public static string StatusLabel(ListingStatus status) => status switch
        {
            ListingStatus.Draft => "Concept",
            ListingStatus.ForSale => "Te koop",
            ListingStatus.Reserved => "Gereserveerd",
            ListingStatus.Sold => "Verkocht",
            _ => status.ToString()
        };

        /// <summary>"2019 · 120.000 km · Diesel · Automaat"</summary>
        public static string Summary(int year, int mileage, FuelType fuelType, Transmission transmission, IStringLocalizer? translate = null) =>
            $"{year} · {Mileage(mileage)} · {Translate(FuelLabel(fuelType), translate)} · {Translate(TransmissionLabel(transmission), translate)}";

        private static string Translate(string dutch, IStringLocalizer? translate) => translate is null ? dutch : translate[dutch].Value;

        /// <summary>Relative URL of a car's public page, e.g. "occasies/k3f9x2ab/bmw-320d-2018".</summary>
        public static string Url(string reference, string slug) => $"occasies/{reference}/{slug}";
    }
}
