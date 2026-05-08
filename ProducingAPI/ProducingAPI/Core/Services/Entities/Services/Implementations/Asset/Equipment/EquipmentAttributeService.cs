using ProducingAPI.Core.Domain.DTOs.Entities.Asset.Equipment.EquipmentAttribute;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets.Equipments;
using ProducingAPI.Core.Services.Entities.Interfaces.Asset.Equipment;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Asset.Equipment;

namespace ProducingAPI.Core.Services.Entities.Implementations.Asset.Equipment
{
    public class EquipmentAttributeService(IEquipmentAttributeRepository equipmentAttributeRepository) : IEquipmentAttributeService
    {
        private readonly IEquipmentAttributeRepository _equipmentAttributeRepository = equipmentAttributeRepository;

        public async Task<List<GetEquipmentAttributeDto>> GetAllEquipmentAttributesAsync()
        {
            var attributes = await _equipmentAttributeRepository.GetAllAsync();

            return [.. attributes.Select(attr => new GetEquipmentAttributeDto
            {
                EquipmentAttributeId = attr.EquipmentAttributeId,
                Description = attr.Description,
                Active = attr.Active,
                WeightId = attr.WeightId,
                TemperatureId = attr.TemperatureId
            })];
        }

        public async Task<GetEquipmentAttributeDto> GetEquipmentAttributeByIdAsync(int attributeId)
        {
            var attribute = await _equipmentAttributeRepository.GetByIdAsync(attributeId) ??
                            throw new Exception("Equipment Attribute not found");

            return new GetEquipmentAttributeDto
            {
                EquipmentAttributeId = attribute.EquipmentAttributeId,
                Description = attribute.Description,
                Active = attribute.Active,
                WeightId = attribute.WeightId,
                TemperatureId = attribute.TemperatureId
            };
        }

        public async Task<int> CreateEquipmentAttributeAsync(CreateEquipmentAttributeDto attributeDto)
        {
            var attribute = new EquipmentAttribute
            {
                Description = attributeDto.Description,
                Active = attributeDto.Active,
                WeightId = attributeDto.WeightId,
                TemperatureId = attributeDto.TemperatureId
            };

            await _equipmentAttributeRepository.AddAsync(attribute);

            return attribute.EquipmentAttributeId;
        }

        public async Task UpdateEquipmentAttributeAsync(int attributeId, UpdateEquipmentAttributeDto attributeDto)
        {
            var attribute = await _equipmentAttributeRepository.GetByIdAsync(attributeId) ??
                            throw new Exception("Equipment Attribute not found");

            attribute.Description = attributeDto.Description;
            attribute.Active = attributeDto.Active;
            attribute.WeightId = attributeDto.WeightId;
            attribute.TemperatureId = attributeDto.TemperatureId;

            await _equipmentAttributeRepository.UpdateAsync(attribute);
        }

        public async Task DeleteEquipmentAttributeAsync(int attributeId)
        {
            await _equipmentAttributeRepository.DeleteAsync(attributeId);
        }
    }
}
