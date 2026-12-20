namespace DinoCars.Infrastructure.Email
{
    public sealed class EmailOptions
    {
        public const string SectionName = "Email";

        /// <summary>Brevo API key. Secret: only in user secrets / Azure settings, never in appsettings.json.</summary>
        public string? BrevoApiKey { get; set; }

        /// <summary>A sender address verified in Brevo, e.g. website@dinocars.be.</summary>
        public string SenderEmail { get; set; } = "";

        public string SenderName { get; set; } = "Website Dino Cars";

        internal bool IsBrevoConfigured => !string.IsNullOrWhiteSpace(BrevoApiKey);
    }
}
