using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Shipments
{
    public class ModeInfoRepository(ApplicationDbContext context) : BaseRepository<ModeInfo>(context), IModeInfoRepository
    {
    }
}
