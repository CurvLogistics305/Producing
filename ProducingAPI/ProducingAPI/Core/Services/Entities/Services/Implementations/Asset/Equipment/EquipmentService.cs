using ProducingAPI.Core.Domain.DTOs.Entities.Asset.Equipment;
using ProducingAPI.Core.Services.Entities.Interfaces.Asset.Equipment;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Asset.Equipment;

namespace ProducingAPI.Core.Services.Entities.Implementations.Asset.Equipment
{
    public class EquipmentService(IEquipmentRepository equipmentRepository) : IEquipmentService
    {
        private readonly IEquipmentRepository _equipmentRepository = equipmentRepository;

        public async Task<List<GetEquipmentDto>> GetAllEquipmentsAsync()
        {
            var equipments = await _equipmentRepository.GetAllAsync();
            return [.. equipments.Select(e => new GetEquipmentDto
            {
                EquipmentId = e.EquipmentId,
                EquipmentType = e.EquipmentType,
                Qty = e.Qty,
                Size = e.Size,
                EquipmentAttributeId = e.EquipmentAttributeId
            })];
        }

        public async Task<GetEquipmentDto> GetEquipmentByIdAsync(int equipmentId)
        {
            var equipment = await _equipmentRepository.GetByIdAsync(equipmentId) ??
                            throw new Exception("Equipment not found");

            return new GetEquipmentDto
            {
                EquipmentId = equipment.EquipmentId,
                EquipmentType = equipment.EquipmentType,
                Qty = equipment.Qty,
                Size = equipment.Size,
                EquipmentAttributeId = equipment.EquipmentAttributeId
            };
        }

        public async Task<int> CreateEquipmentAsync(CreateEquipmentDto equipmentDto)
        {
            var equipment = new ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets.Equipments.Equipment
            {
                EquipmentType = equipmentDto.EquipmentType,
                Qty = equipmentDto.Qty,
                Size = equipmentDto.Size,
                EquipmentAttributeId = equipmentDto.EquipmentAttributeId
            };

            await _equipmentRepository.AddAsync(equipment);

            return equipment.EquipmentId;
        }

        public async Task UpdateEquipmentAsync(int equipmentId, UpdateEquipmentDto equipmentDto)
        {
            var equipment = await _equipmentRepository.GetByIdAsync(equipmentId) ??
                            throw new Exception("Equipment not found");

            equipment.EquipmentType = equipmentDto.EquipmentType;
            equipment.Qty = equipmentDto.Qty;
            equipment.Size = equipmentDto.Size;
            equipment.EquipmentAttributeId = equipmentDto.EquipmentAttributeId;

            await _equipmentRepository.UpdateAsync(equipment);
        }

        public async Task DeleteEquipmentAsync(int equipmentId)
        {
            await _equipmentRepository.DeleteAsync(equipmentId);
        }
    }
}
