namespace ProducingAPI.Core.Domain.DTOs.Entities.Insurances.BusinessClaims
{
    public class CreateOrSelectBusinessClaimDto
    {
        public int? ClaimId { get; set; } // If null -> create a new claim

        // These fields are only used when creating a new claim
        public string ClaimName { get; set; }
        public string Description { get; set; }
        public string FaxNumber { get; set; }
        public int ContactInfoId { get; set; }
    }
}
