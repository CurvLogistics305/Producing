using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.ShipmentStartDate;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Dates;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Dates;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Dates;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments.Dates
{
    public class ShipmentStartDateService(IShipmentStartDateRepository shipmentStartDateRepository) : IShipmentStartDateService
    {
        private readonly IShipmentStartDateRepository _shipmentStartDateRepository = shipmentStartDateRepository;

        public async Task<GetShipmentStartDateDto> GetShipmentStartDateByIdAsync(int shipmentStartDateId)
        {
            var shipmentStartDate = await _shipmentStartDateRepository.GetByIdAsync(shipmentStartDateId);

            return shipmentStartDate == null
                ? throw new Exception("ShipmentStartDate not found")
                : new GetShipmentStartDateDto
                {
                    ShipmentStartDateId = shipmentStartDate.ShipmentStartDateId,
                    Type = shipmentStartDate.Type,
                    Date = shipmentStartDate.Date,
                    TimeZone = shipmentStartDate.TimeZone
                };
        }

        public async Task<List<GetShipmentStartDateDto>> GetAllShipmentStartDatesAsync()
        {
            var shipmentStartDates = await _shipmentStartDateRepository.GetAllAsync();

            return [.. shipmentStartDates.Select(sd => new GetShipmentStartDateDto
            {
                ShipmentStartDateId = sd.ShipmentStartDateId,
                Type = sd.Type,
                Date = sd.Date,
                TimeZone = sd.TimeZone
            })];
        }

        public async Task<int> CreateShipmentStartDateAsync(CreateShipmentStartDateDto shipmentStartDateDto)
        {
            var shipmentStartDate = new ShipmentStartDate
            {
                Type = shipmentStartDateDto.Type,
                Date = shipmentStartDateDto.Date,
                TimeZone = shipmentStartDateDto.TimeZone
            };

            await _shipmentStartDateRepository.AddAsync(shipmentStartDate);

            return shipmentStartDate.ShipmentStartDateId;
        }

        public async Task UpdateShipmentStartDateAsync(int shipmentStartDateId, UpdateShipmentStartDateDto shipmentStartDateDto)
        {
            var shipmentStartDate = await _shipmentStartDateRepository.GetByIdAsync(shipmentStartDateId) ??
                throw new Exception("ShipmentStartDate not found");

            shipmentStartDate.Type = shipmentStartDateDto.Type;
            shipmentStartDate.Date = shipmentStartDateDto.Date;
            shipmentStartDate.TimeZone = shipmentStartDateDto.TimeZone;

            await _shipmentStartDateRepository.UpdateAsync(shipmentStartDate);
        }

        public async Task DeleteShipmentStartDateAsync(int shipmentStartDateId)
        {
            await _shipmentStartDateRepository.DeleteAsync(shipmentStartDateId);
        }
    }
}
