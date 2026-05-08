using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Email;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerCreditApplication.CreditBalance;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.GlobalSearch;
using ProducingAPI.Core.Domain.DTOs.Responses;

namespace ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers
{
    public interface ICustomerService
    {
        Task<List<SearchItemDto>> SearchAsync(string query);
        Task<PaginatedResult<GetCustomerDto>> GetCustomersPaginatedAsync(CustomerQueryParameters parameters);
        Task<PaginatedResult<GetCustomerDto>> GetShippersAsync(CustomerQueryParameters parameters);
        Task<PaginatedResult<GetCustomerDto>> GetGrowersAsync(CustomerQueryParameters parameters);

        //Task<int> CreateCustomerAsync(CreateCustomerDto customerDto);
        Task DeleteCustomerAsync(int customerId);
        Task<List<GetCustomerDto>> GetCustomersAsync(int[]? roles);
        Task<List<GetCustomerDto>> GetAllCustomersAsync();//NOTE: TO BE IGNORED
        Task<GetCustomerDto> GetCustomerByIdAsync(int customerId);
        Task<List<GetEmailDto>> GetAllEmailsAsync(int customerId);
        Task UpdateCustomerAsync(int customerId, UpdateCustomerDto customerDto);
        Task<int> CreateCompleteCustomerAsync(CreateCompleteCustomerDto dto);

        //Customer Credit
        Task<GetCustomerBalanceDto> GetBalanceAsync(int customerId);

        Task<BalanceValidationResult> CanAffordAsync(
            int customerId,
            decimal amount
        );

        Task ApplyCreditAsync(
            int customerId, 
            decimal amount, 
            int creditApplicationId
        );

        Task DeductBalanceAsync(
            int customerId,
            decimal amount,
            int orderId
        );

        Task RestoreBalanceAsync(
            int customerId,
            decimal amount,
            int orderId
        );

        Task SetBalanceAsync(
            int customerId,
            decimal newBalance,
            string reason
        );
    }
}
