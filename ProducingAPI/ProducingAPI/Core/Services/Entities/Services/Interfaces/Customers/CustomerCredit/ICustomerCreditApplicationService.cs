using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerCreditApplication;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerCreditApplication.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Responses;

namespace ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers.CustomerCredit
{
    public interface ICustomerCreditApplicationService
    {
        Task<PaginatedResult<GetCustomerCreditApplicationDto>> GetPagedAsync(
            CreditApplicationQueryParameters parameters);

        Task<GetCustomerCreditApplicationDto> GetByIdAsync(int id);
        Task<int> CreateAsync(CreateCustomerCreditApplicationDto dto);
        Task UpdateAsync(int id, UpdateCustomerCreditApplicationDto dto);
        Task UpdateStatusAsync(int id, int statusId);
        Task DeleteAsync(int id);
    }
}
