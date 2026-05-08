using ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets.Vehicle;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Asset.Vehicles;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Assets.Vehicles
{
    public class VehicleInfoRepository(ApplicationDbContext context) : BaseRepository<VehicleInfo>(context), IVehicleInfoRepository
    {
    }
}
