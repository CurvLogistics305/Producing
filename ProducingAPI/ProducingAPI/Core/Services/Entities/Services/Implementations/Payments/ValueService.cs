using ProducingAPI.Core.Domain.DTOs.Entities.Payments.Value;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using ProducingAPI.Core.Services.Entities.Interfaces.Payments;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Payments;

namespace ProducingAPI.Core.Services.Entities.Implementations.Payments
{
    public class ValueService(IValueRepository valueRepository, ICurrencyService currencyService) : IValueService
    {
        private readonly IValueRepository _valueRepository = valueRepository;
        private readonly ICurrencyService _currencyService = currencyService;

        public async Task<GetValueDto> GetValueByIdAsync(int valueId)
        {
            var value = await _valueRepository.GetByIdAsync(valueId) ??
                throw new Exception("Value not found");

            return new GetValueDto
            {
                ValueId = value.ValueId,
                Amount = value.Amount,
                CurrencyId = value.CurrencyId
            };
        }

        public async Task<List<GetValueDto>> GetAllValuesAsync()
        {
            var values = await _valueRepository.GetAllAsync();

            return [.. values.Select(v => new GetValueDto
            {
                ValueId = v.ValueId,
                Amount = v.Amount,
                CurrencyId = v.CurrencyId
            })];
        }

        public async Task<int> CreateValueAsync(CreateValueDto valueDto)
        {
            _ = await _currencyService.GetCurrencyByIdAsync(valueDto.CurrencyId.Value) ??
                throw new Exception("Currency not found");

            var value = new Value
            {
                Amount = valueDto.Amount,
                CurrencyId = valueDto.CurrencyId.Value
            };

            await _valueRepository.AddAsync(value);

            return value.ValueId;
        }

        public async Task UpdateValueAsync(int valueId, UpdateValueDto valueDto)
        {
            var value = await _valueRepository.GetByIdAsync(valueId) ??
                throw new Exception("Value not found");

            value.Amount = valueDto.Amount;
            value.CurrencyId = valueDto.CurrencyId;

            await _valueRepository.UpdateAsync(value);
        }

        public async Task DeleteValueAsync(int valueId)
        {
            await _valueRepository.DeleteAsync(valueId);
        }
    }
}
