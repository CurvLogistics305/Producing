using ProducingAPI.Core.Domain.DTOs.BaseDTO;

namespace ProducingAPI.Core.Domain.DTOs.Entities.User
{
    public class UpdateUserDto : BaseEntityDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Title { get; set; }
        public string AvatarUrl { get; set; }

        public decimal? CommissionRate { get; set; }

        public int? ContactInfoId { get; set; }
        public bool? EnableNotifications { get; set; }

        public bool IsActive { get; set; }
    }
}
