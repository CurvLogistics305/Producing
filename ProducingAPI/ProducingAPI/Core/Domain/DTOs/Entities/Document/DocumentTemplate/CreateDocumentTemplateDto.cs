namespace ProducingAPI.Core.Domain.DTOs.Entities.Document.DocumentTemplate
{
    public class CreateDocumentTemplateDto
    {
        public string Name { get; set; } = default!;
        public string TemplateCode { get; set; } = default!;
        public int Version { get; set; } = 1;
        public string HtmlContent { get; set; } = default!;
        public string? CssContent { get; set; }
        public string? SchemaJson { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
