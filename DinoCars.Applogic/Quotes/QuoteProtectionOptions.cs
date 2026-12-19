namespace DinoCars.AppLogic.Quotes
{
    /// <summary>Limits that stop spam or pranks from flooding the garage with fake quote requests.</summary>
    public sealed class QuoteProtectionOptions
    {
        public const string SectionName = "QuoteProtection";

        /// <summary>How many unanswered requests one phone number may have at once.</summary>
        public int MaxOpenRequestsPerPhone { get; set; } = 3;

        /// <summary>How many requests the whole site accepts per hour, from all visitors together.</summary>
        public int MaxRequestsPerHour { get; set; } = 10;
    }
}
