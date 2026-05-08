using ProducingAPI.Core.Domain.DTOs.Entities.User;

namespace ProducingAPI.Core.Domain.DTOs.BaseDTO
{
    public abstract class BaseEntityDto
    {
        public DateTime CreatedDate { get; set; }
        public DateTime LastUpdatedOn { get; set; }

        public string CreatedById { get; set; }
        public GetUserDto CreatedBy { get; set; }

        public string UpdatedById { get; set; }
        public GetUserDto UpdatedBy { get; set; }
    }
}
