using ProducingAPI.Core.Domain.DTOs.Entities.User;
using ProducingAPI.Core.Domain.DTOs.Entities.User.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Services.Entities.Services.Interfaces;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations
{
    public class UserService(IUserRepository userRepository) : IUserService
    {
        private readonly IUserRepository _userRepository = userRepository;

        public async Task<List<GetUserDto>> GetAllUsersAsync()
        {
            return await _userRepository.GetAllUsersAsync();
        }

        public async Task<GetUserDto> GetUserByIdAsync(string userId)
        {
            // Fetch the user from the repository
            var user = await _userRepository.GetByIdAsync(userId)
                ?? throw new Exception("User not found");

            return new GetUserDto
            {
                UserId = user.UserId,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Title = user.Title,
                AvatarUrl = user.AvatarUrl,
                Roles = user.Roles ?? [], // Roles fetched from CurvIdentity
                CommissionRate = user.CommissionRate,
                ContactInfoId = user.ContactInfoId ?? 0, //NOTE: Review a po do me lon 0 by default,
                EnableNotifications = user.EnableNotifications,
                CreatedById = user.CreatedById,
                CreatedDate = user.CreatedDate,
                UpdatedById = user.UpdatedById,
                LastUpdatedOn = user.LastUpdatedOn,
                IsActive = user.IsActive,
                DeactivatedOn = user.DeactivatedOn
            };
        }

        public async Task UpdateUserProfileAsync(string userId, UpdateUserDto updateUserDto)
        {
            // Fetch the user from the repository
            var user = await _userRepository.GetByIdAsync(userId)
                ?? throw new Exception("User not found");

            // Update the user details
            user.FirstName = updateUserDto.FirstName;
            user.LastName = updateUserDto.LastName;
            user.Email = updateUserDto.Email;
            user.Title = updateUserDto.Title;
            user.AvatarUrl = updateUserDto.AvatarUrl;
            user.CommissionRate = updateUserDto.CommissionRate;
            user.ContactInfoId = updateUserDto.ContactInfoId;
            user.EnableNotifications = updateUserDto.EnableNotifications;
            user.IsActive = updateUserDto.IsActive;

            user.LastUpdatedOn = DateTime.Now;

            //NOTE: Kqyr shtine httpcontext accessor per UpdateAuthor = active/current user
            //user.UpdatedBy = ...

            // Save changes
            await _userRepository.UpdateAsync(user);
        }

        public async Task<bool> UserHasRoleAsync(string userId, string roleName)
        {
            var user = await _userRepository.GetByIdAsync(userId)
                ?? throw new Exception("User not found");

            return user.Roles != null &&
                   user.Roles.Any(r => r.Equals(roleName, StringComparison.OrdinalIgnoreCase));
        }

        public async Task<PaginatedResult<GetUserDto>> GetPagedSalesPeopleAsync(SalesPeopleQueryParameters parameters)
        {
            return await _userRepository.GetSalesPeoplePaginatedAsync(parameters);
        }

        public async Task<List<GetUserDto>> GetSalesPeopleAsync()
        {
            return await _userRepository.GetSalesPeopleAsync();
        }

        public async Task<List<GetUserDto>> GetAccountingEligibleUsersAsync()
        {
            return await _userRepository.GetAccountingEligibleUsersAsync();
        }
    }
}
