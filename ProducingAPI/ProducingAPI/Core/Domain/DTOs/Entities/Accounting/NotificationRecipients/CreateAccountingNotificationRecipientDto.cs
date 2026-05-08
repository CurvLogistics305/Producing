using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Accounting.NotificationRecipients
{
    public class CreateAccountingNotificationRecipientDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string? DisplayName { get; set; }

        public string? UserId { get; set; }
    }
}
