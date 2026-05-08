using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers
{
    public class CustomerStatus
    {
        [Key]
        public int CustomerStatusId { get; set; }
        public string StatusName { get; set; }
        public string? Notes { get; set; }
    }
}
