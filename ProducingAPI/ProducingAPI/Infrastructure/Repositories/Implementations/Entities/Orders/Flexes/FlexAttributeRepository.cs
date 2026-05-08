using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders.Flexes;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Orders.Flexes;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Orders.Flexes
{
    public class FlexAttributeRepository(ApplicationDbContext context) : BaseRepository<FlexAttribute>(context), IFlexAttributeRepository
    {
    }
}
