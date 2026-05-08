using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.ShipmentEndDate;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Dates;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Dates;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Dates;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments.Dates
{
    public class ShipmentEndDateService(IShipmentEndDateRepository shipmentEndDateRepository) : IShipmentEndDateService
    {
        private readonly IShipmentEndDateRepository _shipmentEndDateRepository = shipmentEndDateRepository;

        public async Task<GetShipmentEndDateDto> GetShipmentEndDateByIdAsync(int shipmentEndDateId)
        {
            var shipmentEndDate = await _shipmentEndDateRepository.GetByIdAsync(shipmentEndDateId);
            return shipmentEndDate == null
                ? throw new Exception("ShipmentEndDate not found")
                : new GetShipmentEndDateDto
                {
                    ShipmentEndDateId = shipmentEndDate.ShipmentEndDateId,
                    Flex = shipmentEndDate.Flex,
                    Date = shipmentEndDate.Date,
                    TimeZone = shipmentEndDate.TimeZone
                };
        }

        public async Task<List<GetShipmentEndDateDto>> GetAllShipmentEndDatesAsync()
        {
            var shipmentEndDates = await _shipmentEndDateRepository.GetAllAsync();

            return shipmentEndDates.Select(sed => new GetShipmentEndDateDto
            {
                ShipmentEndDateId = sed.ShipmentEndDateId,
                Flex = sed.Flex,
                Date = sed.Date,
                TimeZone = sed.TimeZone
            }).ToList();
        }

        public async Task CreateShipmentEndDateAsync(CreateShipmentEndDateDto shipmentEndDateDto)
        {
            var shipmentEndDate = new ShipmentEndDate
            {
                Flex = shipmentEndDateDto.Flex,
                Date = shipmentEndDateDto.Date,
                TimeZone = shipmentEndDateDto.TimeZone
            };

            await _shipmentEndDateRepository.AddAsync(shipmentEndDate);
        }

        public async Task UpdateShipmentEndDateAsync(int shipmentEndDateId, UpdateShipmentEndDateDto shipmentEndDateDto)
        {
            var shipmentEndDate = await _shipmentEndDateRepository.GetByIdAsync(shipmentEndDateId) ??
                throw new Exception("ShipmentEndDate not found");

            shipmentEndDate.Flex = shipmentEndDateDto.Flex;
            shipmentEndDate.Date = shipmentEndDateDto.Date;
            shipmentEndDate.TimeZone = shipmentEndDateDto.TimeZone;

            await _shipmentEndDateRepository.UpdateAsync(shipmentEndDate);
        }

        public async Task DeleteShipmentEndDateAsync(int shipmentEndDateId)
        {
            await _shipmentEndDateRepository.DeleteAsync(shipmentEndDateId);
        }
    }
}
