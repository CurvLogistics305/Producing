namespace ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderCost
{
    public class CreateOrderCostDto
    {
        public int OrderId { get; set; }
        public int CostId { get; set; }

        public DateTime AppliedOn { get; set; }
    }
}
