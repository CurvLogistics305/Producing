using ProducingAPI.Core.Domain.Entities.BusinessEntity;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities
{
    public class VendorRepository(ApplicationDbContext context) : BaseRepository<Vendor>(context), IVendorRepository
    {
    }
}
//REMOVE IF YOU SEE THIS COMMENT