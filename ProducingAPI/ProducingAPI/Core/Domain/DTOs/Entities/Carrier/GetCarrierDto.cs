using ProducingAPI.Core.Domain.DTOs.BaseDTO;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounts;
using ProducingAPI.Core.Domain.DTOs.Entities.Carrier.Authority;
using ProducingAPI.Core.Domain.DTOs.Entities.Carrier.CarrierContact;
using ProducingAPI.Core.Domain.DTOs.Entities.Carrier.CarrierStatus;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Address;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.ContactInfo;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.ContactOwner;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Email;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Phone;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerContact;
using ProducingAPI.Core.Domain.DTOs.Entities.Insurances.BusinessClaims;
using ProducingAPI.Core.Domain.DTOs.Entities.Payments.Billing;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Carrier
{
    public class GetCarrierDto : BaseEntityDto
    {
        public int CarrierId { get; set; }
        public string Name { get; set; }
        
        public int? CarrierStatusId { get; set; }
        public GetCarrierStatusDto? CarrierStatus { get; set; }

        public string FederalEIN { get; set; }
        public string Arb { get; set; }
        public string Type { get; set; }
        public string McNumber { get; set; }
        public string DotNumber { get; set; }
        public string VatNumber { get; set; }

        public int? ClaimId { get; set; }
        public GetBusinessClaimDto? Claim { get; set; }

        public int? BillingId { get; set; }
        public GetBillingDto? Billing { get; set; }

        //public int ContactInfoId { get; set; }
        //public GetContactInfoDto ContactInfo { get; set; }

        //public int? CustomerContactId { get; set; }
        //public GetCustomerContactDto CustomerContact { get; set; }
        //public int? CarrierContactId { get; set; }
        //public GetCarrierContactDto CarrierContact { get; set; }

        //public int? ContactOwnerId { get; set; }
        //public GetContactOwnerDto ContactOwner { get; set; }

        public int? ParentAccountId { get; set; }
        public GetAccountDto? ParentAccount { get; set; }

        public int? AuthorityId { get; set; }
        public GetAuthorityDto? Authority { get; set; }

        public string ImageUrl { get; set; }

        public List<GetCarrierContactDto> CarrierContacts { get; set; } = [];

        public List<int> ContactInfoIds { get; set; } = [];
        public List<GetContactInfoDto> ContactInfos { get; set; } = [];

        public List<int> AddressIds { get; set; }
        public List<GetAddressDto> Addresses { get; set; } = [];

        public List<int> EmailIds { get; set; }
        public List<GetEmailDto> Emails { get; set; } = [];

        public List<int> PhoneIds { get; set; }
        public List<GetPhoneDto> Phones { get; set; } = [];

        public ICollection<string> ScacIds { get; set; }
        public ICollection<int> EquipmentIds { get; set; }
        public ICollection<string> InsuranceIds { get; set; }
        public ICollection<int> ModeIds { get; set; }
        public ICollection<string> CarrierServiceIds { get; set; }
        public ICollection<int> AllowedCurrencyIds { get; set; }
        public ICollection<int> OfferContactIds { get; set; }
    }
}
