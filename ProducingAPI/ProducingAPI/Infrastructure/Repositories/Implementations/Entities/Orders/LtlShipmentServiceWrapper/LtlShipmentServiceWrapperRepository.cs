using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Orders.LtlShipmentServiceWrapper;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;
using LtlSSW = ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders.LtlShipmentServiceWrapper.LtlShipmentServiceWrapper;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Orders.LtlShipmentServiceWrapper
{
    public class LtlShipmentServiceWrapperRepository(ApplicationDbContext context) : BaseRepository<LtlSSW>(context), ILtlShipmentServiceWrapperRepository
    {
    }
}
