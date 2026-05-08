using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets.Vehicle
{
    public class MonetaryValue
    {
        [Key]
        public int MonetaryValueId { get; set; }
        public double Value { get; set; }
        public string Unit { get; set; }  // Example: "USD"
    }
}
