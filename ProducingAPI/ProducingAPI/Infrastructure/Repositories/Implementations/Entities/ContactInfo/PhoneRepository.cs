using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.ContactInfo;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities.ContactInfo
{
    public class PhoneRepository(ApplicationDbContext context) : BaseRepository<Phone>(context), IPhoneRepository
    {
        public async Task<List<Phone>> GetPhonesByContactInfoIdAsync(int contactInfoId)
        {
            return await _context.Phones
                .Where(p => p.ContactInfoId == contactInfoId)
                .ToListAsync();
        }

        public async Task<List<Phone>> GetPhonesByCustomerIdAsync(int customerId)
        {
            return await _context.Phones
                .Where(a => a.CustomerId == customerId)
                .ToListAsync();
        }

        public async Task<List<Phone>> GetPhonesByCarrierIdAsync(int carrierId)
        {
            return await _context.Phones
                .Where(a => a.CarrierId == carrierId)
                .ToListAsync();
        }
    }
}
