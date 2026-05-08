using ProducingAPI.Core.Domain.DTOs.Entities.Asset.Equipment.EquipmentAttribute;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Asset.Equipment
{
    public interface IEquipmentAttributeService
    {
        Task<int> CreateEquipmentAttributeAsync(CreateEquipmentAttributeDto attributeDto);
        Task DeleteEquipmentAttributeAsync(int attributeId);
        Task<List<GetEquipmentAttributeDto>> GetAllEquipmentAttributesAsync();
        Task<GetEquipmentAttributeDto> GetEquipmentAttributeByIdAsync(int attributeId);
        Task UpdateEquipmentAttributeAsync(int attributeId, UpdateEquipmentAttributeDto attributeDto);
    }
}
