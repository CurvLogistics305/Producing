using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Factors
{
    public class FactorStatus
    {
        [Key]
        public int FactorStatusId { get; set; }
        public string Notes { get; set; }
        public string Description { get; set; }
    }
}
