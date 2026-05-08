using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Accounting;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Accounting;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Accounting
{
    public class AccountingNotificationRecipientRepository(ApplicationDbContext context)
        : IAccountingNotificationRecipientRepository
    {
        private readonly ApplicationDbContext _context = context;

        public async Task<List<AccountingNotificationRecipient>> GetAllAsync()
        {
            return await _context.AccountingNotificationRecipients
                .OrderBy(r => r.DisplayName ?? r.Email)
                .ToListAsync();
        }

        public async Task<List<string>> GetActiveEmailsAsync()
        {
            return await _context.AccountingNotificationRecipients
                .Where(r => r.IsActive)
                .Select(r => r.Email)
                .ToListAsync();
        }

        public async Task<AccountingNotificationRecipient?> GetByIdAsync(int id)
        {
            return await _context.AccountingNotificationRecipients
                .FirstOrDefaultAsync(r => r.RecipientId == id);
        }

        public async Task<int> AddAsync(AccountingNotificationRecipient entity)
        {
            _context.AccountingNotificationRecipients.Add(entity);
            await _context.SaveChangesAsync();
            return entity.RecipientId;
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.AccountingNotificationRecipients
                .FirstOrDefaultAsync(r => r.RecipientId == id)
                ?? throw new Exception("Recipient not found");

            _context.AccountingNotificationRecipients.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
