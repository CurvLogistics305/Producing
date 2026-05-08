using ProducingAPI.Core.Domain.DTOs.QueryParameters;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Document.DocumentTemplate.QueryParameters
{
    public class DocumentTemplateQueryParameters : PagedQueryParametersBase
    {
        public string Name { get; set; }
        public string TemplateCode { get; set; }
        public bool? IsActive { get; set; }
    }
}
