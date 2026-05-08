using ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Offers;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Offers
{
    public class OwnerRequestRepository(ApplicationDbContext context) : BaseRepository<OwnerRequest>(context), IOwnerRequestRepository
    {
    }
}
