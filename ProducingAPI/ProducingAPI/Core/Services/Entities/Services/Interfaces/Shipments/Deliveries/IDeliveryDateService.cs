using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Deliveries.DeliveryDates;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Deliveries
{
    public interface IDeliveryDateService
    {
        Task CreateDeliveryDateAsync(CreateDeliveryDateDto deliveryDateDto);
        Task DeleteDeliveryDateAsync(int deliveryDateId);
        Task<List<GetDeliveryDateDto>> GetAllDeliveryDatesAsync();
        Task<GetDeliveryDateDto> GetDeliveryDateByIdAsync(int deliveryDateId);
        Task UpdateDeliveryDateAsync(int deliveryDateId, UpdateDeliveryDateDto deliveryDateDto);
    }
}
