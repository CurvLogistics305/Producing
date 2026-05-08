namespace ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerCreditApplication.CreditSupplierReference
{
    public class CreateCreditSupplierReferenceDto
    {
        public string SupplierName { get; set; }
        public string SupplierAddress { get; set; }
        public string City { get; set; }
        public string State { get; set; }

        //NOTE: Spo dihet mos o back end only
        public int? CustomerCreditApplicationId { get; set; }
    }
}
