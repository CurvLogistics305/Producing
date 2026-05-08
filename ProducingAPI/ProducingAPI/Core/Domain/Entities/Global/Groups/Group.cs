using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;
using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.Global.Groups
{
    public class Group
    {
        [Key]
        public int GroupId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Deleted { get; set; }

        // Relationship with UserGroup
        public ICollection<UserGroup> UserGroups { get; set; }

        // Relationship with CustomerGroup
        public ICollection<CustomerGroup> CustomerGroups { get; set; }
    }
}
