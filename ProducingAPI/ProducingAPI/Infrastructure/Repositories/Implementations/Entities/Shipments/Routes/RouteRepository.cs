using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Routes;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;
using Route = ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes.Route;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Shipments.Routes
{
    public class RouteRepository(ApplicationDbContext context) : BaseRepository<Route>(context), IRouteRepository
    {
    }
}
