using ProducingAPI.Core.Domain.Entities.Global.Groups;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers
{
    public class CustomerGroup
    {
        public int CustomerId { get; set; }
        [ForeignKey("CustomerId")]
        public Customer Customer { get; set; }

        public int GroupId { get; set; }
        [ForeignKey("GroupId")]
        public Group Group { get; set; }

        // Additional properties can be added here, e.g., created date, etc.
        public DateTime AssignedOn { get; set; } // Example additional field
        public string Role { get; set; }
        public string Status { get; set; } // Active, Inactive, etc.
    }
}
