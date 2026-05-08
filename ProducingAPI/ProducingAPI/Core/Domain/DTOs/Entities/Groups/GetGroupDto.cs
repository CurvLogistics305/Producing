using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerGroup;
using ProducingAPI.Core.Domain.DTOs.Entities.Groups.UserGroup;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Groups
{
    public class GetGroupDto
    {
        public int GroupId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Deleted { get; set; }
        public ICollection<GetUserGroupDto> UserGroups { get; set; } // Related UserGroup IDs
        public ICollection<GetCustomerGroupDto> CustomerGroups { get; set; } // Related CustomerGroup IDs
    }
}
