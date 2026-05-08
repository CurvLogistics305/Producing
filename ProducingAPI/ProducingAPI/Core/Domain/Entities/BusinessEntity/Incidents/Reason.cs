using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Incidents
{
    public class Reason
    {
        [Key]
        public int ReasonId { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
        public string EdiCode { get; set; }
    }
}
