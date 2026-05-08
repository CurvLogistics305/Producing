namespace ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerCustomerRole
{
    public class BulkAssignCustomerRolesDto
    {
        public int CustomerId { get; set; }
        public List<int> RoleIds { get; set; }
    }
}
