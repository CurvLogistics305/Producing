using ProducingAPI.Core.Domain.DTOs.Entities.Payments.Currency;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using ProducingAPI.Core.Services.Entities.Interfaces.Payments;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Payments;

namespace ProducingAPI.Core.Services.Entities.Implementations.Payments
{
    public class CurrencyService(ICurrencyRepository currencyRepository) : ICurrencyService
    {
        private readonly ICurrencyRepository _currencyRepository = currencyRepository;

        public async Task<GetCurrencyDto> GetCurrencyByIdAsync(int currencyId)
        {
            var currency = await _currencyRepository.GetByIdAsync(currencyId) ??
                throw new Exception("Currency not found");

            return new GetCurrencyDto
            {
                CurrencyId = currency.CurrencyId,
                Key = currency.Key,
                Value = currency.Value
            };
        }

        public async Task<List<GetCurrencyDto>> GetAllCurrenciesAsync()
        {
            var currencies = await _currencyRepository.GetAllAsync();

            return [.. currencies.Select(c => new GetCurrencyDto
            {
                CurrencyId = c.CurrencyId,
                Key = c.Key,
                Value = c.Value
            })];
        }

        public async Task<int> CreateCurrencyAsync(CreateCurrencyDto currencyDto)
        {
            var currency = new Currency
            {
                Key = currencyDto.Key,
                Value = currencyDto.Value
            };

            await _currencyRepository.AddAsync(currency);

            return currency.CurrencyId;
        }

        public async Task UpdateCurrencyAsync(int currencyId, UpdateCurrencyDto currencyDto)
        {
            var currency = await _currencyRepository.GetByIdAsync(currencyId) ??
                throw new Exception("Currency not found");

            currency.Key = currencyDto.Key;
            currency.Value = currencyDto.Value;

            await _currencyRepository.UpdateAsync(currency);
        }

        public async Task DeleteCurrencyAsync(int currencyId)
        {
            await _currencyRepository.DeleteAsync(currencyId);
        }

        public async Task<int> GetOrCreateCurrencyAsync(CreateCurrencyDto currencyDto)
        {
            // Check if the currency already exists
            var existingCurrency = await _currencyRepository.FindAsync(c => c.Key == currencyDto.Key);
            if (existingCurrency.Any())
                return existingCurrency.First().CurrencyId;

            // Create a new currency
            var currency = new Currency
            {
                Key = currencyDto.Key,
                Value = currencyDto.Value
            };

            await _currencyRepository.AddAsync(currency);
            return currency.CurrencyId;
        }
    }
}