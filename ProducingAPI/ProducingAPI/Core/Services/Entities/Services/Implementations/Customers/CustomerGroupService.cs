using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerGroup;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;
using ProducingAPI.Core.Services.Entities.Interfaces.Customers;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Customers;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Groups;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Customers;

namespace ProducingAPI.Core.Services.Entities.Implementations.Customers
{
    //NOTE: Check a mos duhet servise jo repo
    public class CustomerGroupService(ICustomerGroupRepository customerGroupRepository,
            ICustomerRepository customerRepository,
            IGroupRepository groupRepository) : ICustomerGroupService
    {
        private readonly ICustomerGroupRepository _customerGroupRepository = customerGroupRepository;
        private readonly ICustomerRepository _customerRepository = customerRepository;
        private readonly IGroupRepository _groupRepository = groupRepository;

        public async Task<GetCustomerGroupDto> GetCustomerGroupAsync(int customerId, int groupId)
        {
            var customerGroup = await _customerGroupRepository.GetCustomerGroupAsync(customerId, groupId) ??
                throw new Exception("CustomerGroup not found");

            return new GetCustomerGroupDto
            {
                CustomerId = customerGroup.CustomerId,
                //CustomerName = customerGroup.Customer.Name, // Assuming navigation properties
                GroupId = customerGroup.GroupId,
                //GroupName = customerGroup.Group.Name,       // Assuming navigation properties
                AssignedOn = customerGroup.AssignedOn,
                Role = customerGroup.Role,
                Status = customerGroup.Status
            };
        }

        public async Task<List<GetCustomerGroupDto>> GetAllCustomerGroupsAsync()
        {
            var customerGroups = await _customerGroupRepository.GetAllAsync();

            return customerGroups.Select(cg => new GetCustomerGroupDto
            {
                CustomerId = cg.CustomerId,
                //CustomerName = cg.Customer.Name,
                GroupId = cg.GroupId,
                //GroupName = cg.Group.Name,
                AssignedOn = cg.AssignedOn,
                Role = cg.Role,
                Status = cg.Status
            }).ToList();
        }

        public async Task<CustomerGroup> CreateCustomerGroupAsync(CreateCustomerGroupDto customerGroupDto)
        {
            _ = await _customerRepository.GetByIdAsync(customerGroupDto.CustomerId) ??
                throw new Exception("Customer not found");

            _ = await _groupRepository.GetByIdAsync(customerGroupDto.GroupId) ??
                throw new Exception("Group not found");

            var customerGroup = new CustomerGroup
            {
                CustomerId = customerGroupDto.CustomerId,
                GroupId = customerGroupDto.GroupId,
                AssignedOn = customerGroupDto.AssignedOn,
                Role = customerGroupDto.Role,
                Status = customerGroupDto.Status
            };

            await _customerGroupRepository.AddAsync(customerGroup);

            return customerGroup;
        }

        public async Task UpdateCustomerGroupAsync(int customerId, int groupId, UpdateCustomerGroupDto customerGroupDto)
        {
            var customerGroup = await _customerGroupRepository.GetCustomerGroupAsync(customerId, groupId) ??
                throw new Exception("CustomerGroup not found");

            // Update fields
            customerGroup.AssignedOn = customerGroupDto.AssignedOn;
            customerGroup.Role = customerGroupDto.Role;
            customerGroup.Status = customerGroupDto.Status;

            await _customerGroupRepository.UpdateAsync(customerGroup);
        }

        public async Task DeleteCustomerGroupAsync(int customerId, int groupId)
        {
            await _customerGroupRepository.DeleteAsync(customerId, groupId);
        }

        public async Task<List<GetCustomerGroupDto>> GetGroupsByCustomerIdAsync(int customerId)
        {
            var groups = await _customerGroupRepository.GetGroupsByCustomerIdAsync(customerId);

            return groups.Select(cg => new GetCustomerGroupDto
            {
                CustomerId = cg.CustomerId,
                //CustomerName = cg.Customer.Name,
                GroupId = cg.GroupId,
                //GroupName = cg.Group.Name,
                AssignedOn = cg.AssignedOn,
                Role = cg.Role,
                Status = cg.Status
            }).ToList();
        }

        public async Task<List<GetCustomerGroupDto>> GetCustomersByGroupIdAsync(int groupId)
        {
            var customers = await _customerGroupRepository.GetCustomersByGroupIdAsync(groupId);

            return customers.Select(cg => new GetCustomerGroupDto
            {
                CustomerId = cg.CustomerId,
                //CustomerName = cg.Customer.Name,
                GroupId = cg.GroupId,
                //GroupName = cg.Group.Name,
                AssignedOn = cg.AssignedOn,
                Role = cg.Role,
                Status = cg.Status
            }).ToList();
        }
    }
}
