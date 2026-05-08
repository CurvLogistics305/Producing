using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Hold;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;
using ProducingAPI.Core.Services.Entities.Implementations.Shipments.Dates;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Dates;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments
{
    public class HoldService(IHoldRepository holdRepository, IShipmentStartDateService shipmentStartDateService) : IHoldService
    {
        private readonly IHoldRepository _holdRepository = holdRepository;
        private readonly IShipmentStartDateService _shipmentStartDateService = shipmentStartDateService;

        public async Task<GetHoldDto> GetHoldByIdAsync(string holdId)
        {
            var hold = await _holdRepository.GetByIdAsync(holdId);

            return hold == null
                ? throw new Exception("Hold not found")
                : new GetHoldDto
                {
                    HoldId = hold.HoldId,
                    SourceId = hold.SourceId,
                    AmountDue = hold.AmountDue,
                    Type = hold.Type,
                    Category = hold.Category,
                    Currency = hold.Currency,
                    CreatedAtShipmentDateId = hold.CreatedAtId,
                    ResolvedAtShipmentDateId = hold.ResolvedAtId
                };
        }

        public async Task<List<GetHoldDto>> GetAllHoldsAsync()
        {
            var holds = await _holdRepository.GetAllAsync();

            return [.. holds.Select(h => new GetHoldDto
            {
                HoldId = h.HoldId,
                SourceId = h.SourceId,
                AmountDue = h.AmountDue,
                Type = h.Type,
                Category = h.Category,
                Currency = h.Currency,
                CreatedAtShipmentDateId = h.CreatedAtId,
                ResolvedAtShipmentDateId = h.ResolvedAtId
            })];
        }

        public async Task<string> CreateHoldAsync(CreateHoldDto holdDto)
        {
            var createdAtDate = await _shipmentStartDateService.GetShipmentStartDateByIdAsync(holdDto.CreatedAtShipmentDateId);

            _ = holdDto.ResolvedAtShipmentDateId != 0
                ? await _shipmentStartDateService.GetShipmentStartDateByIdAsync(holdDto.ResolvedAtShipmentDateId)
                : null;

            if (createdAtDate == null) throw new Exception("CreatedAt ShipmentDate not found");

            var hold = new Hold
            {
                HoldId = holdDto.HoldId,
                SourceId = holdDto.SourceId,
                AmountDue = holdDto.AmountDue,
                Type = holdDto.Type,
                Category = holdDto.Category,
                Currency = holdDto.Currency,
                CreatedAtId = holdDto.CreatedAtShipmentDateId,
                ResolvedAtId = (int)(holdDto.ResolvedAtShipmentDateId != 0 ? holdDto.ResolvedAtShipmentDateId : (int?)null)
            };

            await _holdRepository.AddAsync(hold);

            return hold.HoldId;
        }

        public async Task UpdateHoldAsync(string holdId, UpdateHoldDto holdDto)
        {
            var hold = await _holdRepository.GetByIdAsync(holdId) ??
                throw new Exception("Hold not found");

            var createdAtDate = await _shipmentStartDateService.GetShipmentStartDateByIdAsync(holdDto.CreatedAtShipmentDateId);

            _ = holdDto.ResolvedAtShipmentDateId != 0
                ? await _shipmentStartDateService.GetShipmentStartDateByIdAsync(holdDto.ResolvedAtShipmentDateId)
                : null;

            if (createdAtDate == null) throw new Exception("CreatedAt ShipmentDate not found");

            hold.SourceId = holdDto.SourceId;
            hold.AmountDue = holdDto.AmountDue;
            hold.Type = holdDto.Type;
            hold.Category = holdDto.Category;
            hold.Currency = holdDto.Currency;
            hold.CreatedAtId = holdDto.CreatedAtShipmentDateId;
            hold.ResolvedAtId = (int)(holdDto.ResolvedAtShipmentDateId != 0 ? holdDto.ResolvedAtShipmentDateId : (int?)null);

            await _holdRepository.UpdateAsync(hold);
        }

        public async Task DeleteHoldAsync(string holdId)
        {
            await _holdRepository.DeleteAsync(holdId);
        }
    }
}
