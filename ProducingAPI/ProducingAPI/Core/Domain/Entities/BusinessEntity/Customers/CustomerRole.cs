using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers
{
    public class CustomerRole
    {
        [Key]
        public int CustomerRoleId { get; set; }

        [Required]
        public string Name { get; set; }   // e.g. "Buyer", "Shipper Vendor"

        public string? Description { get; set; }

        // Future: permissions, flags, etc.

        public ICollection<CustomerCustomerRole> CustomerRoles { get; set; }
    }
}
