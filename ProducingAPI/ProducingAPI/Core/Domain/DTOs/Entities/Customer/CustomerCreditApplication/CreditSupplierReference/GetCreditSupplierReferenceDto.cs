namespace ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerCreditApplication.CreditSupplierReference
{
    public class GetCreditSupplierReferenceDto
    {
        public int CreditSupplierReferenceId { get; set; }
        public string SupplierName { get; set; }
        public string SupplierAddress { get; set; }
        public string City { get; set; }
        public string State { get; set; }

        public int CustomerCreditApplicationId { get; set; }
        public GetCustomerCreditApplicationDto CustomerCreditApplication { get; set; }
    }
}
