namespace ProducingAPI.Core.Domain.DTOs.Entities.Insurances.BusinessClaims
{
    public class UpdateBusinessClaimDto
    {
        public string ClaimName { get; set; }
        public string Description { get; set; }
        public string FaxNumber { get; set; }
        public int ContactInfoId { get; set; }
    }
}
