using ProducingAPI.Core.Domain.DTOs.Entities.User;
using ProducingAPI.Core.Domain.DTOs.Entities.User.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Domain.Entities.Global;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Repositories.Interfaces.Entities
{
    public interface IUserRepository : IBaseRepository<User>
    {
        Task<List<GetUserDto>> GetAllUsersAsync();
        Task<PaginatedResult<GetUserDto>> GetSalesPeoplePaginatedAsync(SalesPeopleQueryParameters parameters);
        Task<List<GetUserDto>> GetSalesPeopleAsync();
        Task<List<GetUserDto>> GetAccountingEligibleUsersAsync();
    }
}
