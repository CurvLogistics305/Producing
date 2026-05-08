using ProducingAPI.Core.Domain.Entities.BusinessEntity.Accounting;

namespace ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Accounting
{
    public interface IAccountingNotificationRecipientRepository
    {
        Task<List<AccountingNotificationRecipient>> GetAllAsync();
        Task<List<string>> GetActiveEmailsAsync();
        Task<AccountingNotificationRecipient?> GetByIdAsync(int id);
        Task<int> AddAsync(AccountingNotificationRecipient entity);
        Task DeleteAsync(int id);
    }
}
