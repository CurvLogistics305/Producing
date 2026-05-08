using ProducingAPI.Core.Domain.DTOs.QueryParameters;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Orders.QueryParameters
{
    public class OrderQueryParameters : PagedQueryParametersBase
    {
        public int? LegacyPO { get; set; }

        public int? PONumber { get; set; }
        public string CustomId { get; set; }
        public int? OrderStatusId { get; set; }

        public int? BuyerCustomerId { get; set; }
        public int? GrowerCustomerId { get; set; }

        public int? CarrierId { get; set; }

        public bool? IsReceived { get; set; }

        public string? CustomerPONumber { get; set; }
        public string? ShipperPONumber { get; set; }

        public string? ScopedUserId { get; set; }
    }
}


//public DateTime? StartDateFrom { get; set; }
//public DateTime? StartDateTo { get; set; }

//public DateTime? EndDateFrom { get; set; }
//public DateTime? EndDateTo { get; set; }


//public int? ShipperVendorCustomerId { get; set; }
