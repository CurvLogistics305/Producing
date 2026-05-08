using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers.CustomerCredit
{
    public class CustomerCreditStatus
    {
        [Key]
        public int CustomerCreditStatusId { get; set; }

        [Required]
        public string Name { get; set; }

        public string? Description { get; set; }
    }
}