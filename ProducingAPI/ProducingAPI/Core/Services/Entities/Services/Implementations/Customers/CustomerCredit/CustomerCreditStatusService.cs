using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerCreditApplication.CustomerCreditStatus;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers.CustomerCredit;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers.CustomerCredit;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Customers.CustomerCredit;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.Customers.CustomerCredit
{
    public class CustomerCreditStatusService(ICustomerCreditStatusRepository customerCreditStatusRepository) : ICustomerCreditStatusService
    {
        private readonly ICustomerCreditStatusRepository _customerCreditStatusRepository = customerCreditStatusRepository;

        public async Task<GetCustomerCreditStatusDto> GetByIdAsync(int id)
        {
            var entity = await _customerCreditStatusRepository.GetByIdAsync(id)
                         ?? throw new Exception("Credit status not found");

            return new GetCustomerCreditStatusDto
            {
                CustomerCreditStatusId = entity.CustomerCreditStatusId,
                Name = entity.Name,
                Description = entity.Description
            };
        }

        public async Task<List<GetCustomerCreditStatusDto>> GetAllAsync()
        {
            var list = await _customerCreditStatusRepository.GetAllAsync();

            return [.. list.Select(x => new GetCustomerCreditStatusDto
            {
                CustomerCreditStatusId = x.CustomerCreditStatusId,
                Name = x.Name,
                Description = x.Description
            })];
        }

        public async Task<int> CreateAsync(CreateCustomerCreditStatusDto dto)
        {
            var entity = new CustomerCreditStatus
            {
                Name = dto.Name,
                Description = dto.Description
            };

            await _customerCreditStatusRepository.AddAsync(entity);
            return entity.CustomerCreditStatusId;
        }

        public async Task UpdateAsync(int id, UpdateCustomerCreditStatusDto dto)
        {
            var entity = await _customerCreditStatusRepository.GetByIdAsync(id)
                         ?? throw new Exception("Credit status not found");

            entity.Name = dto.Name;
            entity.Description = dto.Description;

            await _customerCreditStatusRepository.UpdateAsync(entity);
        }

        public async Task DeleteAsync(int id)
        {
            await _customerCreditStatusRepository.DeleteAsync(id);
        }

        //Seeder logic
        public async Task SeedDefaultCustomerCreditStatusesAsync()
        {
            var requiredCustomerCreditStatuses = new List<CustomerCreditStatus>
            {
                new CustomerCreditStatus { Name = "Pending", Description = "Awaiting review" },
                new CustomerCreditStatus { Name = "Approved", Description = "Application approved" },
                new CustomerCreditStatus { Name = "Rejected", Description = "Application denied" }
            };

            foreach (var s in requiredCustomerCreditStatuses)
            {
                var exists = await _customerCreditStatusRepository.ExistsAsync(x => x.Name == s.Name);
                if (!exists)
                    await _customerCreditStatusRepository.AddAsync(s);
            }
        }
    }
}