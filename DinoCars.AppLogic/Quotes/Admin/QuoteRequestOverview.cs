using DinoCars.Domain.Quotes;

namespace DinoCars.AppLogic.Quotes.Admin
{
    /// <summary>One quote request as the back office shows it. Times are in the garage's time zone.</summary>
    public sealed record QuoteRequestOverview(
        Guid Id,
        QuoteRequestStatus Status,
        DateTime CreatedLocal,
        string CustomerName,
        string FirstName,
        string Phone,
        string Email,
        string Vehicle,
        int Year,
        string LicensePlate,
        string Vin,
        int Mileage,
        string Description,
        string? StaffNote,
        string Language);
}
