using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments
{
    public class PaymentMethod
    {
        [Key]
        public int PaymentMethodId { get; set; }
        public string PaymentType { get; set; }
        public string PayTo { get; set; }
        public string BankName { get; set; }
        public int RoutingNumber { get; set; }
        public int AccountNumber { get; set; }
        public string Factor { get; set; }
        public string AccountType { get; set; }

        public int AddressId { get; set; }
        [ForeignKey("AddressId")]
        public Address Address { get; set; }
        public string Currency { get; set; }
        public bool Deleted { get; set; }
    }
}
