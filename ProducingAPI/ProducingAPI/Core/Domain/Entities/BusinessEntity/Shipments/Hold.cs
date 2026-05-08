using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Dates;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments
{
    public class Hold
    {
        [Key]
        public string HoldId { get; set; }
        public string SourceId { get; set; }
        public double AmountDue { get; set; }
        public string Type { get; set; }
        public string Category { get; set; }
        public string Currency { get; set; }

        public int CreatedAtId { get; set; }
        [ForeignKey("CreatedAtId")]
        public ShipmentStartDate CreatedAt { get; set; }
        public int ResolvedAtId { get; set; }
        [ForeignKey("ResolvedAtId")]
        public ShipmentStartDate ResolvedAt { get; set; }

        //NOTE: munet mu dasht modeinfo
    }
}
