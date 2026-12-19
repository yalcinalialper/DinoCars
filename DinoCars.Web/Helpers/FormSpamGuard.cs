namespace DinoCars.Web.Helpers
{
    /// <summary>
    /// Cheap bot detection for public forms, without annoying real visitors (no CAPTCHA):
    /// bots fill in the hidden honeypot field, or send the form within a few seconds.
    /// Create one per form when it is shown.
    /// </summary>
    public sealed class FormSpamGuard
    {
        /// <summary>A neutral message on purpose: it tells a bot nothing about why it failed.</summary>
        public const string RejectionMessage = "Er ging iets mis bij het versturen. Probeer het opnieuw of bel ons even.";

        private static readonly TimeSpan MinimumTimeToFillIn = TimeSpan.FromSeconds(3);

        private readonly DateTime _shownAtUtc = DateTime.UtcNow;

        public bool LooksLikeBot(string? honeypotValue) =>
            !string.IsNullOrEmpty(honeypotValue) || DateTime.UtcNow - _shownAtUtc < MinimumTimeToFillIn;
    }
}
