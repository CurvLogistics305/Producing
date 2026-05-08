using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets
{
    public class Tracking
    {
        [Key]
        public int TrackingId { get; set; }
        public string Description { get; set; }
        public string Source { get; set; }
        public int Frequency { get; set; }
        public bool IsTracking { get; set; }
        public bool IsTrackable { get; set; }
        public double DeltaDistance { get; set; }
        public double DeltaTime { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime DeviceCreatedOn { get; set; }

        public int AddressId { get; set; }
        [ForeignKey("AddressId")]
        public Address Address { get; set; }

        public int RouteStepId { get; set; }
        [ForeignKey("RouteStepId")]
        public RouteStep RouteStep { get; set; }

        public int LastEtaDetailId { get; set; }
        [ForeignKey("LastEtaDetailId")]
        public LastEtaDetail LastEtaDetail { get; set; }
    }
}
