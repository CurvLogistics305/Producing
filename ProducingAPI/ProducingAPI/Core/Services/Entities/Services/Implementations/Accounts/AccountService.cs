using ProducingAPI.Core.Domain.DTOs.Entities.Accounts;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Accounts;
using ProducingAPI.Core.Services.Entities.Interfaces.Accounts;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Accounts;

namespace ProducingAPI.Core.Services.Entities.Implementations.Accounts
{
    public class AccountService(IAccountRepository accountRepository) : IAccountService
    {
        private readonly IAccountRepository _accountRepository = accountRepository;

        public async Task<GetAccountDto> GetAccountByIdAsync(int accountId)
        {
            var account = await _accountRepository.GetByIdAsync(accountId)
                ?? throw new Exception("Account not found");

            return new GetAccountDto
            {
                AccountId = account.AccountId,
                Name = account.Name,
                Type = account.Type,
                AccountDetailId = account.AccountDetailId.Value
            };
        }

        public async Task<List<GetAccountDto>> GetAllAccountsAsync()
        {
            var accounts = await _accountRepository.GetAllAsync();

            return [.. accounts.Select(account => new GetAccountDto
            {
                AccountId = account.AccountId,
                Name = account.Name,
                Type = account.Type,
                AccountDetailId = account.AccountDetailId
            })];
        }

        public async Task<int> CreateAccountAsync(CreateAccountDto accountDto)
        {
            var account = new Account
            {
                Name = accountDto.Name,
                Type = accountDto.Type,
                AccountDetailId = accountDto.AccountDetailId
            };

            await _accountRepository.AddAsync(account);

            return account.AccountId;
        }

        public async Task UpdateAccountAsync(int accountId, UpdateAccountDto accountDto)
        {
            var account = await _accountRepository.GetByIdAsync(accountId)
                ?? throw new Exception("Account not found");

            account.Name = accountDto.Name;
            account.Type = accountDto.Type;
            account.AccountDetailId = accountDto.AccountDetailId;

            await _accountRepository.UpdateAsync(account);
        }

        public async Task DeleteAccountAsync(int accountId)
        {
            await _accountRepository.DeleteAsync(accountId);
        }
    }
}
