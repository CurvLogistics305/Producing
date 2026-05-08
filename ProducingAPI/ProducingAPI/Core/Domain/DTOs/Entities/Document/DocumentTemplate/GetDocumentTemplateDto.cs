using ProducingAPI.Core.Domain.DTOs.BaseDTO;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Document.DocumentTemplate
{
    public class GetDocumentTemplateDto : BaseEntityDto
    {
        public int DocumentTemplateId { get; set; }
        public string Name { get; set; } = default!;
        public string TemplateCode { get; set; } = default!;
        public int Version { get; set; }
        public string? CssContent { get; set; }
        public string? SchemaJson { get; set; }
        public bool IsActive { get; set; }
    }
}
