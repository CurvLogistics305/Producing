using ProducingAPI.Core.Domain.DTOs.BaseDTO;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounts;
using ProducingAPI.Core.Domain.DTOs.Entities.Carrier.Authority;
using ProducingAPI.Core.Domain.DTOs.Entities.Insurances.BusinessClaims;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Carrier
{
    public class UpdateCarrierDto : BaseEntityDto
    {
        public string Name { get; set; }

        public int? CarrierStatusId { get; set; }
        public string FederalEIN { get; set; }
        public string Arb { get; set; }
        public string Type { get; set; }
        public string McNumber { get; set; }
        public string DotNumber { get; set; }
        public string VatNumber { get; set; }

        public int ClaimId { get; set; }
        public int BillingId { get; set; }
        public CreateOrSelectBusinessClaimDto? Claim { get; set; }

        public int CustomerContactId { get; set; }
        public int ContactOwnerId { get; set; }

        public int? ParentAccountId { get; set; }
        public CreateOrSelectAccountDto? ParentAccount { get; set; }

        public int? AuthorityId { get; set; }
        public CreateOrSelectAuthorityDto? Authority { get; set; }

        public string ImageUrl { get; set; }

        public List<int> ContactInfoIds { get; set; } = [];
        public List<int> AddressIds { get; set; } = [];
        public List<int> EmailIds { get; set; } = [];
        public List<int> PhoneIds { get; set; } = [];

        public ICollection<string> ScacIds { get; set; }
        public ICollection<int> EquipmentIds { get; set; }
        public ICollection<string> InsuranceIds { get; set; }
        public ICollection<int> PaymentMethodIds { get; set; }
        public ICollection<int> PaymentTermIds { get; set; }
        public ICollection<int> ModeIds { get; set; }
        public ICollection<string> CarrierServiceIds { get; set; }
        public ICollection<int> AllowedCurrencyIds { get; set; }
        public ICollection<int> OfferContactIds { get; set; }
    }
}
