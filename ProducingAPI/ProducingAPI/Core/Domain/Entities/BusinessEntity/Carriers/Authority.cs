using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Carriers
{
    public class Authority
    {
        [Key]
        public int AuthorityId { get; set; }
        public string CommonAuthority { get; set; }
        public string ContractAuthority { get; set; }
    }
}
