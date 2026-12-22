namespace DinoCars.Domain.Quotes
{
    /// <summary>What a customer fills in when asking for a quote, and the language of the page they used.</summary>
    public sealed record QuoteRequestDetails(
        string FirstName,
        string LastName,
        string Phone,
        string Email,
        string Make,
        string Model,
        int Year,
        string LicensePlate,
        string Vin,
        int Mileage,
        string Description,
        string? Language = null);
}
