using ProducingAPI.Core.Domain.Entities.Base;
using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Documents
{
    //NOTE: Entire DocumentTemplate module logic to be ignored and removed
    public class DocumentTemplate : BaseEntity
    {
        [Key] 
        public int DocumentTemplateId { get; set; }

        [Required, MaxLength(200)]
        public string Name { get; set; } = default!;              // “Bill of Lading (v1)”

        [Required, MaxLength(100)]
        public string TemplateCode { get; set; } = default!;       // “BOL”, “INVOICE”, “PASSING”, “POD”

        public int Version { get; set; } = 1;

        [Required] public string HtmlContent { get; set; } = default!;   // Liquid/Handlebars-like markup
        public string? CssContent { get; set; }                           // optional

        // JSON that describes expected fields (labels, types, defaults)
        public string? SchemaJson { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
