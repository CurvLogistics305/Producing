using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.Metrics;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.Packages;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Temperatures;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductPackages
{
    public class Package
    {
        [Key]
        public int PackageId { get; set; }

        public double Height { get; set; }
        public double Width { get; set; }
        public double Length { get; set; }

        public string Unit { get; set; }
        public string PackageUnit { get; set; }
        public int Qty { get; set; }
        public int Ti { get; set; }
        public int High { get; set; }
        public bool IsBaseUnit { get; set; }
        public bool IsStackable { get; set; }
        public int MaxStackCount { get; set; }
        public string Nmfc { get; set; }
        public string NmfcSub { get; set; }
        public string FreightClass { get; set; }

        public int PackageValueId { get; set; }
        [ForeignKey("PackageValueId")]
        public PackageValue PackageValue { get; set; }
        public int TemperatureId { get; set; }
        [ForeignKey("TemperatureId")]
        public Temperature TemperatureInstructions { get; set; }
        public int PackageVolumeId { get; set; }
        [ForeignKey("PackageVolumeId")]
        public PackageVolume PackageVolume { get; set; }

        public bool Deleted { get; set; }

        //NOTE: qetyne dyjav spi dihet
        public ICollection<ProductDetail> ProductDetails { get; set; }
        public ICollection<Weight> Weights { get; set; }
        public ICollection<ProductPackage> ProductPackages { get; set; }
    }
}
