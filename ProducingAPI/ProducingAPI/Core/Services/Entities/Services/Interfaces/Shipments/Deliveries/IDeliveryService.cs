using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Deliveries;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Deliveries
{
    public interface IDeliveryService
    {
        Task<int> CreateDeliveryAsync(CreateDeliveryDto deliveryDto);
        Task DeleteDeliveryAsync(int deliveryId);
        Task<List<GetDeliveryDto>> GetAllDeliveriesAsync();
        Task<GetDeliveryDto> GetDeliveryByIdAsync(int deliveryId);
        Task UpdateDeliveryAsync(int deliveryId, UpdateDeliveryDto deliveryDto);
    }
}
