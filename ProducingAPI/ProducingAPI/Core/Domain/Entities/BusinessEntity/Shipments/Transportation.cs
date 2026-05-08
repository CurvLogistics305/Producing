using ProducingAPI.Core.Domain.Entities.Base;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Carriers;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments
{
    public class Transportation : BaseEntity
    {
        [Key]
        public int TransportationId { get; set; }

        // Selectable Transport ID (your dropdown)
        public string TransportCode { get; set; }

        // Company (comes from Carrier)
        public int? CarrierId { get; set; }
        [ForeignKey("CarrierId")]
        public Carrier? Carrier { get; set; }

        public string CarrierEmail { get; set; }

        // Freight + Billing
        public string FreightUOM { get; set; } // Flat, Per Truck, etc.
        public decimal? FreightCost { get; set; }
        public decimal? FreightPrice { get; set; }

        public string FreightBilling { get; set; } // FOB or Delivered

        // Vehicle Stuff
        public string VehicleNumber { get; set; }
        public string TrailerNumber { get; set; }
        public string InvoiceNumber { get; set; }

        // Flags - suspect to be removed
        public bool AccountingHold { get; set; }
        public bool HideCarrier { get; set; }

        // Carrier Additional
        public string CarrierName { get; set; }
        public string FreightMethod { get; set; } // Truck, Rail, Air, etc.
        public string RecorderNumber { get; set; }
        public string? Temperature { get; set; }

        // Relation to Order
        //public int OrderId { get; set; }
        //[ForeignKey("OrderId")]
        //public Order Order { get; set; }
        public Order Order { get; set; }
    }
}
