using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments
{
    public class ModeInfo
    {
        [Key]
        public int ModeInfoId { get; set; }
        public string SegmentId { get; set; }
        public string ContainerNumber { get; set; }
        public string BookingNumber { get; set; }
        public string Mode { get; set; }
        public string ServiceType { get; set; }
        public string MasterBillOfLading { get; set; }
        public decimal TotalLinearFeet { get; set; }

        public int SteampShipLineId { get; set; }
        [ForeignKey("SteampShipLineId")]
        public SteamShipLine SteamShipLine { get; set; }

        public int IntegrationMetadataId { get; set; }
        [ForeignKey("IntegrationMetadataId")]
        public IntegrationMetadata IntegrationMetadata { get; set; }

        public int PaymentTermId { get; set; }
        [ForeignKey("PaymentTermId")]
        public PaymentTerm PaymentTerm { get; set; }

        public int TotalSegmentValueId { get; set; }
        [ForeignKey("TotalSegmentValueId")]
        public TotalSegmentValue TotalSegmentValue { get; set; }

        //NOTE: Spo Dihet, nese vyn kjo, nHold duhet mu shtu ModeInfoId
        public ICollection<Hold> Holds { get; set; }
    }
}
