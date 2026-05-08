using ProducingAPI.Core.Domain.DTOs.Entities.Accounts;
using ProducingAPI.Core.Domain.DTOs.Entities.Carrier.Authority;
using ProducingAPI.Core.Domain.DTOs.Entities.Carrier.CarrierContact;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Address;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.ContactOwner;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Email;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Phone;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerContact;
using ProducingAPI.Core.Domain.DTOs.Entities.Insurances.BusinessClaims;
using ProducingAPI.Core.Domain.DTOs.Entities.Payments.Billing;
using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Carrier
{
    public class CreateCompleteCarrierDto
    {
        public string Name { get; set; }
        public int? CarrierStatusId { get; set; }

        public string FederalEIN { get; set; }
        public string Arb { get; set; }
        public string Type { get; set; }

        public string McNumber { get; set; }
        public string DotNumber { get; set; }
        public string VatNumber { get; set; }
        public string ImageUrl { get; set; }

        public string CreatedById { get; set; } // Author of the creation

        public CreateOrSelectBusinessClaimDto Claim { get; set; }

        // NOTE: Billing is currently optional, revisit later
        public CreateBillingDto Billing { get; set; }
        //public int ContactInfoId { get; set; }
        public List<int> ContactInfoIds { get; set; } = [];
        //public CreateCarrierContactDto CarrierContact { get; set; }
        //public CreateContactOwnerDto ContactOwner { get; set; }

        public List<int> AddressIds { get; set; }
        public List<GetAddressDto> Addresses { get; set; } = [];

        public List<int> EmailIds { get; set; }
        public List<GetEmailDto> Emails { get; set; } = [];

        public List<int> PhoneIds { get; set; }
        public List<GetPhoneDto> Phones { get; set; } = [];

        public CreateOrSelectAccountDto ParentAccount { get; set; }

        public CreateOrSelectAuthorityDto Authority { get; set; }

        // Navigation properties (Deferred handling)
        public List<int> ScacIds { get; set; } = [];
        public List<int> EquipmentIds { get; set; } = [];
        public List<int> InsuranceIds { get; set; } = [];
        public List<int> PaymentMethodIds { get; set; } = [];
        public List<int> PaymentTermIds { get; set; } = [];
        public List<int> ModeIds { get; set; } = [];
        public List<int> CarrierServiceIds { get; set; } = [];
        public List<int> AllowedCurrencyIds { get; set; } = [];
        public List<int> OfferContactIds { get; set; } = [];
    }
}
