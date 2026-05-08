namespace ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerGroup
{
    public class CreateCustomerGroupDto
    {
        public int CustomerId { get; set; }
        public int GroupId { get; set; }
        public DateTime AssignedOn { get; set; }
        public string Role { get; set; }
        public string Status { get; set; }
    }
}
