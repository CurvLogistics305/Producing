using ProducingAPI.Core.Domain.DTOs.BaseDTO;

namespace ProducingAPI.Core.Domain.DTOs.Users
{
    //NOTE: CurvIdentity mirror of UserDto
    public class UserDto : BaseEntityDto
    {
        public string UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        //public string CreatedById { get; set; }
        //public DateTime? CreatedAt { get; set; }

        //public string UpdatedById { get; set; }
        //public DateTime? UpdatedAt { get; set; }

        public string Email { get; set; }
        public string AvatarUrl { get; set; }
        public List<string> Roles { get; set; }
        public bool IsActive { get; set; }
        public DateTime? DeactivatedOn { get; set; }
    }
}
