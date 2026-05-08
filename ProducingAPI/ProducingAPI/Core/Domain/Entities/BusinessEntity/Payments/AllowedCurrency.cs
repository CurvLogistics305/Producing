using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments
{
    public class AllowedCurrency
    {
        [Key]
        public int AllowedCurrencyId { get; set; }
        public int Key { get; set; }
        public string Value { get; set; }
        public string DisplayName { get; set; }
        public bool DefaultCurrency { get; set; }

        public int CustomerId { get; set; }
        [ForeignKey("CustomerId")]
        public Customer Customer { get; set; }
    }
}
