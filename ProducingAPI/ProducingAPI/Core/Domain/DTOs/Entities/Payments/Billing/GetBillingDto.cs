namespace ProducingAPI.Core.Domain.DTOs.Entities.Payments.Billing
{
    public class GetBillingDto
    {
        public int BillingId { get; set; }
        public string FaxNumber { get; set; }
        public string ToName { get; set; }
        public decimal CreditLimit { get; set; }
        public bool ThirdParty { get; set; }
        public string CareOf { get; set; }
        public int PaymentTermId { get; set; }
        public int BillingAddressId { get; set; }
        public int BillingEmailId { get; set; }
        public int BillingPhoneId { get; set; }
        public string Instructions { get; set; }
        public bool CustomerPaysUnloading { get; set; }
        public int BillingContactId { get; set; }
        public bool Deleted { get; set; }
        public int CustomerId { get; set; }
    }
}
