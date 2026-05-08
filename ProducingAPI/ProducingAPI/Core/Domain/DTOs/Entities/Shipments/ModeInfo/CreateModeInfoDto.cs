namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.ModeInfo
{
    public class CreateModeInfoDto
    {
        public string SegmentId { get; set; }
        public string ContainerNumber { get; set; }
        public string BookingNumber { get; set; }
        public string Mode { get; set; }
        public string ServiceType { get; set; }
        public string MasterBillOfLading { get; set; }
        public decimal TotalLinearFeet { get; set; }
        public int SteampShipLineId { get; set; }
        public int IntegrationMetadataId { get; set; }
        public int PaymentTermId { get; set; }
        public int TotalSegmentValueId { get; set; }
    }
}
