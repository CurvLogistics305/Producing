using ProducingAPI.Core.Domain.Entities.BusinessEntity.Locations;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Dates;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments
{
    public class ShipmentStatus
    {
        [Key]
        public int ShipmentStatusId { get; set; }

        [Required]
        public string StatusCode { get; set; }
        public string Notes { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }

        //public int LocationId { get; set; }
        //[ForeignKey("LocationId")]
        //public Location Location { get; set; }

        //public int NextLocationId { get; set; }
        //[ForeignKey("NextLocationId")]
        //public Location NextLocation { get; set; }

        public string NextLocationType { get; set; }

        public int GlobalLocationId { get; set; }

        //public int StatusDateId { get; set; }
        //[ForeignKey("StatusDateId")]
        //public ShipmentDate StatusDate { get; set; }

        //public int DeliveredDateId { get; set; }
        //[ForeignKey("DeliveredDateId")]
        //public ShipmentDate DeliveredDate { get; set; }

        //public int DispatchedDateId { get; set; }
        //[ForeignKey("DispatchedDateId")]
        //public ShipmentDate DispatchedDate { get; set; }

        public int RunningLateId { get; set; }
        [ForeignKey("RunningLateId")]
        public RunningLate RunningLate { get; set; }

        // Collection of Locations, each having a LocationType (Origin, Destination, etc.)
        public ICollection<Location> Locations { get; set; }
        // Collection of ShipmentDates with the Type field identifying each date's role
        public ICollection<ShipmentStartDate> ShipmentStartDates { get; set; }
    }
}
