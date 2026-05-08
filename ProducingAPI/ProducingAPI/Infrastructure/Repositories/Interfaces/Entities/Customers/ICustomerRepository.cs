using ProducingAPI.Core.Domain.DTOs.Entities.Customer;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Accounts;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;
//using ContactInfoEntity = ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation.ContactInfo;

namespace ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Customers
{
    public interface ICustomerRepository : IBaseRepository<Customer>
    {
        Task<List<Customer>> SearchAsync(string query, int take = 5);
        Task<GetCustomerDto?> GetCustomerDetailsByIdAsync(int customerId);
        Task<List<GetCustomerDto>> GetCustomersByRolesAsync(int[] roleIds);
        Task<PaginatedResult<GetCustomerDto>> GetCustomersPaginatedAsync(CustomerQueryParameters parameters);

        Task<PaginatedResult<GetCustomerDto>> GetShippersPaginatedAsync(CustomerQueryParameters parameters);
        Task<PaginatedResult<GetCustomerDto>> GetGrowersPaginatedAsync(CustomerQueryParameters parameters);
        // Additional methods specific to Customer can be added here
        //
        //ContactInfoEntity contactInfo, 
        //ContactOwner contactOwner,
        Task<int> AddCustomerWithRelatedEntitiesAsync(
                Customer customer,
                IEnumerable<int> contactInfoIds,
                Account account = null);

        Task UpdateCustomerWithRelationsAsync(
            Customer customer,
            IEnumerable<int> contactInfoIds,
            IEnumerable<int> addressIds,
            IEnumerable<int> emailIds,
            IEnumerable<int> phoneIds,
            IEnumerable<int> roleIds
        );

        Task<List<Address>> GetAddressesByCustomerIdAsync(int customerId);
        Task<List<Email>> GetEmailsByCustomerIdAsync(int customerId);
        Task<List<Phone>> GetPhonesByCustomerIdAsync(int customerId);
    }//CustomerContact customerContact,
}
