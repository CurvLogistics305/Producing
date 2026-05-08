namespace ProducingAPI.Core.Services.Mail
{
    public interface IMailService
    {
        Task SendEmailAsync(string email, string subject, string message, string? replyTo = null);
        Task SendEmailWithAttachmentAsync(string email, string subject, string htmlContent, string attachmentBase64Content, string attachmentName, string? replyTo = null);
        Task SendEmailToManyAsync(IEnumerable<string> toEmails, IEnumerable<string>? ccEmails, string subject, string htmlContent, string attachmentBase64Content, string attachmentName, string? replyTo = null);
        Task SendEmailToManyAsync(IEnumerable<string> toEmails, IEnumerable<string>? ccEmails, string subject, string htmlContent, string? replyTo = null);
    }
}
