using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.ContactInfo;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities.ContactInfo
{
    public class EmailRepository(ApplicationDbContext context) : BaseRepository<Email>(context), IEmailRepository
    {
        public async Task<List<Email>> GetEmailsByContactInfoIdAsync(int contactInfoId)
        {
            return await _context.Emails
                .Where(e => e.ContactInfoId == contactInfoId)
                .ToListAsync();
        }

        public async Task<List<Email>> GetEmailsByCustomerIdAsync(int customerId)
        {
            return await _context.Emails
                .Where(a => a.CustomerId == customerId)
                .ToListAsync();
        }

        public async Task<List<Email>> GetEmailsByCarrierIdAsync(int carrierId)
        {
            return await _context.Emails
                .Where(a => a.CarrierId == carrierId)
                .ToListAsync();
        }
    }
}
