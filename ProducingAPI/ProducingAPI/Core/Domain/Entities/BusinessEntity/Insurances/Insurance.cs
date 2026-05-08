using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Insurances
{
    public class Insurance
    {
        [Key]
        public string InsuranceId { get; set; }
        public string InsuranceType { get; set; }
        public int Amount { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string Provider { get; set; }
        public string Producer { get; set; }
        public string Notes { get; set; }
        public int PolicyNo { get; set; }
        public string State { get; set; }
        public bool RefCoverage { get; set; }
        public bool Deleted { get; set; }
    }
}
