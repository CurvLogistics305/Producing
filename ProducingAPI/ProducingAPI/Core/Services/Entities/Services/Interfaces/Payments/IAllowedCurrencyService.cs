using ProducingAPI.Core.Domain.DTOs.Entities.Payments.AllowedCurrency;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Payments
{
    public interface IAllowedCurrencyService
    {
        Task<List<GetAllowedCurrencyDto>> GetAllAllowedCurrenciesAsync();
        Task<GetAllowedCurrencyDto> GetAllowedCurrencyByIdAsync(int allowedCurrencyId);
        Task<int> CreateAllowedCurrencyAsync(CreateAllowedCurrencyDto allowedCurrencyDto);
        Task UpdateAllowedCurrencyAsync(int allowedCurrencyId, UpdateAllowedCurrencyDto allowedCurrencyDto);
        Task DeleteAllowedCurrencyAsync(int allowedCurrencyId);
    }
}
