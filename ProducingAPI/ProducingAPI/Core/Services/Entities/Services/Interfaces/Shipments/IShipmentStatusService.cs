using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.ShipmentStatus;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments
{
    public interface IShipmentStatusService
    {
        Task<int> CreateShipmentStatusAsync(CreateShipmentStatusDto shipmentStatusDto);
        Task DeleteShipmentStatusAsync(int shipmentStatusId);
        Task<List<GetShipmentStatusDto>> GetAllShipmentStatusesAsync();
        Task<GetShipmentStatusDto> GetShipmentStatusByIdAsync(int shipmentStatusId);
        Task UpdateShipmentStatusAsync(int shipmentStatusId, UpdateShipmentStatusDto shipmentStatusDto);
    }
}
