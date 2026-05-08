using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Asset.Equipment;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;
using EquipmentEntity = ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets.Equipments.Equipment;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Assets.Equipment
{
    public class EquipmentRepository(ApplicationDbContext context) : BaseRepository<EquipmentEntity>(context), IEquipmentRepository
    {
    }
}
