namespace ProducingAPI.Core.Domain.DTOs.Entities.Payments.Costs
{
    public class GetCostDto
    {
        public int CostId { get; set; }
        public string Type { get; set; }
        public string Notes { get; set; }
        public decimal SubTotal { get; set; }
        //public decimal TotalTax { get; set; }
        public decimal Amount { get; set; }
        public decimal TotalAmount { get; set; }
        public bool Billable { get; set; }
        public string Description { get; set; }
        public ICollection<int> CostLineItemIds { get; set; }
    }
}
