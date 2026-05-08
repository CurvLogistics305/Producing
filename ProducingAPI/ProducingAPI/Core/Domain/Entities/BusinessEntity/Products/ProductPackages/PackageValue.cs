using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.Packages
{
    public class PackageValue
    {
        [Key]
        public int PackageValueId { get; set; }
        public string Currency { get; set; }
        public double Amount { get; set; }
    }
}
