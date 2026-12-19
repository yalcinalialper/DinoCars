using QRCoder;

namespace DinoCars.Web.Helpers
{
    /// <summary>Draws a QR code as inline SVG on the server: no JavaScript, no outside service sees the content.</summary>
    public static class QrCodeSvg
    {
        private const int PixelsPerModule = 8;
        private const string DarkColor = "#121212";
        private const string LightColor = "#ffffff";

        public static string Create(string text)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(text);

            using var data = QRCodeGenerator.GenerateQrCode(text, QRCodeGenerator.ECCLevel.Q);
            using var svg = new SvgQRCode(data);

            // ViewBox sizing: the code scales with its container instead of having a fixed pixel size.
            return svg.GetGraphic(PixelsPerModule, DarkColor, LightColor, drawQuietZones: true, SvgQRCode.SizingMode.ViewBoxAttribute);
        }
    }
}
