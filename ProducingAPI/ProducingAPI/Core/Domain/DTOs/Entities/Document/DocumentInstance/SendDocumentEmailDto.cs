namespace ProducingAPI.Core.Domain.DTOs.Entities.Document.DocumentInstance
{
    public class SendDocumentEmailDto
    {
        public List<string> ToEmails { get; set; } = [];
        public List<string> CcEmails { get; set; } = [];
        public string Message { get; set; } = string.Empty;
        public string? ReplyToEmail { get; set; }
    }
}
