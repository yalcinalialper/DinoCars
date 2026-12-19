using Microsoft.AspNetCore.Identity;

namespace DinoCars.Infrastructure.Identity
{
    /// <summary>Dutch versions of the ASP.NET Core Identity messages that staff can see (passwords, login, codes).</summary>
    public sealed class DutchIdentityErrorDescriber : IdentityErrorDescriber
    {
        public override IdentityError DefaultError() =>
            Error(nameof(DefaultError), "Er ging iets mis. Probeer het opnieuw.");

        public override IdentityError ConcurrencyFailure() =>
            Error(nameof(ConcurrencyFailure), "Uw account werd intussen gewijzigd. Vernieuw de pagina en probeer opnieuw.");

        public override IdentityError PasswordMismatch() =>
            Error(nameof(PasswordMismatch), "Het huidige wachtwoord klopt niet.");

        public override IdentityError InvalidToken() =>
            Error(nameof(InvalidToken), "Deze code is ongeldig of verlopen.");

        public override IdentityError RecoveryCodeRedemptionFailed() =>
            Error(nameof(RecoveryCodeRedemptionFailed), "Deze herstelcode is ongeldig of al gebruikt.");

        public override IdentityError UserLockoutNotEnabled() =>
            Error(nameof(UserLockoutNotEnabled), "Vergrendelen is niet ingeschakeld voor dit account.");

        public override IdentityError PasswordTooShort(int length) =>
            Error(nameof(PasswordTooShort), $"Het wachtwoord moet minstens {length} tekens lang zijn.");

        public override IdentityError PasswordRequiresUniqueChars(int uniqueChars) =>
            Error(nameof(PasswordRequiresUniqueChars), $"Het wachtwoord moet minstens {uniqueChars} verschillende tekens bevatten.");

        public override IdentityError PasswordRequiresNonAlphanumeric() =>
            Error(nameof(PasswordRequiresNonAlphanumeric), "Het wachtwoord moet minstens één leesteken of symbool bevatten (bv. ! of -).");

        public override IdentityError PasswordRequiresDigit() =>
            Error(nameof(PasswordRequiresDigit), "Het wachtwoord moet minstens één cijfer bevatten.");

        public override IdentityError PasswordRequiresLower() =>
            Error(nameof(PasswordRequiresLower), "Het wachtwoord moet minstens één kleine letter bevatten.");

        public override IdentityError PasswordRequiresUpper() =>
            Error(nameof(PasswordRequiresUpper), "Het wachtwoord moet minstens één hoofdletter bevatten.");

        private static IdentityError Error(string code, string description) => new() { Code = code, Description = description };
    }
}
