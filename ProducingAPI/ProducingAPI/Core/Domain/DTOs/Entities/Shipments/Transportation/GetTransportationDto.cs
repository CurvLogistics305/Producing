using ProducingAPI.Core.Domain.DTOs.BaseDTO;
using ProducingAPI.Core.Domain.DTOs.Entities.Carrier;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Transportation
{
    public class GetTransportationDto : BaseEntityDto
    {
        public int TransportationId { get; set; }

        public string? TransportCode { get; set; }

        public int? CarrierId { get; set; }
        public GetCarrierDto? Carrier { get; set; }
        public string? CarrierEmail { get; set; }

        public string? FreightUOM { get; set; }
        public decimal? FreightCost { get; set; }
        public decimal? FreightPrice { get; set; }
        public string? FreightBilling { get; set; } // FOB / Delivered

        public string? VehicleNumber { get; set; }
        public string? TrailerNumber { get; set; }
        public string? InvoiceNumber { get; set; }

        public bool AccountingHold { get; set; }
        public bool HideCarrier { get; set; }

        public string CarrierName { get; set; }
        public string? FreightMethod { get; set; }
        public string? RecorderNumber { get; set; }
        public string? Temperature { get; set; }

        //public int OrderId { get; set; }
    }
}
