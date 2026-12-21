using DinoCars.Domain;
using DinoCars.Domain.Common;

namespace DinoCars.AppLogic.Notifications
{
    /// <summary>What a customer e-mail about their appointment needs to know.</summary>
    /// <param name="Email">The customer's address; null when they didn't give one (then nothing is sent).</param>
    /// <param name="AccessToken">Secret part of the link to their appointment page (/afspraak/{token}).</param>
    /// <param name="Language">The language they booked in; the e-mail and its links use it.</param>
    public sealed record BookingEmailDetails(
        string? Email,
        string FirstName,
        DateTime StartUtc,
        string Vehicle,
        IReadOnlyList<string> ServiceNames,
        string AccessToken,
        string Language)
    {
        /// <summary>
        /// From a reservation with its vehicle and services. Pass the customer when the vehicle was just created
        /// (its Customer navigation is only filled in when loaded from the database).
        /// </summary>
        public static BookingEmailDetails From(Reservation reservation, Customer? customer = null)
        {
            ArgumentNullException.ThrowIfNull(reservation);
            var vehicle = reservation.Vehicle;
            customer ??= vehicle.Customer;
            var plate = LicensePlateFormat.Display(vehicle.LicensePlate);

            return new BookingEmailDetails(
                customer.Email,
                customer.FirstName,
                reservation.StartUtc,
                string.IsNullOrWhiteSpace(plate) ? $"{vehicle.Make} {vehicle.Model}" : $"{vehicle.Make} {vehicle.Model} ({plate})",
                reservation.Services.Select(service => service.ServiceType.Name).ToList(),
                reservation.AccessToken,
                reservation.Language);
        }
    }
}
