using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Text.Json.Serialization;
using DinoCars.AppLogic.Notifications;
using Microsoft.Extensions.Options;

namespace DinoCars.Infrastructure.Email
{
    /// <summary>Sends e-mail through Brevo's transactional API (POST /v3/smtp/email).</summary>
    internal sealed partial class BrevoEmailTransport(IHttpClientFactory httpClientFactory, IOptions<EmailOptions> options) : IEmailTransport
    {
        public const string HttpClientName = "Brevo";

        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        private readonly EmailOptions _options = options.Value;

        public async Task SendAsync(EmailMessage message, CancellationToken cancellationToken)
        {
            var request = new BrevoEmailRequest(
                Sender: new BrevoContact(_options.SenderEmail, _options.SenderName),
                To: [new BrevoContact(message.To)],
                Subject: message.Subject,
                TextContent: message.TextBody,
                ReplyTo: message.ReplyTo is null ? null : new BrevoContact(message.ReplyTo),
                HtmlContent: message.RightToLeft ? RightToLeftHtml(message.TextBody) : null);

            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, "smtp/email")
            {
                Content = JsonContent.Create(request, options: JsonOptions)
            };
            httpRequest.Headers.Add("api-key", _options.BrevoApiKey);

            // A new client per send: the factory pools the connections and keeps DNS up to date.
            var client = httpClientFactory.CreateClient(HttpClientName);
            using var response = await client.SendAsync(httpRequest, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync(cancellationToken);
                throw new HttpRequestException(
                    $"Brevo answered {(int)response.StatusCode}: {Truncate(error, 300)}", null, response.StatusCode);
            }
        }

        /// <summary>The plain text, encoded, in a right-to-left block that keeps its line breaks. Links are clickable.</summary>
        private static string RightToLeftHtml(string text) =>
            "<!DOCTYPE html><html dir=\"rtl\"><head><meta charset=\"utf-8\"></head><body>" +
            "<div dir=\"rtl\" style=\"white-space:pre-wrap;text-align:right;font-family:Tahoma,Arial,sans-serif;font-size:15px;line-height:1.6\">" +
            Links().Replace(WebUtility.HtmlEncode(text), "<a dir=\"ltr\" href=\"$0\">$0</a>") +
            "</div></body></html>";

        [GeneratedRegex(@"https://[^\s<>""]+")]
        private static partial Regex Links();

        private static string Truncate(string text, int maxLength) =>
            text.Length <= maxLength ? text : text[..maxLength];

        private sealed record BrevoEmailRequest(
            BrevoContact Sender, IReadOnlyList<BrevoContact> To, string Subject, string TextContent, BrevoContact? ReplyTo,
            string? HtmlContent);

        private sealed record BrevoContact(string Email, string? Name = null);
    }
}
