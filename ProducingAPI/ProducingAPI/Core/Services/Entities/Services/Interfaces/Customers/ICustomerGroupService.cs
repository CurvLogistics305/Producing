using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerGroup;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Customers
{
    public interface ICustomerGroupService
    {
        Task<CustomerGroup> CreateCustomerGroupAsync(CreateCustomerGroupDto customerGroupDto);
        Task DeleteCustomerGroupAsync(int customerId, int groupId);
        Task<List<GetCustomerGroupDto>> GetAllCustomerGroupsAsync();
        Task<GetCustomerGroupDto> GetCustomerGroupAsync(int customerId, int groupId);
        Task<List<GetCustomerGroupDto>> GetCustomersByGroupIdAsync(int groupId);
        Task<List<GetCustomerGroupDto>> GetGroupsByCustomerIdAsync(int customerId);
        Task UpdateCustomerGroupAsync(int customerId, int groupId, UpdateCustomerGroupDto customerGroupDto);
    }
}
