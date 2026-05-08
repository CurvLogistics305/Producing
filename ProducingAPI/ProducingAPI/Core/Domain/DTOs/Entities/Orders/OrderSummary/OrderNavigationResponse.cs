namespace ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderSummary
{
    public class OrderNavigationResponse
    {
        public OrderSummaryDto Current { get; set; }

        // PO navigation
        public int? PreviousPO { get; set; }
        public int? NextPO { get; set; }

        // For UI like “2665 / 3000”
        public int MinPO { get; set; }
        public int MaxPO { get; set; }
    }
}
