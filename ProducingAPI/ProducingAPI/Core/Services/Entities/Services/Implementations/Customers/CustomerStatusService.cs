using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerStatus;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Customers;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.Customers
{
    public class CustomerStatusService(ICustomerStatusRepository customerStatusRepository) : ICustomerStatusService
    {
        private readonly ICustomerStatusRepository _customerStatusRepository = customerStatusRepository;

        public async Task<GetCustomerStatusDto> GetCustomerStatusByIdAsync(int customerStatusId)
        {
            var customerStatus = await _customerStatusRepository.GetByIdAsync(customerStatusId);

            return customerStatus == null
                ? throw new Exception("CustomerStatus not found")
                : new GetCustomerStatusDto
                {
                    CustomerStatusId = customerStatus.CustomerStatusId,
                    StatusName = customerStatus.StatusName,
                    Notes = customerStatus.Notes
                };
        }

        public async Task<List<GetCustomerStatusDto>> GetAllCustomerStatusesAsync()
        {
            var customerStatuses = await _customerStatusRepository.GetAllAsync();

            return [.. customerStatuses.Select(cs => new GetCustomerStatusDto
            {
                CustomerStatusId = cs.CustomerStatusId,
                StatusName = cs.StatusName,
                Notes = cs.Notes
            })];
        }

        public async Task<int> CreateCustomerStatusAsync(CreateCustomerStatusDto customerStatusDto)
        {
            var customerStatus = new CustomerStatus
            {
                StatusName = customerStatusDto.StatusName,
                Notes = customerStatusDto.Notes
            };

            await _customerStatusRepository.AddAsync(customerStatus);

            return customerStatus.CustomerStatusId;
        }

        public async Task UpdateCustomerStatusAsync(int customerStatusId, UpdateCustomerStatusDto customerStatusDto)
        {
            var customerStatus = await _customerStatusRepository.GetByIdAsync(customerStatusId) ??
                throw new Exception("CustomerStatus not found");

            customerStatus.StatusName = customerStatusDto.StatusName;
            customerStatus.Notes = customerStatusDto.Notes;

            await _customerStatusRepository.UpdateAsync(customerStatus);
        }

        public async Task DeleteCustomerStatusAsync(int customerStatusId)
        {
            await _customerStatusRepository.DeleteAsync(customerStatusId);
        }
    }
}