using ProducingAPI.Core.Domain.DTOs.QueryParameters;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Document.QueryParameters
{
    public class DocumentQueryParameters : PagedQueryParametersBase
    {
        public string? Title { get; set; }
        public int? DocTypeId { get; set; }
    }
}
