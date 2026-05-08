using ProducingAPI.Core.Domain.Entities.BusinessEntity.Locations;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Deliveries
{
    public class Delivery
    {
        [Key]
        public int DeliveryId { get; set; }

        public int? LocationId { get; set; }
        [ForeignKey("LocationId")]
        public Location Location { get; set; }

        //[Required]
        //public DateTime ExpectedDateTime { get; set; }

        public DateTime? PlannedDateTime { get; set; }

        public DateTime? ActualArrival { get; set; }
    }
}
