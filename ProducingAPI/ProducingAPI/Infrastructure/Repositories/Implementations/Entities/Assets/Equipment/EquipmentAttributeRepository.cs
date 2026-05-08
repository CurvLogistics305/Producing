using ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets.Equipments;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Asset.Equipment;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Assets.Equipment
{
    public class EquipmentAttributeRepository(ApplicationDbContext context) : BaseRepository<EquipmentAttribute>(context), IEquipmentAttributeRepository
    {
    }
}
