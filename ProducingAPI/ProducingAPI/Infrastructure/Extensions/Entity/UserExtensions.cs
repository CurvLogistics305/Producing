using ProducingAPI.Core.Domain.DTOs.Users;
using ProducingAPI.Core.Domain.Entities.Global;

namespace ProducingAPI.Infrastructure.Extensions.Entity
{
    public static class UserExtensions
    {
        public static bool HasChanged(this User user, UserDto userDto)
        {
            bool isUpdated = false;

            if (user.FirstName != userDto.FirstName)
            {
                user.FirstName = userDto.FirstName;
                isUpdated = true;
            }

            if (user.LastName != userDto.LastName)
            {
                user.LastName = userDto.LastName;
                isUpdated = true;
            }

            if (user.Email != userDto.Email)
            {
                user.Email = userDto.Email;
                isUpdated = true;
            }

            if (user.AvatarUrl != userDto.AvatarUrl)
            {
                user.AvatarUrl = userDto.AvatarUrl;
                isUpdated = true;
            }

            if (!Enumerable.SequenceEqual(user.Roles, userDto.Roles ?? []))
            {
                user.Roles = userDto.Roles ?? [];
                isUpdated = true;
            }

            //The EnableNotifications property is dedicated to Producing, not from Identity
            //if (user.EnableNotifications != userDto.EnableNotifications)
            //{
            //    user.EnableNotifications = userDto.EnableNotifications;
            //    isUpdated = true;
            //}

            if (user.IsActive != userDto.IsActive)
            {
                user.IsActive = userDto.IsActive;
                isUpdated = true;
            }

            return isUpdated;
        }
    }
}
