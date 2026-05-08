using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes.RateRangeType;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Routes;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Routes;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments.Routes
{
    public class RateRangeTypeService(IRateRangeTypeRepository rateRangeTypeRepository) : IRateRangeTypeService
    {
        private readonly IRateRangeTypeRepository _rateRangeTypeRepository = rateRangeTypeRepository;

        public async Task<GetRateRangeTypeDto> GetRateRangeTypeByIdAsync(int rateRangeTypeId)
        {
            var rateRangeType = await _rateRangeTypeRepository.GetByIdAsync(rateRangeTypeId);

            return rateRangeType == null
                ? throw new Exception("RateRangeType not found")
                : new GetRateRangeTypeDto
                {
                    RateRangeTypeId = rateRangeType.RateRangeTypeId,
                    RateRangeValue = rateRangeType.RateRangeValue,
                    RateRangeId = rateRangeType.RateRangeId
                };
        }

        public async Task<List<GetRateRangeTypeDto>> GetAllRateRangeTypesAsync()
        {
            var rateRangeTypes = await _rateRangeTypeRepository.GetAllAsync();

            return rateRangeTypes.Select(rt => new GetRateRangeTypeDto
            {
                RateRangeTypeId = rt.RateRangeTypeId,
                RateRangeValue = rt.RateRangeValue,
                RateRangeId = rt.RateRangeId
            }).ToList();
        }

        public async Task<int> CreateRateRangeTypeAsync(CreateRateRangeTypeDto rateRangeTypeDto)
        {
            var rateRangeType = new RateRangeType
            {
                RateRangeValue = rateRangeTypeDto.RateRangeValue,
                RateRangeId = rateRangeTypeDto.RateRangeId
            };

            await _rateRangeTypeRepository.AddAsync(rateRangeType);

            return rateRangeType.RateRangeTypeId;
        }

        public async Task UpdateRateRangeTypeAsync(int rateRangeTypeId, UpdateRateRangeTypeDto rateRangeTypeDto)
        {
            var rateRangeType = await _rateRangeTypeRepository.GetByIdAsync(rateRangeTypeId) ??
                throw new Exception("RateRangeType not found");

            rateRangeType.RateRangeValue = rateRangeTypeDto.RateRangeValue;
            rateRangeType.RateRangeId = rateRangeTypeDto.RateRangeId;

            await _rateRangeTypeRepository.UpdateAsync(rateRangeType);
        }

        public async Task DeleteRateRangeTypeAsync(int rateRangeTypeId)
        {
            await _rateRangeTypeRepository.DeleteAsync(rateRangeTypeId);
        }
    }
}
