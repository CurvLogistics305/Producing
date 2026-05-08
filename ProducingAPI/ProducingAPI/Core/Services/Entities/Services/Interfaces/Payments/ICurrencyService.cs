using ProducingAPI.Core.Domain.DTOs.Entities.Payments.Currency;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Payments
{
    public interface ICurrencyService
    {
        Task<List<GetCurrencyDto>> GetAllCurrenciesAsync();
        Task<GetCurrencyDto> GetCurrencyByIdAsync(int currencyId);
        Task<int> CreateCurrencyAsync(CreateCurrencyDto currencyDto);
        Task UpdateCurrencyAsync(int currencyId, UpdateCurrencyDto currencyDto);
        Task DeleteCurrencyAsync(int currencyId);

        Task<int> GetOrCreateCurrencyAsync(CreateCurrencyDto currencyDto);
    }
}
