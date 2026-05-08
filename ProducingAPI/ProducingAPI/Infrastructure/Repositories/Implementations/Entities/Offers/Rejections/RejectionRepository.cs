using ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers.Rejections;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Offers.Rejections;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Offers.Rejections
{
    public class RejectionRepository(ApplicationDbContext context) : BaseRepository<Rejection>(context), IRejectionRepository
    {
    }
}
