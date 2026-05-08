using ProducingAPI.Core.Domain.DTOs.BaseDTO;

namespace ProducingAPI.Core.Domain.DTOs.Entities.User
{
    public class GetUserDto : BaseEntityDto
    {
        public string UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Title { get; set; }
        public string AvatarUrl { get; set; }
        public List<string> Roles { get; set; } = [];

        public decimal? CommissionRate { get; set; }

        public int? ContactInfoId { get; set; }
        public bool? EnableNotifications { get; set; }

        //public string CreatedById { get; set; }
        //public DateTime? CreatedAt { get; set; }

        //public string UpdatedById { get; set; }
        //public DateTime? UpdatedAt { get; set; }

        public bool IsActive { get; set; }
        public DateTime? DeactivatedOn { get; set; }
    }
}

//public ICollection<int> EmailIds { get; set; }
//public ICollection<int> PhoneIds { get; set; }
//public ICollection<int> AddressIds { get; set; }
