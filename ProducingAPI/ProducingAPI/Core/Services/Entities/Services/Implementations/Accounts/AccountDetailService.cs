using ProducingAPI.Core.Domain.DTOs.Entities.Accounts.AccountDetail;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Accounts;
using ProducingAPI.Core.Services.Entities.Interfaces.Accounts;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Accounts;

namespace ProducingAPI.Core.Services.Entities.Implementations.Accounts
{
    public class AccountDetailService(IAccountDetailRepository accountDetailRepository) : IAccountDetailService
    {
        private readonly IAccountDetailRepository _accountDetailRepository = accountDetailRepository;

        public async Task<GetAccountDetailDto> GetAccountDetailByIdAsync(int accountDetailId)
        {
            var accountDetail = await _accountDetailRepository.GetByIdAsync(accountDetailId)
                ?? throw new Exception("AccountDetail not found");

            return new GetAccountDetailDto
            {
                AccountDetailId = accountDetail.AccountDetailId,
                Type = accountDetail.Type,
                Name = accountDetail.Name,
                McNumber = accountDetail.McNumber,
                DotNumber = accountDetail.DotNumber,
                IsShareable = accountDetail.IsShareable
            };
        }

        public async Task<List<GetAccountDetailDto>> GetAllAccountDetailsAsync()
        {
            var accountDetails = await _accountDetailRepository.GetAllAsync();

            return accountDetails.Select(ad => new GetAccountDetailDto
            {
                AccountDetailId = ad.AccountDetailId,
                Type = ad.Type,
                Name = ad.Name,
                McNumber = ad.McNumber,
                DotNumber = ad.DotNumber,
                IsShareable = ad.IsShareable
            }).ToList();
        }

        public async Task<int> CreateAccountDetailAsync(CreateAccountDetailDto accountDetailDto)
        {
            var accountDetail = new AccountDetail
            {
                Type = accountDetailDto.Type,
                Name = accountDetailDto.Name,
                McNumber = accountDetailDto.McNumber,
                DotNumber = accountDetailDto.DotNumber,
                IsShareable = accountDetailDto.IsShareable
            };

            await _accountDetailRepository.AddAsync(accountDetail);

            return accountDetail.AccountDetailId;
        }

        public async Task UpdateAccountDetailAsync(int accountDetailId, UpdateAccountDetailDto accountDetailDto)
        {
            var accountDetail = await _accountDetailRepository.GetByIdAsync(accountDetailId)
                ?? throw new Exception("AccountDetail not found");

            accountDetail.Type = accountDetailDto.Type;
            accountDetail.Name = accountDetailDto.Name;
            accountDetail.McNumber = accountDetailDto.McNumber;
            accountDetail.DotNumber = accountDetailDto.DotNumber;
            accountDetail.IsShareable = accountDetailDto.IsShareable;

            await _accountDetailRepository.UpdateAsync(accountDetail);
        }

        public async Task DeleteAccountDetailAsync(int accountDetailId)
        {
            await _accountDetailRepository.DeleteAsync(accountDetailId);
        }
    }
}