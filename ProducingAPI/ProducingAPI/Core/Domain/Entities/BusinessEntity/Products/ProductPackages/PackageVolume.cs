using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.Packages
{
    public class PackageVolume
    {
        [Key]
        public int PackageVolumeId { get; set; }
        public double Amount { get; set; }
        public string Unit { get; set; }
    }
}
