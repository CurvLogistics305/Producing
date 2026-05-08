using ProducingAPI.Core.Domain.DTOs.Entities.Accounts.AccountDetail;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Accounts
{
    public interface IAccountDetailService
    {
        Task<GetAccountDetailDto> GetAccountDetailByIdAsync(int accountDetailId);
        Task<List<GetAccountDetailDto>> GetAllAccountDetailsAsync();
        Task<int> CreateAccountDetailAsync(CreateAccountDetailDto accountDetailDto);
        Task UpdateAccountDetailAsync(int accountDetailId, UpdateAccountDetailDto accountDetailDto);
        Task DeleteAccountDetailAsync(int accountDetailId);
    }
}
