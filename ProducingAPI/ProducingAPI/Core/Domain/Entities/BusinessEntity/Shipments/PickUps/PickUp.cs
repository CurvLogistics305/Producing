using ProducingAPI.Core.Domain.Entities.BusinessEntity.Locations;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.PickUps
{
    public class PickUp
    {
        [Key]
        public int PickUpId { get; set; }

        public int? LocationId { get; set; }
        [ForeignKey("LocationId")]
        public Location Location { get; set; }

        //[Required]
        //public DateTime ExpectedDateTime { get; set; }

        public DateTime? PlannedDateTime { get; set; }

        public DateTime? ActualArrival { get; set; }
    }
}
