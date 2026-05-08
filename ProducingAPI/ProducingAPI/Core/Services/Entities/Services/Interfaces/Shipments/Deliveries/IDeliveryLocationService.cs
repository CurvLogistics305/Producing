using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Deliveries.DeliveryLocations;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Deliveries
{
    public interface IDeliveryLocationService
    {
        Task CreateDeliveryLocationAsync(CreateDeliveryLocationDto deliveryLocationDto);
        Task DeleteDeliveryLocationAsync(int deliveryLocationId);
        Task<List<GetDeliveryLocationDto>> GetAllDeliveryLocationsAsync();
        Task<GetDeliveryLocationDto> GetDeliveryLocationByIdAsync(int deliveryLocationId);
        Task UpdateDeliveryLocationAsync(int deliveryLocationId, UpdateDeliveryLocationDto deliveryLocationDto);
    }
}
