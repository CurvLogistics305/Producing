using ProducingAPI.Core.Domain.DTOs.BaseDTO;
using ProducingAPI.Core.Domain.DTOs.Entities.Document.DocumentTemplate;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Document.DocumentInstance
{
    public class GetDocumentInstanceDto : BaseEntityDto
    {
        public int DocumentInstanceId { get; set; }
        //public int? DocumentTemplateId { get; set; }
        public string Title { get; set; } = default!;
        public string DataJson { get; set; } = default!;
        public string? RenderedHtml { get; set; }
        public Guid? FileId { get; set; }
        public string? FilePath { get; set; }   // convenience
        public string Status { get; set; } = default!;
        public int? OrderId { get; set; }
        public int? ShipmentId { get; set; }
        public int? CustomerId { get; set; }
        public string? UserId { get; set; }

        public int? CustomerCreditApplicationId { get; set; }

        public string? Mode { get; set; }

        public GetDocumentTemplateDto? DocumentTemplate { get; set; }
        public DateTime? LastAccessedAt { get; set; }
    }
}
