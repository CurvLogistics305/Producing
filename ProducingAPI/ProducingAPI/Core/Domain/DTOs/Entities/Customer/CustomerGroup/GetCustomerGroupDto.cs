namespace ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerGroup
{
    public class GetCustomerGroupDto
    {
        public int CustomerId { get; set; }
        //public string CustomerName { get; set; }  // For convenience
        public int GroupId { get; set; }
        //public string GroupName { get; set; }     // For convenience
        public DateTime AssignedOn { get; set; }
        public string Role { get; set; }
        public string Status { get; set; }
    }
}
