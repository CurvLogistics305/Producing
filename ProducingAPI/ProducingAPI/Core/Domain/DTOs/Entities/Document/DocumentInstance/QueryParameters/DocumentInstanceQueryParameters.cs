using ProducingAPI.Core.Domain.DTOs.QueryParameters;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Document.DocumentInstance.QueryParameters
{
    public class DocumentInstanceQueryParameters : PagedQueryParametersBase
    {
        public string? Title { get; set; }
        public string? Status { get; set; }
        public int? DocumentTemplateId { get; set; }
        public int? OrderId { get; set; }
        public int? ShipmentId { get; set; }
        public int? CustomerId { get; set; }

        public int? CustomerCreditApplicationId { get; set; }

        public string? Mode { get; set; }
    }
}
