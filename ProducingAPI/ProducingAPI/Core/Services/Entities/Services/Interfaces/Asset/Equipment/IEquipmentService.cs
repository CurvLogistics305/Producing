using ProducingAPI.Core.Domain.DTOs.Entities.Asset.Equipment;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Asset.Equipment
{
    public interface IEquipmentService
    {
        Task<int> CreateEquipmentAsync(CreateEquipmentDto equipmentDto);
        Task DeleteEquipmentAsync(int equipmentId);
        Task<List<GetEquipmentDto>> GetAllEquipmentsAsync();
        Task<GetEquipmentDto> GetEquipmentByIdAsync(int equipmentId);
        Task UpdateEquipmentAsync(int equipmentId, UpdateEquipmentDto equipmentDto);
    }
}
