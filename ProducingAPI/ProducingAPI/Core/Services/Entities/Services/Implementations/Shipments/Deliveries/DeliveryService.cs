using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Deliveries;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Deliveries;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Deliveries;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Deliveries;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.Shipments.Deliveries
{
    public class DeliveryService(IDeliveryRepository deliveryRepository) : IDeliveryService
    {
        private readonly IDeliveryRepository _deliveryRepository = deliveryRepository;

        public async Task<GetDeliveryDto> GetDeliveryByIdAsync(int deliveryId)
        {
            var delivery = await _deliveryRepository.GetByIdAsync(deliveryId);

            return delivery == null
                ? throw new Exception("Delivery not found")
                : new GetDeliveryDto
                {
                    DeliveryId = delivery.DeliveryId,
                    LocationId = delivery.LocationId,
                    PlannedDateTime = delivery.PlannedDateTime,
                    ActualArrival = delivery.ActualArrival
                };
        }

        public async Task<List<GetDeliveryDto>> GetAllDeliveriesAsync()
        {
            var deliveries = await _deliveryRepository.GetAllAsync();

            return [.. deliveries.Select(d => new GetDeliveryDto
            {
                DeliveryId = d.DeliveryId,
                LocationId = d.LocationId,
                PlannedDateTime = d.PlannedDateTime,
                ActualArrival = d.ActualArrival
            })];
        }

        public async Task<int> CreateDeliveryAsync(CreateDeliveryDto deliveryDto)
        {
            var delivery = new Delivery
            {
                LocationId = deliveryDto.LocationId,
                PlannedDateTime = deliveryDto.PlannedDateTime,
                ActualArrival = deliveryDto.ActualArrival
            };

            await _deliveryRepository.AddAsync(delivery);

            return delivery.DeliveryId;
        }

        public async Task UpdateDeliveryAsync(int deliveryId, UpdateDeliveryDto deliveryDto)
        {
            var delivery = await _deliveryRepository.GetByIdAsync(deliveryId) ??
                throw new Exception("Delivery not found");

            delivery.LocationId = deliveryDto.LocationId;
            delivery.PlannedDateTime = deliveryDto.PlannedDateTime;
            delivery.ActualArrival = deliveryDto.ActualArrival;

            await _deliveryRepository.UpdateAsync(delivery);
        }

        public async Task DeleteDeliveryAsync(int deliveryId)
        {
            await _deliveryRepository.DeleteAsync(deliveryId);
        }
    }
}