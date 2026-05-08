using ProducingAPI.Core.Domain.Entities.Base;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity
{
    public class Note : BaseEntity
    {
        [Key]
        public int NoteId { get; set; }

        public string Content { get; set; } = string.Empty;

        public int OrderId { get; set; }

        [ForeignKey(nameof(OrderId))]
        public Order? Order { get; set; }
    }
}
