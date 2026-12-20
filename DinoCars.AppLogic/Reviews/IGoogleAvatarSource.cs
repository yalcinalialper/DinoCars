namespace DinoCars.AppLogic.Reviews
{
    /// <summary>
    /// Downloads a reviewer's profile photo from Google, so the site can serve it itself: the visitor's
    /// browser never contacts Google (no IP address to a third party) and the CSP keeps img-src to 'self'.
    /// </summary>
    public interface IGoogleAvatarSource
    {
        /// <summary>The photo, or null when the URL isn't a Google profile photo or the download fails.</summary>
        Task<ReviewAvatar?> GetAsync(string photoUrl, CancellationToken cancellationToken);
    }

    /// <summary>A downloaded profile photo.</summary>
    public sealed record ReviewAvatar(byte[] Content, string ContentType);
}
