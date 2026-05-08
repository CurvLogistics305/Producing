using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;
using LtlSSW = ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders.LtlShipmentServiceWrapper.LtlShipmentServiceWrapper;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Orders.LtlShipmentServiceWrapper
{
    public interface ILtlShipmentServiceWrapperRepository : IBaseRepository<LtlSSW>
    {
    }
}
