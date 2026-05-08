using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ContactInfoEntity = ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation.ContactInfo;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Insurances
{
    public class BusinessClaim
    {
        [Key]
        public int ClaimId { get; set; }
        public string ClaimName { get; set; }
        public string Description { get; set; }
        public string FaxNumber { get; set; }
        public int? ContactInfoId { get; set; }
        [ForeignKey("ContactInfoId")]
        public ContactInfoEntity BillingContact { get; set; }
    }
}
