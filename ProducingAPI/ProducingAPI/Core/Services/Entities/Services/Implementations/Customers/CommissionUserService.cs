using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CommissionUser;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;
using ProducingAPI.Core.Services.Entities.Interfaces.Customers;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Customers;

namespace ProducingAPI.Core.Services.Entities.Implementations.Customers
{
    public class CommissionUserService(ICommissionUserRepository commissionUserRepository) : ICommissionUserService
    {
        private readonly ICommissionUserRepository _commissionUserRepository = commissionUserRepository;

        public async Task<GetCommissionUserDto> GetCommissionUserByIdAsync(int commissionUserId)
        {
            var commissionUser = await _commissionUserRepository.GetByIdAsync(commissionUserId);

            return commissionUser == null
                ? throw new Exception("CommissionUser not found")
                : new GetCommissionUserDto
                {
                    CommissionUserId = commissionUserId,
                    Name = commissionUser.Name
                };
        }

        public async Task<List<GetCommissionUserDto>> GetAllCommissionUsersAsync()
        {
            var commissionUsers = await _commissionUserRepository.GetAllAsync();

            return commissionUsers.Select(cu => new GetCommissionUserDto
            {
                CommissionUserId = cu.CommissionUserId,
                Name = cu.Name
            }).ToList();
        }

        public async Task<int> CreateCommissionUserAsync(CreateCommissionUserDto commissionUserDto)
        {
            var commissionUser = new CommissionUser
            {
                Name = commissionUserDto.Name
            };

            await _commissionUserRepository.AddAsync(commissionUser);

            return commissionUser.CommissionUserId;
        }

        public async Task UpdateCommissionUserAsync(int commissionUserId, UpdateCommissionUserDto commissionUserDto)
        {
            var commissionUser = await _commissionUserRepository.GetByIdAsync(commissionUserId) ??
                throw new Exception("CommissionUser not found");

            commissionUser.Name = commissionUserDto.Name;

            await _commissionUserRepository.UpdateAsync(commissionUser);
        }

        public async Task DeleteCommissionUserAsync(int commissionUserId)
        {
            await _commissionUserRepository.DeleteAsync(commissionUserId);
        }
    }
}
