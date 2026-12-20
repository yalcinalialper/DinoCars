namespace DinoCars.Infrastructure.GoogleReviews
{
    /// <summary>Recognises the common web image formats by their first bytes ("magic numbers").</summary>
    internal static class ImageSignature
    {
        private static ReadOnlySpan<byte> Jpeg => [0xFF, 0xD8, 0xFF];
        private static ReadOnlySpan<byte> Png => [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
        private static ReadOnlySpan<byte> Gif => "GIF8"u8;
        private static ReadOnlySpan<byte> Riff => "RIFF"u8;
        private static ReadOnlySpan<byte> Webp => "WEBP"u8;

        /// <summary>The MIME type of the image, or null when the bytes aren't a JPEG, PNG, GIF or WebP.</summary>
        public static string? Detect(ReadOnlySpan<byte> content)
        {
            if (content.StartsWith(Jpeg)) return "image/jpeg";
            if (content.StartsWith(Png)) return "image/png";
            if (content.StartsWith(Gif)) return "image/gif";
            if (content.Length >= 12 && content.StartsWith(Riff) && content[8..12].SequenceEqual(Webp)) return "image/webp";
            return null;
        }
    }
}
