using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Shipments
{
    public class ShipmentStatusRepository : BaseRepository<ShipmentStatus>, IShipmentStatusRepository
    {
        public ShipmentStatusRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
