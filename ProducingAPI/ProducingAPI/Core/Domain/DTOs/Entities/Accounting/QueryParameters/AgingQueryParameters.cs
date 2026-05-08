using ProducingAPI.Core.Domain.DTOs.QueryParameters;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Accounting.QueryParameters
{
    public class AgingQueryParameters : PagedQueryParametersBase
    {
        public int? BuyerCustomerId { get; set; }
        public string? InvoiceNumber { get; set; } // PickupNumber
    }
}
