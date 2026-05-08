using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Orders;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Orders
{
    public class DirectionRepository(ApplicationDbContext context) : BaseRepository<Direction>(context), IDirectionRepository
    {
    }
}
