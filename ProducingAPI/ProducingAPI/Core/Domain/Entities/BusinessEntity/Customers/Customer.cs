using ProducingAPI.Core.Domain.Entities.Base;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Accounts;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using ProducingAPI.Core.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers
{
    public class Customer : BaseEntity
    {
        [Key]
        public int CustomerId { get; set; }

        [Required]
        public string Name { get; set; }

        public string TaxId { get; set; }

        public decimal? Balance { get; set; } = 0;

        public int CustomerStatusId { get; set; }
        [ForeignKey("CustomerStatusId")]
        public CustomerStatus CustomerStatus { get; set; }

        public bool PaysUnloading { get; set; }
        public bool AutoInvoice { get; set; }
        public bool InvoiceWithoutDocument { get; set; }
        public string? ExtraInformation { get; set; }

        //public int CustomerContactId { get; set; }
        //[ForeignKey("CustomerContactId")]
        //public CustomerContact Contact { get; set; }

        //public int ContactOwnerId { get; set; }
        //[ForeignKey("ContactOwnerId")]
        //public ContactOwner ContactOwner { get; set; }

        public int? ParentAccountId { get; set; }

        [ForeignKey("ParentAccountId")]
        public Account ParentAccount { get; set; }

        public string ImageUrl { get; set; }

        public ICollection<CustomerCustomerRole> CustomerRoles { get; set; }

        public ICollection<CustomerContact> CustomerContacts { get; set; }
        public ICollection<Commission> Commissions { get; set; }
        public ICollection<CustomerGroup> CustomerGroups { get; set; }
        public ICollection<Billing> Billings { get; set; }
        public ICollection<AllowedCurrency> AllowedCurrencies { get; set; }

        public ICollection<Address> Addresses { get; set; }
        public ICollection<Email> Emails { get; set; }
        public ICollection<Phone> Phones { get; set; }
    }
}

