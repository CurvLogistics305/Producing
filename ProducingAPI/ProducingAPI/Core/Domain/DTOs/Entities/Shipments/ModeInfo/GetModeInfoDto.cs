namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.ModeInfo
{
    public class GetModeInfoDto
    {
        public int ModeInfoId { get; set; }
        public string SegmentId { get; set; }
        public string ContainerNumber { get; set; }
        public string BookingNumber { get; set; }
        public string Mode { get; set; }
        public string ServiceType { get; set; }
        public string MasterBillOfLading { get; set; }
        public decimal TotalLinearFeet { get; set; }
        public int SteamShipLineId { get; set; }  // Injected SteamShipLine DTO
        public int IntegrationMetadataId { get; set; }  // Injected IntegrationMetadata DTO
        public int PaymentTermId { get; set; }  // Injected PaymentTerm DTO
        public int TotalSegmentValueId { get; set; }  // Injected TotalSegmentValue DTO
        public ICollection<int> HoldIds { get; set; }  // NOTE: spo dihet, Collection of Holds
    }
}
