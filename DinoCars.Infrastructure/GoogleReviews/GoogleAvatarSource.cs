using DinoCars.AppLogic.Reviews;
using Microsoft.Extensions.Logging;

namespace DinoCars.Infrastructure.GoogleReviews
{
    /// <summary>
    /// Downloads a reviewer's profile photo from googleusercontent.com, nothing else: other hosts,
    /// redirects, big files and anything that isn't really a JPEG, PNG, GIF or WebP are refused.
    /// </summary>
    internal sealed class GoogleAvatarSource(IHttpClientFactory httpClientFactory, ILogger<GoogleAvatarSource> logger) : IGoogleAvatarSource
    {
        public const string HttpClientName = "GoogleAvatars";

        /// <summary>Profile photos are a few KB; the HTTP client refuses anything bigger than this.</summary>
        public const int MaxBytes = 256 * 1024;

        public async Task<ReviewAvatar?> GetAsync(string photoUrl, CancellationToken cancellationToken)
        {
            if (!GoogleUrls.IsAvatar(photoUrl, out var uri))
                return null;

            try
            {
                var client = httpClientFactory.CreateClient(HttpClientName);
                using var response = await client.GetAsync(uri, cancellationToken);

                if (!response.IsSuccessStatusCode)
                    return null;

                var content = await response.Content.ReadAsByteArrayAsync(cancellationToken);

                // The type comes from the bytes themselves, not from what the server claims.
                var contentType = ImageSignature.Detect(content);
                return contentType is null ? null : new ReviewAvatar(content, contentType);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
            {
                logger.LogDebug(exception, "Couldn't download a Google profile photo.");
                return null;
            }
        }
    }
}
