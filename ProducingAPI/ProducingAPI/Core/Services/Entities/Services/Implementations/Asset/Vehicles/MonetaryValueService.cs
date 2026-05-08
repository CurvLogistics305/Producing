using ProducingAPI.Core.Domain.DTOs.Entities.Asset.Vehicles.MonetaryValue;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets.Vehicle;
using ProducingAPI.Core.Services.Entities.Interfaces.Asset.Vehicles;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Asset.Vehicles;

namespace ProducingAPI.Core.Services.Entities.Implementations.Asset.Vehicles
{
    public class MonetaryValueService(IMonetaryValueRepository monetaryValueRepository) : IMonetaryValueService
    {
        private readonly IMonetaryValueRepository _monetaryValueRepository = monetaryValueRepository;

        public async Task<List<GetMonetaryValueDto>> GetAllMonetaryValuesAsync()
        {
            var values = await _monetaryValueRepository.GetAllAsync();

            return values.Select(v => new GetMonetaryValueDto
            {
                MonetaryValueId = v.MonetaryValueId,
                Value = v.Value,
                Unit = v.Unit
            }).ToList();
        }

        public async Task<GetMonetaryValueDto> GetMonetaryValueByIdAsync(int monetaryValueId)
        {
            var value = await _monetaryValueRepository.GetByIdAsync(monetaryValueId) ??
                        throw new Exception("MonetaryValue not found");

            return new GetMonetaryValueDto
            {
                MonetaryValueId = value.MonetaryValueId,
                Value = value.Value,
                Unit = value.Unit
            };
        }

        public async Task<int> CreateMonetaryValueAsync(CreateMonetaryValueDto valueDto)
        {
            var monetaryValue = new MonetaryValue
            {
                Value = valueDto.Value,
                Unit = valueDto.Unit
            };

            await _monetaryValueRepository.AddAsync(monetaryValue);

            return monetaryValue.MonetaryValueId;
        }

        public async Task UpdateMonetaryValueAsync(int monetaryValueId, UpdateMonetaryValueDto valueDto)
        {
            var monetaryValue = await _monetaryValueRepository.GetByIdAsync(monetaryValueId) ??
                                throw new Exception("MonetaryValue not found");

            monetaryValue.Value = valueDto.Value;
            monetaryValue.Unit = valueDto.Unit;

            await _monetaryValueRepository.UpdateAsync(monetaryValue);
        }

        public async Task DeleteMonetaryValueAsync(int monetaryValueId)
        {
            await _monetaryValueRepository.DeleteAsync(monetaryValueId);
        }
    }
}
