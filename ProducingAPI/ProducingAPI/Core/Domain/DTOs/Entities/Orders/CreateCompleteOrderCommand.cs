using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using OPEntity = ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders.OrderProduct;
using OCEntity = ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders.OrderCost;
using OREntity = ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders.OrderRoute;
using OSEntity = ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders.OrderShipment;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Orders
{
    public class CreateCompleteOrderCommand
    {
        public Order Order { get; set; }
        public List<OPEntity> OrderProducts { get; set; } = [];
        //public List<OCEntity> OrderCosts { get; set; } = [];
        //public List<OREntity> OrderRoutes { get; set; } = [];
        //public List<OSEntity> OrderShipments { get; set; } = [];

        public int BuyerCustomerId { get; set; }
        public decimal TotalCost { get; set; }
    }
}
