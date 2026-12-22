using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
using Microsoft.AspNetCore.DataProtection;

namespace DinoCars.Web.Reviews
{
    /// <summary>
    /// Turns a reviewer's Google photo URL into a link on this site. The token in the link is that URL,
    /// encrypted and signed with ASP.NET Core Data Protection and valid for a day: the avatar endpoint only
    /// downloads URLs this site handed out, so nobody can use it as an open proxy.
    /// </summary>
    public sealed class ReviewAvatarLinks(IDataProtectionProvider dataProtection)
    {
        public const string Path = "/reviews/avatar";
        public const string TokenParameter = "t";

        private static readonly TimeSpan Lifetime = TimeSpan.FromDays(1);

        private readonly ITimeLimitedDataProtector _protector = dataProtection
            .CreateProtector("DinoCars.Web.Reviews.Avatar.v1")
            .ToTimeLimitedDataProtector();

        /// <summary>Relative link (the site uses &lt;base href="/"&gt;) to the photo served by this site.</summary>
        public string Create(string photoUrl) =>
            $"{Path.TrimStart('/')}?{TokenParameter}={Uri.EscapeDataString(_protector.Protect(photoUrl, Lifetime))}";

        /// <summary>The photo URL inside a token; false for a forged, changed or expired token.</summary>
        public bool TryReadPhotoUrl(string? token, [NotNullWhen(true)] out string? photoUrl)
        {
            photoUrl = null;
            if (string.IsNullOrEmpty(token))
                return false;

            try
            {
                photoUrl = _protector.Unprotect(token, out _);
                return true;
            }
            catch (CryptographicException)
            {
                return false;
            }
        }
    }
}
