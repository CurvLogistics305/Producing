namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers.CustomerCredit
{
    public class CreditSupplierReference
    {
        public int CreditSupplierReferenceId { get; set; }
        public string SupplierName { get; set; }
        public string SupplierAddress { get; set; }
        public string City { get; set; }
        public string State { get; set; }

        // FK to Credit Application
        public int CustomerCreditApplicationId { get; set; }
        public CustomerCreditApplication CustomerCreditApplication { get; set; }
    }
}
