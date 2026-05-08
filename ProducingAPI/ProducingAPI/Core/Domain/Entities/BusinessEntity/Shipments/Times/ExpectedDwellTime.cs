using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Times
{
    public class ExpectedDwellTime
    {
        [Key]
        public int ExpectedDwellTimeId { get; set; }
        public int Value { get; set; }
        public string Units { get; set; }
    }
}
