using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerStatus;

namespace ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers
{
    public interface ICustomerStatusService
    {
        Task<int> CreateCustomerStatusAsync(CreateCustomerStatusDto customerStatusDto);
        Task DeleteCustomerStatusAsync(int customerStatusId);
        Task<List<GetCustomerStatusDto>> GetAllCustomerStatusesAsync();
        Task<GetCustomerStatusDto> GetCustomerStatusByIdAsync(int customerStatusId);
        Task UpdateCustomerStatusAsync(int customerStatusId, UpdateCustomerStatusDto customerStatusDto);
    }
}
