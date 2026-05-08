namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers
{
    public class CustomerCustomerRole
    {
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        public int CustomerRoleId { get; set; }
        public CustomerRole Role { get; set; }
    }
}
