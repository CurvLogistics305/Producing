using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductPackages
{
    public class Traceability
    {
        [Key]
        public int TraceabilityId { get; set; }
        public string BaseIdName { get; set; }
        public string AltBaseIdName { get; set; }
        public string SecondaryIdName { get; set; }
        public string AltSecondaryIdName { get; set; }
        public string TertiaryIdName { get; set; }
        public string AltTertiaryIdName { get; set; }
    }
}
