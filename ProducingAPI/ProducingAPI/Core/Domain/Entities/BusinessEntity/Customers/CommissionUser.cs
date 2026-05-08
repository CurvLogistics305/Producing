using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers
{
    public class CommissionUser
    {
        [Key]
        public int CommissionUserId { get; set; }
        public string Name { get; set; }
    }
}
