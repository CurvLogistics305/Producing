using ProducingAPI.Core.Domain.DTOs.Entities.Payments.AllowedCurrency;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using ProducingAPI.Core.Services.Entities.Interfaces.Payments;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Payments;

namespace ProducingAPI.Core.Services.Entities.Implementations.Payments
{
    public class AllowedCurrencyService(IAllowedCurrencyRepository allowedCurrencyRepository) : IAllowedCurrencyService
    {
        private readonly IAllowedCurrencyRepository _allowedCurrencyRepository = allowedCurrencyRepository;

        public async Task<GetAllowedCurrencyDto> GetAllowedCurrencyByIdAsync(int allowedCurrencyId)
        {
            var allowedCurrency = await _allowedCurrencyRepository.GetByIdAsync(allowedCurrencyId) ??
                throw new Exception("AllowedCurrency not found");

            return new GetAllowedCurrencyDto
            {
                AllowedCurrencyId = allowedCurrency.AllowedCurrencyId,
                Key = allowedCurrency.Key,
                Value = allowedCurrency.Value,
                DisplayName = allowedCurrency.DisplayName,
                DefaultCurrency = allowedCurrency.DefaultCurrency,
                CustomerId = allowedCurrency.CustomerId
            };
        }

        public async Task<List<GetAllowedCurrencyDto>> GetAllAllowedCurrenciesAsync()
        {
            var allowedCurrencies = await _allowedCurrencyRepository.GetAllAsync();

            return allowedCurrencies.Select(ac => new GetAllowedCurrencyDto
            {
                AllowedCurrencyId = ac.AllowedCurrencyId,
                Key = ac.Key,
                Value = ac.Value,
                DisplayName = ac.DisplayName,
                DefaultCurrency = ac.DefaultCurrency,
                CustomerId = ac.CustomerId
            }).ToList();
        }

        public async Task<int> CreateAllowedCurrencyAsync(CreateAllowedCurrencyDto allowedCurrencyDto)
        {
            var allowedCurrency = new AllowedCurrency
            {
                Key = allowedCurrencyDto.Key,
                Value = allowedCurrencyDto.Value,
                DisplayName = allowedCurrencyDto.DisplayName,
                DefaultCurrency = allowedCurrencyDto.DefaultCurrency,
                CustomerId = allowedCurrencyDto.CustomerId
            };

            await _allowedCurrencyRepository.AddAsync(allowedCurrency);

            return allowedCurrency.AllowedCurrencyId;
        }

        public async Task UpdateAllowedCurrencyAsync(int allowedCurrencyId, UpdateAllowedCurrencyDto allowedCurrencyDto)
        {
            var allowedCurrency = await _allowedCurrencyRepository.GetByIdAsync(allowedCurrencyId) ??
                throw new Exception("AllowedCurrency not found");

            allowedCurrency.Key = allowedCurrencyDto.Key;
            allowedCurrency.Value = allowedCurrencyDto.Value;
            allowedCurrency.DisplayName = allowedCurrencyDto.DisplayName;
            allowedCurrency.DefaultCurrency = allowedCurrencyDto.DefaultCurrency;
            allowedCurrency.CustomerId = allowedCurrencyDto.CustomerId;

            await _allowedCurrencyRepository.UpdateAsync(allowedCurrency);
        }

        public async Task DeleteAllowedCurrencyAsync(int allowedCurrencyId)
        {
            await _allowedCurrencyRepository.DeleteAsync(allowedCurrencyId);
        }
    }
}
