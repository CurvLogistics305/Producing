namespace ProducingAPI.Core.Domain.DTOs.Entities.Accounting.NotificationRecipients
{
    public class GetAccountingNotificationRecipientDto
    {
        public int RecipientId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? DisplayName { get; set; }
        public string? UserId { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
