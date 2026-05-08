using ProducingAPI.Core.Domain.Entities.BusinessEntity.Accounts;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders.Flexes
{
    public class FlexAttribute
    {
        [Key]
        public int FlexAttributeId { get; set; }

        public string Type { get; set; } // "Origin", "Destination", or other

        public bool Active { get; set; }

        public bool Value { get; set; }

        public int FieldId { get; set; }
        [ForeignKey("FieldId")]
        public Field Field { get; set; }

        public int AccountId { get; set; }
        [ForeignKey("AccountId")]
        public Account Account { get; set; }

        public int? OrderId { get; set; }
        [ForeignKey("OrderId")]
        public Order Order { get; set; }
    }
}
