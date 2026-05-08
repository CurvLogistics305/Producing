using ProducingAPI.Core.Domain.Entities.BusinessEntity.Locations;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Thresholds;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments
{
    public class RunningLate
    {
        [Key]
        public int RunningLateId { get; set; }
        public string LateType { get; set; }
        public int LateDuration { get; set; }
        public string LateDurationString { get; set; }

        public int NextLocationId { get; set; }
        [ForeignKey("NextLocationId")]
        public Location NextLocation { get; set; }

        public string NextLocationType { get; set; }
        public string NextLocationEta { get; set; }
        public string NextLocationTimeZone { get; set; }
        public string NextLocationName { get; set; }
        public string NextLocationEtaDate { get; set; }
        public string NextLocationAppointmentDate { get; set; }
        public string NextLocationAppointment { get; set; }

        public int LateThresholdId { get; set; }
        [ForeignKey("LateThresholdId")]
        public LateThreshold LateThresholds { get; set; }

        public bool IsApproachingLate { get; set; }
        public string StatusKey { get; set; }

        public string LastUpdatedOn { get; set; }
    }
}
