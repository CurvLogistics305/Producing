namespace ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerRole
{
    public class GetCustomerRoleDto
    {
        public int CustomerRoleId { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
    }
}
