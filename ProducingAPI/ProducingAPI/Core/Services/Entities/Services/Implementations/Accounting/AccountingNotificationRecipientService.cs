using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.NotificationRecipients;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Accounting;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Accounting;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Accounting;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.Accounting
{
    public class AccountingNotificationRecipientService(
        IAccountingNotificationRecipientRepository repository)
        : IAccountingNotificationRecipientService
    {
        private readonly IAccountingNotificationRecipientRepository _repository = repository;

        public async Task<List<GetAccountingNotificationRecipientDto>> GetAllAsync()
        {
            var recipients = await _repository.GetAllAsync();

            return [.. recipients.Select(r => new GetAccountingNotificationRecipientDto
            {
                RecipientId = r.RecipientId,
                Email = r.Email,
                DisplayName = r.DisplayName,
                UserId = r.UserId,
                IsActive = r.IsActive,
                CreatedAt = r.CreatedAt
            })];
        }

        public async Task<int> CreateAsync(CreateAccountingNotificationRecipientDto dto)
        {
            var entity = new AccountingNotificationRecipient
            {
                Email = dto.Email.Trim().ToLowerInvariant(),
                DisplayName = dto.DisplayName?.Trim(),
                UserId = dto.UserId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            return await _repository.AddAsync(entity);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task<List<string>> GetActiveEmailsAsync()
        {
            return await _repository.GetActiveEmailsAsync();
        }
    }
}
