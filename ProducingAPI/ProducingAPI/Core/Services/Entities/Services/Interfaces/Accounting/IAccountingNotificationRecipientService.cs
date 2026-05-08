using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.NotificationRecipients;

namespace ProducingAPI.Core.Services.Entities.Services.Interfaces.Accounting
{
    public interface IAccountingNotificationRecipientService
    {
        Task<List<GetAccountingNotificationRecipientDto>> GetAllAsync();
        Task<int> CreateAsync(CreateAccountingNotificationRecipientDto dto);
        Task DeleteAsync(int id);
        Task<List<string>> GetActiveEmailsAsync();
    }
}
