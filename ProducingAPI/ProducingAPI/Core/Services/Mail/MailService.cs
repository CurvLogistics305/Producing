using System.Text;
using System.Text.Json;

namespace ProducingAPI.Core.Services.Mail
{
    public class MailService(IConfiguration configuration, IHttpClientFactory httpClientFactory) : IMailService
    {
        public async Task SendEmailAsync(string email, string subject, string message, string? replyTo = null)
        {
            var apiKey = configuration["Email:ApiKey"];
            var from = configuration["Email:From"];
            var fromName = configuration["Email:FromName"] ?? "CurvProducing";

            await SendBrevoAsync(apiKey!, new
            {
                sender = new { name = fromName, email = from },
                to = new[] { new { email } },
                replyTo = string.IsNullOrWhiteSpace(replyTo) ? null : new { email = replyTo },
                subject,
                htmlContent = message
            });
        }

        public async Task SendEmailWithAttachmentAsync(string email, string subject, string htmlContent, string attachmentBase64Content, string attachmentName, string? replyTo = null)
        {
            var apiKey = configuration["Email:ApiKey"];
            var from = configuration["Email:From"];
            var fromName = configuration["Email:FromName"] ?? "CurvProducing";

            await SendBrevoAsync(apiKey!, new
            {
                sender = new { name = fromName, email = from },
                to = new[] { new { email } },
                replyTo = string.IsNullOrWhiteSpace(replyTo) ? null : new { email = replyTo },
                subject,
                htmlContent,
                attachment = new[]
                {
                    new { content = attachmentBase64Content, name = attachmentName }
                }
            });
        }

        public async Task SendEmailToManyAsync(IEnumerable<string> toEmails, IEnumerable<string>? ccEmails, string subject, string htmlContent, string attachmentBase64Content, string attachmentName, string? replyTo = null)
        {
            var apiKey = configuration["Email:ApiKey"];
            var from = configuration["Email:From"];
            var fromName = configuration["Email:FromName"] ?? "CurvProducing";

            var cc = ccEmails?.Any() == true ? ccEmails.Select(e => new { email = e }).ToArray() : null;

            await SendBrevoAsync(apiKey!, new
            {
                sender = new { name = fromName, email = from },
                to = toEmails.Select(e => new { email = e }).ToArray(),
                cc,
                replyTo = string.IsNullOrWhiteSpace(replyTo) ? null : new { email = replyTo },
                subject,
                htmlContent,
                attachment = new[] { new { content = attachmentBase64Content, name = attachmentName } }
            });
        }

        public async Task SendEmailToManyAsync(IEnumerable<string> toEmails, IEnumerable<string>? ccEmails, string subject, string htmlContent, string? replyTo = null)
        {
            var apiKey = configuration["Email:ApiKey"];
            var from = configuration["Email:From"];
            var fromName = configuration["Email:FromName"] ?? "CurvProducing";

            var cc = ccEmails?.Any() == true ? ccEmails.Select(e => new { email = e }).ToArray() : null;

            await SendBrevoAsync(apiKey!, new
            {
                sender = new { name = fromName, email = from },
                to = toEmails.Select(e => new { email = e }).ToArray(),
                cc,
                replyTo = string.IsNullOrWhiteSpace(replyTo) ? null : new { email = replyTo },
                subject,
                htmlContent
            });
        }

        private async Task SendBrevoAsync(string apiKey, object payload)
        {
            var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions { DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull });
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var client = httpClientFactory.CreateClient("Brevo");
            client.DefaultRequestHeaders.Add("api-key", apiKey);

            var response = await client.PostAsync("https://api.brevo.com/v3/smtp/email", content);
            response.EnsureSuccessStatusCode();
        }
    }
}
