using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes.RateRange;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Routes;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Routes;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments.Routes
{
    public class RateRangeService(IRateRangeRepository rateRangeRepository, IRateRangeTypeService rateRangeTypeService) : IRateRangeService
    {
        private readonly IRateRangeRepository _rateRangeRepository = rateRangeRepository;
        private readonly IRateRangeTypeService _rateRangeTypeService = rateRangeTypeService;

        public async Task<GetRateRangeDto> GetRateRangeByIdAsync(int rateRangeId)
        {
            var rateRange = await _rateRangeRepository.GetByIdAsync(rateRangeId);

            return rateRange == null
                ? throw new Exception("RateRange not found")
                : new GetRateRangeDto
                {
                    RateRangeId = rateRange.RateRangeId,
                    Min = rateRange.Min,
                    Max = rateRange.Max,
                    RateRangeTypeIds = rateRange.RateRangeTypes?.Select(rt => rt.RateRangeTypeId).ToList() ?? new List<int>()
                };
        }

        public async Task<List<GetRateRangeDto>> GetAllRateRangesAsync()
        {
            var rateRanges = await _rateRangeRepository.GetAllAsync();

            return rateRanges.Select(rr => new GetRateRangeDto
            {
                RateRangeId = rr.RateRangeId,
                Min = rr.Min,
                Max = rr.Max,
                RateRangeTypeIds = rr.RateRangeTypes?.Select(rt => rt.RateRangeTypeId).ToList() ?? new List<int>()
            }).ToList();
        }

        public async Task<int> CreateRateRangeAsync(CreateRateRangeDto rateRangeDto)
        {
            var rateRange = new RateRange
            {
                Min = rateRangeDto.Min,
                Max = rateRangeDto.Max,
                RateRangeTypes = new List<RateRangeType>()
            };

            foreach (var rateRangeTypeId in rateRangeDto.RateRangeTypeIds)
            {
                var rateRangeType = await _rateRangeTypeService.GetRateRangeTypeByIdAsync(rateRangeTypeId);
                if (rateRangeType != null)
                    rateRange.RateRangeTypes.Add(new RateRangeType
                    {
                        RateRangeTypeId = rateRangeType.RateRangeTypeId,
                        RateRangeValue = rateRangeType.RateRangeValue,
                        RateRangeId = rateRange.RateRangeId // ensure consistency in relationships
                    });
            }

            await _rateRangeRepository.AddAsync(rateRange);
            return rateRange.RateRangeId;
        }

        public async Task UpdateRateRangeAsync(int rateRangeId, UpdateRateRangeDto rateRangeDto)
        {
            var rateRange = await _rateRangeRepository.GetByIdAsync(rateRangeId) ??
                throw new Exception("RateRange not found");

            rateRange.Min = rateRangeDto.Min;
            rateRange.Max = rateRangeDto.Max;

            // Update only the association with existing RateRangeTypes
            var existingRateRangeTypes = await _rateRangeTypeService.GetAllRateRangeTypesAsync();
            rateRange.RateRangeTypes = existingRateRangeTypes
                .Where(rt => rateRangeDto.RateRangeTypeIds.Contains(rt.RateRangeTypeId))
                .Select(rt => new RateRangeType
                {
                    RateRangeTypeId = rt.RateRangeTypeId,
                    RateRangeValue = rt.RateRangeValue,
                    RateRangeId = rateRange.RateRangeId
                }).ToList();

            await _rateRangeRepository.UpdateAsync(rateRange);
        }

        public async Task DeleteRateRangeAsync(int rateRangeId)
        {
            await _rateRangeRepository.DeleteAsync(rateRangeId);
        }
    }
}
