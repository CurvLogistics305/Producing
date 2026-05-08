using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes
{
    public class Lane
    {
        [Key]
        public int LaneId { get; set; }
        public string Start { get; set; }
        public string End { get; set; }

        public ICollection<Order> Orders { get; set; }
    }
}
