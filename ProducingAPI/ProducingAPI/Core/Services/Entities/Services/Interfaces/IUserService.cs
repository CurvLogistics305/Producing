using ProducingAPI.Core.Domain.DTOs.Entities.User;
using ProducingAPI.Core.Domain.DTOs.Entities.User.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Responses;

namespace ProducingAPI.Core.Services.Entities.Services.Interfaces
{
    public interface IUserService
    {
        Task<List<GetUserDto>> GetAllUsersAsync();
        Task<GetUserDto> GetUserByIdAsync(string userId);
        Task UpdateUserProfileAsync(string userId, UpdateUserDto updateUserDto);
        Task<bool> UserHasRoleAsync(string userId, string roleName);
        Task<PaginatedResult<GetUserDto>> GetPagedSalesPeopleAsync(SalesPeopleQueryParameters parameters);
        Task<List<GetUserDto>> GetSalesPeopleAsync();
        Task<List<GetUserDto>> GetAccountingEligibleUsersAsync();
    }
}
