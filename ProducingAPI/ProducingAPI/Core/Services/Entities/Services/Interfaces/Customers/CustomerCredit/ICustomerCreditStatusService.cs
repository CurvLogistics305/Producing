using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerCreditApplication.CustomerCreditStatus;

namespace ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers.CustomerCredit
{
    public interface ICustomerCreditStatusService
    {
        Task<List<GetCustomerCreditStatusDto>> GetAllAsync();
        Task<GetCustomerCreditStatusDto> GetByIdAsync(int id);
        Task UpdateAsync(int id, UpdateCustomerCreditStatusDto dto);
        Task<int> CreateAsync(CreateCustomerCreditStatusDto dto);
        Task DeleteAsync(int id);

        //Seeder logic
        Task SeedDefaultCustomerCreditStatusesAsync();
    }
}
