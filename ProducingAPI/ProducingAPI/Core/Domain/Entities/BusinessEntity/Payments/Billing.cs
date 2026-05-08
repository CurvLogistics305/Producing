using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments
{
    public class Billing
    {
        [Key]
        public int BillingId { get; set; }
        public string FaxNumber { get; set; }
        public string ToName { get; set; }
        public decimal CreditLimit { get; set; }
        public bool ThirdParty { get; set; }
        public string CareOf { get; set; }
        public int PaymentTermId { get; set; }
        [ForeignKey("PaymentTermId")]
        public PaymentTerm PayTerms { get; set; }

        public int BillingAddressId { get; set; }
        [ForeignKey("BillingAddressId")]
        public Address BillingAddress { get; set; }

        public int BillingEmailId { get; set; }
        [ForeignKey("BillingEmailId")]
        public Email BillingEmail { get; set; }

        public int BillingPhoneId { get; set; }
        [ForeignKey("BillingPhoneId")]
        public Phone BillingPhone { get; set; }
        public string Instructions { get; set; }
        public bool CustomerPaysUnloading { get; set; }

        public int BillingContactId { get; set; }
        [ForeignKey("BillingContactId")]
        public CustomerContact BillingContact { get; set; }

        public int CustomerId { get; set; }
        [ForeignKey("CustomerId")]
        public Customer Customer { get; set; }

        public bool Deleted { get; set; }
    }
}
