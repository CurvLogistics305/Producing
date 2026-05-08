namespace ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerStatus
{
    public class GetCustomerStatusDto
    {
        public int CustomerStatusId { get; set; }
        public string StatusName { get; set; }
        public string? Notes { get; set; }
    }
}
