namespace ProducingAPI.Core.Domain.DTOs.Entities.Accounting
{
    public class DetailedAgingDto
    {
        public DateTime AsOfDate { get; set; }
        public List<AgingCustomerGroupDto> Customers { get; set; } = [];
    }
}
