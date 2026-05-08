using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Times
{
    public class LayoverTime
    {
        [Key]
        public int LayoverTimeId { get; set; }
        public int Value { get; set; }
        public string Units { get; set; }
    }
}
