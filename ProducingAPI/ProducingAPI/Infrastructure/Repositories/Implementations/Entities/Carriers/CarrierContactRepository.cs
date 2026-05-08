using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Carriers;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Carriers;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Carriers
{
    public class CarrierContactRepository(ApplicationDbContext context) : BaseRepository<CarrierContact>(context), ICarrierContactRepository
    {
        public async Task<List<CarrierContact>> GetByCarrierIdAsync(int carrierId)
        {
            return await _context.CarrierContacts
                .Include(cc => cc.ContactInfo)
                .Where(cc => cc.CarrierId == carrierId)
                .ToListAsync();
        }
    }
}
