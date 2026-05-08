using ProducingAPI.Core.Domain.DTOs.Entities.Shipments;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments
{
    public interface IShipmentService
    {
        Task<int> CreateShipmentAsync(CreateShipmentDto shipmentDto);
        Task DeleteShipmentAsync(int shipmentId);
        Task<List<GetShipmentDto>> GetAllShipmentsAsync();
        Task<GetShipmentDto> GetShipmentByIdAsync(int shipmentId);
        Task UpdateShipmentAsync(int shipmentId, UpdateShipmentDto shipmentDto);
    }
}
