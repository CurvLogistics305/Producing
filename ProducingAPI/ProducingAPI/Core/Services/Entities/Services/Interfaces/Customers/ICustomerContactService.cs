using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerContact;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Customers
{
    public interface ICustomerContactService
    {
        Task<GetCustomerContactDto> GetCustomerContactByIdAsync(int customerContactId);
        Task<List<GetCustomerContactDto>> GetAllCustomerContactsAsync();
        Task<int> CreateCustomerContactAsync(CreateCustomerContactDto customerContactDto);
        Task DeleteCustomerContactAsync(int customerContactId);
        Task UpdateCustomerContactAsync(int customerContactId, UpdateCustomerContactDto customerContactDto);

        Task<List<GetCustomerContactDto>> GetCustomerContactsByCustomerIdAsync(int customerId);
    }
}
