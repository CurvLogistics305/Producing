namespace ProducingAPI.Core.Domain.DTOs.Entities.Carrier.Authority
{
    public class CreateOrSelectAuthorityDto
    {
        public int? AuthorityId { get; set; }
        public string CommonAuthority { get; set; }
        public string ContractAuthority { get; set; }
    }
}
