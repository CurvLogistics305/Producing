namespace ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderCost
{
    public class GetOrderCostDto
    {
        public int OrderCostId { get; set; }

        public int OrderId { get; set; }
        public int CostId { get; set; }

        public DateTime AppliedOn { get; set; }
    }
}
