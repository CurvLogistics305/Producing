using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;
using EquipmentEntity = ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets.Equipments.Equipment;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Asset.Equipment
{
    public interface IEquipmentRepository : IBaseRepository<EquipmentEntity>
    {
    }
}
