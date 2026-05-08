using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.ContactInfo;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities.ContactInfo
{
    public class AddressRepository(ApplicationDbContext context) : BaseRepository<Address>(context), IAddressRepository
    {
        public async Task<List<Address>> GetAddressesByContactInfoIdAsync(int contactInfoId)
        {
            return await _context.Addresses
                .Where(a => a.ContactInfoId == contactInfoId)
                .ToListAsync();
        }

        public async Task<List<Address>> GetAddressesByCustomerIdAsync(int customerId)
        {
            return await _context.Addresses
                .Where(a => a.CustomerId == customerId)
                .ToListAsync();
        }

        public async Task<List<Address>> GetAddressesByCarrierIdAsync(int carrierId)
        {
            return await _context.Addresses
                .Where(a => a.CarrierId == carrierId)
                .ToListAsync();
        }
    }
}
