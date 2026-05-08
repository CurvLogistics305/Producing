using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;
using Route = ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes.Route;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Routes
{
    public interface IRouteRepository : IBaseRepository<Route>
    {
    }
}
