using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.ShipmentAttribute;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments
{
    public interface IShipmentAttributeService
    {
        Task<int> CreateShipmentAttributeAsync(CreateShipmentAttributeDto shipmentAttributeDto);
        Task DeleteShipmentAttributeAsync(int shipmentAttributeId);
        Task<List<GetShipmentAttributeDto>> GetAllShipmentAttributesAsync();
        Task<GetShipmentAttributeDto> GetShipmentAttributeByIdAsync(int shipmentAttributeId);
        Task UpdateShipmentAttributeAsync(int shipmentAttributeId, UpdateShipmentAttributeDto shipmentAttributeDto);
    }
}
