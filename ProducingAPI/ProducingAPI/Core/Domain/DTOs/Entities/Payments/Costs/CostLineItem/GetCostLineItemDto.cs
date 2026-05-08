namespace ProducingAPI.Core.Domain.DTOs.Entities.Payments.Costs.CostLineItem
{
    public class GetCostLineItemDto
    {
        public int CostLineItemId { get; set; }
        public string Type { get; set; }
        public string Code { get; set; }
        public string RateQualifier { get; set; }
        public decimal Amount { get; set; }
        public int Qty { get; set; }
        public decimal Price { get; set; }
        public bool Billable { get; set; }
        public string Notes { get; set; }
        public int CostId { get; set; }
    }
}
