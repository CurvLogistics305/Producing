using ProducingAPI.Core.Domain.Entities.Base;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Accounts;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets.Equipments;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Insurances;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Carriers
{
    public class Carrier : BaseEntity
    {
        [Required]
        public int CarrierId { get; set; }

        [Required]
        public string Name { get; set; }

        public int? CarrierStatusId { get; set; }
        [ForeignKey("CarrierStatusId")]
        public CarrierStatus Status { get; set; }

        public string FederalEIN { get; set; }
        //Arbitrary Change
        public string Arb { get; set; }

        public string Type { get; set; }

        public string McNumber { get; set; }
        public string DotNumber { get; set; }
        public string VatNumber { get; set; }

        //NOTE: RENAME GJITHKA?
        public int? ClaimId { get; set; }
        [ForeignKey("ClaimId")]
        public BusinessClaim Claim { get; set; }

        public int? BillingId { get; set; }
        [ForeignKey("BillingId")]
        public Billing Billing { get; set; }

        public int? ParentAccountId { get; set; }

        [ForeignKey("ParentAccountId")]
        public Account ParentAccount { get; set; }

        public int? AuthorityId { get; set; }

        [ForeignKey("AuthorityId")]
        public Authority Authority { get; set; }

        public string ImageUrl { get; set; }

        public ICollection<CarrierContact> CarrierContacts { get; set; }

        public ICollection<Scac> Scac { get; set; }

        public ICollection<Equipment> Equipments { get; set; }
        public ICollection<Insurance> Insurances { get; set; }
        public ICollection<PaymentMethod> PaymentMethods { get; set; }
        public ICollection<PaymentTerm> PaymentTerms { get; set; }
        public ICollection<Mode> Modes { get; set; }
        public ICollection<CarrierService> CarrierServices { get; set; }
        public ICollection<AllowedCurrency> AllowedCurrencies { get; set; }
        public ICollection<OfferContact> OfferContacts { get; set; }

        public ICollection<Address> Addresses { get; set; }
        public ICollection<Email> Emails { get; set; }
        public ICollection<Phone> Phones { get; set; }
    }
}

//public int ContactInfoId { get; set; }

//[ForeignKey("ContactInfoId")]
//public ContactInfo ContactInfo { get; set; }

//public int CarrierContactId { get; set; }
//[ForeignKey("CarrierContactId")]
//public CarrierContact CarrierContact { get; set; }

//public int ContactOwnerId { get; set; }
//[ForeignKey("ContactOwnerId")]
//public ContactOwner ContactOwner { get; set; }