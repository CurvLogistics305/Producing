using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.ShipmentAttribute;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;
using ProducingAPI.Core.Services.Entities.Implementations.Shipments.Dates;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Dates;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments
{
    public class ShipmentAttributeService(IShipmentAttributeRepository shipmentAttributeRepository, IShipmentStartDateService shipmentStartDateService) : IShipmentAttributeService
    {
        private readonly IShipmentAttributeRepository _shipmentAttributeRepository = shipmentAttributeRepository;
        private readonly IShipmentStartDateService _shipmentStartDateService = shipmentStartDateService;

        public async Task<GetShipmentAttributeDto> GetShipmentAttributeByIdAsync(int shipmentAttributeId)
        {
            var shipmentAttribute = await _shipmentAttributeRepository.GetByIdAsync(shipmentAttributeId);

            return shipmentAttribute == null
                ? throw new Exception("ShipmentAttribute not found")
                : new GetShipmentAttributeDto
                {
                    ShipmentAttributeId = shipmentAttribute.ShipmentAttributeId,
                    ArrivalShipmentDateId = shipmentAttribute.ArrivalShipmentDateId,
                    DepartedShipmentDateId = shipmentAttribute.DepartedShipmentDateId
                };
        }

        public async Task<List<GetShipmentAttributeDto>> GetAllShipmentAttributesAsync()
        {
            var shipmentAttributes = await _shipmentAttributeRepository.GetAllAsync();

            return [.. shipmentAttributes.Select(sa => new GetShipmentAttributeDto
            {
                ShipmentAttributeId = sa.ShipmentAttributeId,
                ArrivalShipmentDateId = sa.ArrivalShipmentDateId,
                DepartedShipmentDateId = sa.DepartedShipmentDateId
            })];
        }

        public async Task<int> CreateShipmentAttributeAsync(CreateShipmentAttributeDto shipmentAttributeDto)
        {
            var arrivalShipmentDate = await _shipmentStartDateService.GetShipmentStartDateByIdAsync(shipmentAttributeDto.ArrivalShipmentDateId);
            var departedShipmentDate = await _shipmentStartDateService.GetShipmentStartDateByIdAsync(shipmentAttributeDto.DepartedShipmentDateId);

            if (arrivalShipmentDate == null || departedShipmentDate == null)
                throw new Exception("Related ShipmentDate entity not found");

            var shipmentAttribute = new ShipmentAttribute
            {
                ArrivalShipmentDateId = shipmentAttributeDto.ArrivalShipmentDateId,
                DepartedShipmentDateId = shipmentAttributeDto.DepartedShipmentDateId
            };

            await _shipmentAttributeRepository.AddAsync(shipmentAttribute);

            return shipmentAttribute.ShipmentAttributeId;
        }

        public async Task UpdateShipmentAttributeAsync(int shipmentAttributeId, UpdateShipmentAttributeDto shipmentAttributeDto)
        {
            var shipmentAttribute = await _shipmentAttributeRepository.GetByIdAsync(shipmentAttributeId) ??
                throw new Exception("ShipmentAttribute not found");

            var arrivalShipmentDate = await _shipmentStartDateService.GetShipmentStartDateByIdAsync(shipmentAttributeDto.ArrivalShipmentDateId);
            var departedShipmentDate = await _shipmentStartDateService.GetShipmentStartDateByIdAsync(shipmentAttributeDto.DepartedShipmentDateId);

            if (arrivalShipmentDate == null || departedShipmentDate == null)
                throw new Exception("Related ShipmentDate entity not found");

            shipmentAttribute.ArrivalShipmentDateId = shipmentAttributeDto.ArrivalShipmentDateId;
            shipmentAttribute.DepartedShipmentDateId = shipmentAttributeDto.DepartedShipmentDateId;

            await _shipmentAttributeRepository.UpdateAsync(shipmentAttribute);
        }

        public async Task DeleteShipmentAttributeAsync(int shipmentAttributeId)
        {
            await _shipmentAttributeRepository.DeleteAsync(shipmentAttributeId);
        }
    }
}
