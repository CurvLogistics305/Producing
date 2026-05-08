using ProducingAPI.Core.Domain.Entities.BusinessEntity.Locations;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductPackages;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.PickUps
{
    public class PickUpLocation
    {
        [Key]
        public int PickUpLocationId { get; set; }
        public int GlobalShipLocationId { get; set; }
        public string Name { get; set; }

        public int LocationId { get; set; }
        [ForeignKey("LocationId")]
        public Location Location { get; set; }

        public ICollection<ProductPickUpLocation> ProductPickUpLocations { get; set; }
    }
}
