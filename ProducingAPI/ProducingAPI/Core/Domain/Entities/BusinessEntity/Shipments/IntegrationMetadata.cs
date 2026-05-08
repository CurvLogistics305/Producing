using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments
{
    public class IntegrationMetadata
    {
        [Key]
        public int IntegrationMetadataId { get; set; }

        public string Type { get; set; }
        public string CurrentLocation { get; set; }
        public string Status { get; set; }
        public string YardLocation { get; set; }
        public string ContainerTerminal { get; set; }

        // Foreign key for Destination
        public int? DestinationId { get; set; }
        [ForeignKey("DestinationId")]
        public Destination Destination { get; set; }

        //public ICollection<ShipmentDate> ShipmentDates { get; set; }
        public ICollection<IntegrationMetadataShipmentDate> IntegrationMetadataShipmentDates { get; set; }
    }
}

// Foreign keys with ShipmentDate references
//public int ReportedAtId { get; set; }
//[ForeignKey("ReportedAtId")]
//public ShipmentDate ReportedAt { get; set; }

//public int EmptyReturnDateId { get; set; }
//[ForeignKey("EmptyReturnDateId")]
//public ShipmentDate EmptyReturnDate { get; set; }

//public int PerdiemStartDateId { get; set; }
//[ForeignKey("PerdiemStartDateId")]
//public ShipmentDate PerdiemStartDate { get; set; }

//public int FullOutgateDateId { get; set; }
//[ForeignKey("FullOutgateDateId")]
//public ShipmentDate FullOutgateDate { get; set; }

//public int CutoffDateId { get; set; }
//[ForeignKey("CutoffDateId")]
//public ShipmentDate CutoffDate { get; set; }

//public int LoadingDateId { get; set; }
//[ForeignKey("LoadingDateId")]
//public ShipmentDate LoadingDate { get; set; }

//public int EarliestReturnDateId { get; set; }
//[ForeignKey("EarliestReturnDateId")]
//public ShipmentDate EarliestReturnDate { get; set; }

//public int EmptyContainerPickupId { get; set; }
//[ForeignKey("EmptyContainerPickupId")]
//public ShipmentDate EmptyContainerPickup { get; set; }

//public int FullIngateDateId { get; set; }
//[ForeignKey("FullIngateDateId")]
//public ShipmentDate FullIngateDate { get; set; }