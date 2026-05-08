using ProducingAPI.Core.Domain.DTOs.Entities.Customer.Commission;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;
using ProducingAPI.Core.Services.Entities.Interfaces.Customers;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Customers;

namespace ProducingAPI.Core.Services.Entities.Implementations.Customers
{
    public class CommissionService(ICommissionRepository commissionRepository) : ICommissionService
    {
        private readonly ICommissionRepository _commissionRepository = commissionRepository;

        public async Task<GetCommissionDto> GetCommissionByIdAsync(int commissionId)
        {
            var commission = await _commissionRepository.GetByIdAsync(commissionId) ??
                throw new Exception("Commission not found");

            return new GetCommissionDto
            {
                CommissionId = commission.CommissionId,
                CommissionUserId = commission.CommissionUserId,
                CommissionValue = commission.CommissionValue,
                CustomerId = commission.CustomerId,
                Deleted = commission.Deleted
            };
        }

        public async Task<List<GetCommissionDto>> GetAllCommissionsAsync()
        {
            var commissions = await _commissionRepository.GetAllAsync();

            return commissions.Select(c => new GetCommissionDto
            {
                CommissionId = c.CommissionId,
                CommissionUserId = c.CommissionUserId,
                CommissionValue = c.CommissionValue,
                CustomerId = c.CustomerId,
                Deleted = c.Deleted
            }).ToList();
        }

        public async Task<int> CreateCommissionAsync(CreateCommissionDto commissionDto)
        {
            var commission = new Commission
            {
                CommissionUserId = commissionDto.CommissionUserId,
                CommissionValue = commissionDto.CommissionValue,
                CustomerId = commissionDto.CustomerId,
                Deleted = false
            };

            await _commissionRepository.AddAsync(commission);

            return commission.CommissionId;
        }

        public async Task UpdateCommissionAsync(int commissionId, UpdateCommissionDto commissionDto)
        {
            var commission = await _commissionRepository.GetByIdAsync(commissionId) ??
                throw new Exception("Commission not found");

            commission.CommissionValue = commissionDto.CommissionValue;
            commission.CustomerId = commissionDto.CustomerId;
            commission.Deleted = commissionDto.Deleted;

            await _commissionRepository.UpdateAsync(commission);
        }

        public async Task DeleteCommissionAsync(int commissionId)
        {
            await _commissionRepository.DeleteAsync(commissionId);
        }
    }
}
