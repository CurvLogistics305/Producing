using ProducingAPI.Core.Domain.DTOs.Entities.Contact.ContactInfo;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Insurances.BusinessClaims
{
    public class GetBusinessClaimDto
    {
        public int ClaimId { get; set; }
        public string ClaimName { get; set; }
        public string Description { get; set; }
        public string FaxNumber { get; set; }

        public int ContactInfoId { get; set; } //a.k.a BillingContactId -> go to ContactInfo
        public GetContactInfoDto ContactInfo { get; set; }
    }
}
