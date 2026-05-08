using ProducingAPI.Core.Domain.DTOs.Entities.Accounts;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Accounts
{
    public interface IAccountService
    {
        Task<GetAccountDto> GetAccountByIdAsync(int accountId);
        Task<List<GetAccountDto>> GetAllAccountsAsync();
        Task<int> CreateAccountAsync(CreateAccountDto accountDto);
        Task UpdateAccountAsync(int accountId, UpdateAccountDto accountDto);
        Task DeleteAccountAsync(int accountId);
    }
}