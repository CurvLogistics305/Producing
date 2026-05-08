using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Deliveries.DeliveryDates;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Deliveries;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Deliveries;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Deliveries;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments.Deliveries
{
    public class DeliveryDateService(IDeliveryDateRepository deliveryDateRepository,
        IDeliveryService deliveryService) : IDeliveryDateService
    {
        private readonly IDeliveryDateRepository _deliveryDateRepository = deliveryDateRepository;
        private readonly IDeliveryService _deliveryService = deliveryService;

        public async Task<GetDeliveryDateDto> GetDeliveryDateByIdAsync(int deliveryDateId)
        {
            var deliveryDate = await _deliveryDateRepository.GetByIdAsync(deliveryDateId);

            return deliveryDate == null
                ? throw new Exception("DeliveryDate not found")
                : new GetDeliveryDateDto
                {
                    DeliveryDateId = deliveryDate.DeliveryDateId,
                    Date = deliveryDate.Date,
                    TimeZone = deliveryDate.TimeZone,
                    HasTime = deliveryDate.HasTime,
                    DeliveryId = deliveryDate.DeliveryId
                    //Delivery = new GetDeliveryDto
                    //{
                    //    DeliveryId = deliveryDate.Delivery.DeliveryId,
                    //    Location = deliveryDate.Delivery.Location,
                    //    PlannedDateTime = deliveryDate.Delivery.PlannedDateTime,
                    //    ActualArrival = deliveryDate.Delivery.ActualArrival
                    //}
                };
        }

        public async Task<List<GetDeliveryDateDto>> GetAllDeliveryDatesAsync()
        {
            var deliveryDates = await _deliveryDateRepository.GetAllAsync();

            return deliveryDates.Select(dd => new GetDeliveryDateDto
            {
                DeliveryDateId = dd.DeliveryDateId,
                Date = dd.Date,
                TimeZone = dd.TimeZone,
                HasTime = dd.HasTime,
                DeliveryId = dd.DeliveryId
                //Delivery = new GetDeliveryDto
                //{
                //    DeliveryId = dd.Delivery.DeliveryId,
                //    Location = dd.Delivery.Location,
                //    PlannedDateTime = dd.Delivery.PlannedDateTime,
                //    ActualArrival = dd.Delivery.ActualArrival
                //}
            }).ToList();
        }

        public async Task CreateDeliveryDateAsync(CreateDeliveryDateDto deliveryDateDto)
        {
            var delivery = await _deliveryService.GetDeliveryByIdAsync(deliveryDateDto.DeliveryId) ??
                throw new Exception("Delivery not found");

            var deliveryDate = new DeliveryDate
            {
                Date = deliveryDateDto.Date,
                TimeZone = deliveryDateDto.TimeZone,
                HasTime = deliveryDateDto.HasTime,
                DeliveryId = deliveryDateDto.DeliveryId
            };

            await _deliveryDateRepository.AddAsync(deliveryDate);
        }

        public async Task UpdateDeliveryDateAsync(int deliveryDateId, UpdateDeliveryDateDto deliveryDateDto)
        {
            var deliveryDate = await _deliveryDateRepository.GetByIdAsync(deliveryDateId) ??
                throw new Exception("DeliveryDate not found");

            var delivery = await _deliveryService.GetDeliveryByIdAsync(deliveryDateDto.DeliveryId) ??
                throw new Exception("Delivery not found");

            deliveryDate.Date = deliveryDateDto.Date;
            deliveryDate.TimeZone = deliveryDateDto.TimeZone;
            deliveryDate.HasTime = deliveryDateDto.HasTime;
            deliveryDate.DeliveryId = deliveryDateDto.DeliveryId;

            await _deliveryDateRepository.UpdateAsync(deliveryDate);
        }

        public async Task DeleteDeliveryDateAsync(int deliveryDateId)
        {
            await _deliveryDateRepository.DeleteAsync(deliveryDateId);
        }
    }
}
