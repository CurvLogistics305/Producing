using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;
using AssetEntity = ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets.Asset;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Asset
{
    public interface IAssetRepository : IBaseRepository<AssetEntity>
    {
    }
}
