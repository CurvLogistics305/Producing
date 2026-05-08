using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.ShipmentLocationTracking;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments
{
    public interface IShipmentLocationTrackingService
    {
        Task<int> CreateShipmentLocationTrackingAsync(CreateShipmentLocationTrackingDto shipmentLocationTrackingDto);
        Task DeleteShipmentLocationTrackingAsync(int shipmentLocationTrackingId);
        Task<List<GetShipmentLocationTrackingDto>> GetAllShipmentLocationTrackingsAsync();
        Task<GetShipmentLocationTrackingDto> GetShipmentLocationTrackingByIdAsync(int shipmentLocationTrackingId);
        Task UpdateShipmentLocationTrackingAsync(int shipmentLocationTrackingId, UpdateShipmentLocationTrackingDto shipmentLocationTrackingDto);
    }
}
