using ProducingAPI.Core.Domain.Entities.BusinessEntity.Accounts;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Factors
{
    public class Factor
    {
        [Key]
        public int FactorId { get; set; }

        [Required]
        public string Name { get; set; }

        public int FactorStatusId { get; set; }
        [ForeignKey("FactorStatusId")]
        public FactorStatus FactorStatus { get; set; }

        public int ContactId { get; set; }
        [ForeignKey("ContactId")]
        public CustomerContact Contact { get; set; }

        public int ParentAccountId { get; set; }
        [ForeignKey("ParentAccountId")]
        public Account ParentAccount { get; set; }

        public int ContactOwnerId { get; set; }
        [ForeignKey("ContactOwnerId")]
        public ContactOwner ContactOwner { get; set; }

        public ICollection<PaymentMethod> PaymentMethods { get; set; }
        public ICollection<Address> Addresses { get; set; }
        public ICollection<Email> Emails { get; set; }
        public ICollection<Phone> Phones { get; set; }
    }
}
