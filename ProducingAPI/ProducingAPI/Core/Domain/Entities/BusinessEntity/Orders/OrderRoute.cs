using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Route = ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes.Route;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders
{
    public class OrderRoute
    {
        [Key]
        public int OrderRouteId { get; set; }

        [Required]
        public int OrderId { get; set; }

        [ForeignKey("OrderId")]
        public Order Order { get; set; }

        [Required]
        public int RouteId { get; set; }

        [ForeignKey("RouteId")]
        public Route Route { get; set; }
    }
}
